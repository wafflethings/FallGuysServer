using FG.Common;
using FG.Common.CMS;
using FG.Common.RPC;
using Levels.Tag;
using UnityEngine;

namespace FallGuysServer.GameServer;

public class ServerGameManager : GameManager
{
    public ServerGameSession GameSession { get; private set; }
    public bool IsGameLevelLoaded { get; private set; }
    public bool IsShutdown { get; private set; }
    public GameRules GameRules { get; private set; }

    private RPCReceiver _rpcReceiver;
    private Round _round;
    private TagManager _tagManager;
    private GameSystem[] _gameSystems = Array.Empty<GameSystem>();

    public ServerGameManager(MPGNetObjectManager netObjectManager) : base(netObjectManager)
    {
        GameSession = new ServerGameSession();
        GameSession.OnGameSessionStateChange += OnGameSessionStateChange;
        _rpcReceiver = new(RmiSubjectFinder);
        SetRPCRelayer(DeliverRPCMessages);
    }

    private void DeliverRPCMessages(ref GameMessageServerExecuteRPC message)
    {
        _rpcReceiver.HandleRPCMessage(message);
        GlobalGameStateServer.Instance.SendToAllClients(message, FG_NetworkManager.DeliveryType.Reliable);
    }
    
    private IRMICallable RmiSubjectFinder(RMISubjectId subjectid)
    {
        IRMICallable callable = GetRMISubjectById(subjectid);
        if (callable != null)
        {
            return callable;
        }
        
        switch (subjectid._subjectType)
        {
            case RMISubjectId.SubjectType.MPGNetObject:
                throw new Exception("Tried to find RMICallable on MPGNetObject - unimplemented");
            case RMISubjectId.SubjectType.SceneHashedComponent:
                return FindStaticObjectForHash(subjectid._sceneHash);
        }

        return null;
    }

    private void OnGameSessionStateChange()
    {
        Plugin.Log.LogMessage($"GameSession State Change: {GameSession.CurrentSessionState}");
    }

    public void GameLevelLoaded()
    {
        IsGameLevelLoaded = true;

        if (!CMSLoader.Instance.CMSData.Rounds.TryGetValue(NetworkGameData.currentGameOptions_._roundID, out _round))
        {
            throw new Exception($"Couldn't find a round with ID {NetworkGameData.currentGameOptions_._roundID}!");
        }
        if (_physicsSimulator == null)
        {
            _physicsSimulator = new GameObject("PhysicsSimulator").AddComponent<PhysicsSimulator>();
        }
        GameSession.SetPhysicsSimulator(_physicsSimulator);
        _physicsSimulator.RunAutomatically = false;
        SetupLevelSwitchablesManager();
        RegisterStaticGeometryHashesInScene();
        RegisterPossessableNetworkObjectHashesInScene();
        //GameRules = new GameRules(NetworkGameData.currentGameOptions_, AllPlayers);
        // GameRules.SetClientOnlyData(_round.GameRules);
        //SpawnGameManagerPrefabForGameManagerSpawnType(GameRules.GameManagerSpawnType);
        _gameSystems = UnityEngine.Object.FindObjectsOfType<GameSystem>();
        _tagManager = GetGameSystem<TagManager>();

        foreach (GameSystem gameSystem in _gameSystems)
        {
            Debug.Log("[ServerGameManager] Initialising GameSystem: " + gameSystem);
            gameSystem.Init(_netObjectManager, GameRules, GlobalGameStateServer.Instance.Config);
        }
    }
    
    private void SetupLevelSwitchablesManager()
    {
        if (_levelSwitchablesManager == null)
        {
            _levelSwitchablesManager = UnityEngine.Object.FindObjectOfType<LevelSwitchablesManager>();
        }
        if (_levelSwitchablesManager != null)
        {
            _levelSwitchablesManager.Init(_round.SetSwitchers);
        }
    }
    
    private T GetGameSystem<T>() where T : GameSystem
    {
        GameSystem[] gameSystems = _gameSystems;
        for (int i = 0; i < gameSystems.Length; i++)
        {
            T val = gameSystems[i] as T;
            if (val != null)
            {
                return val;
            }
        }
        return null;
    }

    public void FixedUpdate(float fixedDeltaTime)
    {
        GameSession.FixedUpdateState(fixedDeltaTime);
    }

    public void Update(float deltaTime)
    {
        GameSession.UpdateState(deltaTime);
    }

    public override void Shutdown()
    {
        IsShutdown = true;
        GlobalGameStateServer.Instance.GameStateView.GameManager = null;
        GameSession.EndSession();
    }
}
