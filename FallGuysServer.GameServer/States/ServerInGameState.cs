using FallGuysServer.GameServer.Utils;
using FG.Common;
using FG.Common.CMS;
using UnityEngine;

namespace FallGuysServer.GameServer.States;

public class ServerInGameState : ServerGameState
{
    private const float CountdownLength = 3;
    private Round _round;
    private ServerGameManager _serverGameManager;
    
    public ServerInGameState(Round round, ServerGameManager serverGameManager, GameStateMachine gsm, ServerGameStateData gameStateData) : base(gsm, gameStateData)
    {
        _round = round;
        _serverGameManager = serverGameManager;
        ServerNetworkMessageProcessor.ClientMotorTasks += OnClientMotorTasks;
    }

    private void OnClientMotorTasks(GameConnection from, GameMessageClientMotorTasks message)
    {
        if (!_gameStateData.NetObjectManager.TryGetNetObject(message._netObjectID, out MPGNetObject netObject) || netObject.spawnObjectType_ != EnumSpawnObjectType.PLAYER)
        {
            return;
        }

        if (GlobalGameStateServer.Instance.PlayerCharacterObjects[GlobalGameStateServer.Instance.ActiveConnections[from]] != netObject)
        {
            Plugin.Log.LogError("[ServerInGameState] ClientMotorTasks message tried to control player they do not own!");
            return;
        }

        foreach (NetMotorTasksSnapshot? snapshot in message._snapShots)
        {
            if (snapshot == null)
            {
                Plugin.Log.LogWarning("[ServerInGameState] Received null snapshot!");
                continue;
            }

            if (snapshot.Timestamp.IsOlderThan(netObject.GetNetTransform()._lastTimestamp))
            {
                Plugin.Log.LogWarning($"[ServerInGameState] Timestamp too old - {snapshot.Timestamp} is older than {netObject.GetNetTransform()._lastTimestamp}!");
                continue;
            }
            
            Plugin.Log.LogMessage($"Received ClientMotorTasks snapshot: {snapshot}");
            snapshot.ToMotorAgent(netObject.FGCharacterContoller.MotorAgent);
            netObject.GetNetTransform()._logVerboseTeleports = true;
            netObject.ReceiveTransformData(snapshot.TransformData, TransformFlags.InstantReposition, ReceiveTransformInterpolate.FromLocal, 0, 0);
            netObject.GetNetTransform().MarkLatestTimestamp(snapshot.Timestamp);
            // netObject.ReceiveTransformDataBuffered(snapshot.TransformData, TransformFlags.None, snapshot.Timestamp); buffering only works for interped objects, player uses direct positioning
        }
        
        // if (netObject.GetNetTransform().TransformChangedSufficientlyToMeritReplication())
        // {
        //     Plugin.Log.LogMessage("MeritReplication :3");
        //     GameMessageServerMotorAgentState serverMotorState = new();
        //     NetMotorAgentStateSnapshot stateSnapshot = new();
        //     stateSnapshot.FromMotorAgent(netObject.FGCharacterContoller.MotorAgent);
        //     stateSnapshot.TransformData = netObject.FGCharacterContoller.MotorAgent.CurrentTransformData;
        //     serverMotorState.AddSnapshot(stateSnapshot);
        //     GlobalGameStateServer.Instance.SendToAllClients(serverMotorState, FG_NetworkManager.DeliveryType.Reliable);
        // }
        
        Plugin.Log.LogMessage($"Last {netObject.FGCharacterContoller.NetMotorAgentState.TimeSinceLastSend}");
        GameMessageServerMotorTasks serverMotorTasks = new();
        serverMotorTasks.CopyFrom(message);
        // NetMotorTasksSnapshot newSnapshot = new();
        // newSnapshot.FromMotorAgent(netObject.FGCharacterContoller.MotorAgent);
        // newSnapshot.UpdateFromTransform(netObject.FGCharacterContoller.MotorAgent);
        // serverMotorTasks.AddSnapshot(newSnapshot);
        GlobalGameStateServer.Instance.SendToAllClients(serverMotorTasks, FG_NetworkManager.DeliveryType.Reliable);

        /*
        /*GameMessageServerMotorAgentState nextMessage = netObject.FGCharacterContoller._netMotorAgentState._nextMotorAgentMessage;

        foreach (NetMotorAgentStateSnapshot snapshot in nextMessage._snapShots)

        netObject.FGCharacterContoller.NetMotorAgentState.SendMessage();
        return;#1#

       // Plugin.Log.LogMessage($"Last timestamp 1 {netObject.FGCharacterContoller._netMotorTasks._netMotorAgentSnapshot._timestamp}");

        netObject.pNetTX_._logVerboseTeleports = true;

        GameMessageServerMotorTasks serverMotorTasks = new();
        serverMotorTasks.CopyFrom(message);

        // from the handler for this message in cgm
        foreach (NetMotorTasksSnapshot snapshot in serverMotorTasks._snapShots)
        {
            snapshot.ToMotorAgent(netObject.FGCharacterContoller.MotorAgent); //from _handleServerMotorTasks
            TransformData data = snapshot.TransformData; //not sure why it needs to be ref, used for directpositioning blending but we dont use that so its ok
            netObject.GetNetTransform().ReceiveTransformData(ref data, TransformFlags.None, ReceiveTransformInterpolate.None);
            /*netObject.transform.position = snapshot.TransformData.position;
            netObject.transform.rotation = snapshot.TransformData.rotation;
            netObject.transform.localScale = snapshot.TransformData.scale;
            netObject.FGCharacterContoller.RigidBody.velocity = snapshot.TransformData.velocity;
            netObject.FGCharacterContoller.RigidBody.angularVelocity = snapshot.TransformData.angularVelocity;#1#
        }

        GlobalGameStateServer.Instance.SendToAllClients(serverMotorTasks, FG_NetworkManager.DeliveryType.Unreliable);
        return;

        NetMotorTasksSnapshot? latestSnapshot = message._snapShots.OrderByDescending(x => x.Timestamp._timestamp).FirstOrDefault();
        GameMessageServerMotorAgentState serverMotorAgentState = new();
        serverMotorAgentState.AddSnapshot(new NetMotorAgentStateSnapshot(latestSnapshot.Timestamp._timestamp, netObject.FGCharacterContoller._motorAgent, true)
        {
            TransformFlags = TransformFlags.InstantReposition,
            TransformData = latestSnapshot.TransformData
        });

        foreach (NetMotorAgentStateSnapshot snapshot in serverMotorAgentState._snapShots)
        {
            snapshot.ToMotorAgent(netObject.FGCharacterContoller.MotorAgent);
            snapshot.ToTransform(netObject, 0, 0);
        }

        GlobalGameStateServer.Instance.SendToAllClients(serverMotorAgentState, FG_NetworkManager.DeliveryType.Reliable);*/
    }

    public override void Initialise()
    {
        _serverGameManager.GameSession.SetStartCountdownTimeRemaining(CountdownLength); //playing state is set automatically by the gamesession
        _serverGameManager.GameSession.StartCountdown();
        //todo change player count
        GlobalGameStateServer.Instance.SendToAllClients(new GameMessageServerStartGame(CountdownLength, _round.GameRules.Duration, _serverGameManager.GameRules?.TeamCount ?? 0, 1, 0), FG_NetworkManager.DeliveryType.Reliable);
    }

    public override void ProcessDebugInput()
    {
    }

    public override void ProcessInput()
    {
    }

    public override void OnDisconnect()
    {
        //destroy player for client disconnected
    }

    public override void Update(float deltaTime)
    {
        _serverGameManager.Update(deltaTime);
    }

    public override void FixedUpdate(float fixedDeltaTime)
    {
        _serverGameManager.FixedUpdate(fixedDeltaTime);
    }

    public override void Teardown()
    {
        _serverGameManager.Shutdown();
    }
}
