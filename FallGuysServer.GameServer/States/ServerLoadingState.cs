using System.Collections;
using FallGuysServer.GameServer.MpgObjectSpawning;
using FallGuysServer.GameServer.Utils;
using FG.Common;
using FG.Common.CMS;
using FG.Common.Messages;
using FGClient;
using Newtonsoft.Json.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallGuysServer.GameServer.States;

public class ServerLoadingState : ServerGameState
{
    private Dictionary<FG_NetworkID, PlayerReadinessState> _readinessStates = new();
    private Iota _playerId = new();
    private ServerGameManager _serverGameManager;
    private Round _round;
    
    public ServerLoadingState(Round round, GameStateMachine gsm, ServerGameStateData gameStateData) : base(gsm, gameStateData)
    {
        _round = round;
    }

    public override void Initialise()
    {
        ServerNetworkMessageProcessor.ClientSetReady += OnClientSetReady;
        ServerNetworkMessageProcessor.ClientRequestSpawnPlayer += OnClientRequestSpawnPlayer;
            
        _serverGameManager = new ServerGameManager(_gameStateData.NetObjectManager);
        GlobalGameStateServer.Instance.GameStateView.GameManager = _serverGameManager;
        _serverGameManager.GameSession.SetSessionState(GameSession.SessionState.Precountdown);
        
        NetworkGameData.currentGameOptions_ = new NetworkGameOptions
        {
            _currentParticipantCount = 1, // MAJOR TODO change this
            _gameDuration = new GameDurationSettings
            {
                _initialGameDuration = _round.GameRules.Duration,
                _gameTimerVisibility = _round.GameRules.TimerVisibilityThreshold,
                _lobbyTimeoutRemaining = 0 //no idea what this does
            },
            _maxParticipantsToStart = _round.GameRules.MaxParticipants,
            _minParticipantsToStart = _round.GameRules.MinParticipants,
            _randomSeed = UnityEngine.Random.Range(1, 1000000000), //almost sure this isnt faithful to the original server but its just a seed
            RoundIndex = 0,
        };
        NetworkGameData.SetGameOptionsFromRoundData(_round);
        
        GlobalGameStateServer.Instance.StartCoroutine(LoadLevelAndSendRequest());
    }

    private void OnClientRequestSpawnPlayer(GameConnection from, GameMessageClientRequestSpawnPlayer message)
    {
        if (GlobalGameStateServer.Instance.PlayerCharacterObjects.ContainsKey(message._networkID))
        {
            Plugin.Log.LogError($"[ServerLoadingState] tried to spawn character for user {message._networkID} who already had one!");
        }
        Plugin.Log.LogMessage($"Spawning player with networkID {message._networkID}");
        
        CustomisationSelections customisations = new("colour_crownrank_01", "pattern_s4_095", "top_s4_propella_hat_02", "bottom_s4_propella_hat_02", "monolithic_none_01", "face_generic_001",
            "celebration_generic_003", "nickname_s4_009", "nameplate_s4_050", "emote_s4_035", "emote_s4_036", "emote_s4_037", "emote_s4_038");
        // when really implementing this use CustomisationSelections.FromLoadoutDto()
        
        byte[] spawnData = NetworkAware_Player_NoEditor.NetworkAwarePlayer.encodeSpawnData(message._networkID, _playerId.Next, GlobalGameStateServer.Instance.ConnectionToAccountId[from], "win", message._playerName, 
            $"GeneratedName ({message._playerName})", 0, -1, "PartyId", 0, false, customisations);

        MultiplayerStartingPosition startPos = UnityEngine.Object.FindObjectOfType<MultiplayerStartingPosition>();// _serverGameManager.GameRules.PickStartingPosition(-1);
        
        GameMessageServerSpawnObject response = new();
        response.Init(new NetObjectSpawnData // param order copied from GameMessageServerSpawnObject.
        {
            //create a gamemanager manually, cgm does it usually
            _netID = GlobalGameStateServer.Instance.NetObjectManager.getNextNetID(),
            _subNetIDs = [],
            _subObjectHashes = [],
            _spawnObjectType = EnumSpawnObjectType.PLAYER,
            _hash = NetworkPrefabUtils.GetHash("FallGuy"),
            _position = startPos.transform.position,
            _rotation = startPos.transform.rotation,
            _scale = Vector3.one,
            _playoutBufferModifier = 2.2f,  //this is from somewhere i didnt make this up
            _syncTransform = true,
            _extrapolationPolicy = MPGNetObject.TransformExtrapolationPolicy.ExtrapolateFromSnapshots,
            _receiveTransformInterpolationMode = ReceiveTransformInterpolate.FromLocal,
            _spawnData = spawnData,
            _creationMode = NetObjectSpawnData.EnumCreationMode.Spawn,
            _objectPositioningPolicy = MPGNetObject.ObjectPositioningPolicy.DirectPositioning //this is set by something, check dm TODO add here comment
        }, true);
        
        GameObject player = _gameStateData.NetObjectManager.SpawnNetObject(response);
        FallGuysCharacterController fgcc = player.GetComponent<FallGuysCharacterController>();
        fgcc.SetupOnServer(MotorAgentStateMessageSender, GetNetworkExclusionArray, SetNetworkSyncResolution, _gameStateData.NetObjectManager.GetNetObject(response._netObjectSpawnData._netID));
        //fgcc._netMotorAgentStateReceiver = new(fgcc, fgcc._pNetObject); //copied from setuponclient
        
        GlobalGameStateServer.Instance.PlayerCharacterObjects.Add(message._networkID, _gameStateData.NetObjectManager.GetNetObject(response._netObjectSpawnData._netID));
        GlobalGameStateServer.Instance.SendToAllClients(response, FG_NetworkManager.DeliveryType.Reliable);

        if (GlobalGameStateServer.Instance.ActiveConnections.Values.Any(x => !GlobalGameStateServer.Instance.PlayerCharacterObjects.ContainsKey(x)))
        {
            return;
        }

        OnAllPlayersHaveCharacter();
    }

    private void SetNetworkSyncResolution(MPGNetID objectNetId, Vector3 position)
    {
        if (!_gameStateData.NetObjectManager.TryGetNetObject(objectNetId, out MPGNetObject netObject) || netObject.spawnObjectType_ != EnumSpawnObjectType.PLAYER)
        {
            return;
        }
        
        Plugin.Log.LogWarning($"[ServerLoadingState] SetNetworkSyncResolution called - this is unimplemented ({objectNetId}, {position})");
    }

    private FG_NetworkID[] GetNetworkExclusionArray(MPGNetID objectNetId)
    {
        // TODO dont update far away players
        return [];
    }

    private void MotorAgentStateMessageSender(GameMessageServerMotorAgentState message, MPGNetID objectNetId, FG_NetworkManager.DeliveryType deliveryTypeToLocalClient, FG_NetworkManager.DeliveryType deliveryTypeToRemoteClient, FG_NetworkID[] excludedRecipientIds)
    {
        if (!_gameStateData.NetObjectManager.TryGetNetObject(objectNetId, out MPGNetObject netObject) || netObject.spawnObjectType_ != EnumSpawnObjectType.PLAYER)
        {
            return;
        }
        
        foreach (GameConnection connection in GlobalGameStateServer.Instance.NetworkManager.AllGameConnections())
        {
            FG_NetworkID fgNetId = GlobalGameStateServer.Instance.ActiveConnections[connection];
            
            if (fgNetId == null)
            {
                Plugin.Log.LogWarning($"[ServerLoadingState] MotorAgentStateMessageHandler: connection {connection} FG_NetworkID is null.");
                continue;
            }
            
            if (excludedRecipientIds?.Contains(fgNetId) ?? false)
            {
                Plugin.Log.LogMessage($"Excluded {fgNetId}");
                continue;
            }
            
            MPGNetID connectionPlayerNetId = GlobalGameStateServer.Instance.PlayerCharacterObjects[fgNetId].netID_;
            FG_NetworkManager.DeliveryType type = connectionPlayerNetId == objectNetId ? deliveryTypeToLocalClient : deliveryTypeToRemoteClient;
            
            switch (type)
            {
                case FG_NetworkManager.DeliveryType.Reliable:
                    connection.SendReliable(message);
                    continue;
                case FG_NetworkManager.DeliveryType.Unreliable:
                    connection.SendReliable(message);
                    continue;
                case FG_NetworkManager.DeliveryType.None:
                    continue;
            }
        }
    }

    private void OnAllPlayersHaveCharacter()
    {
        Plugin.Log.LogMessage("AllPlayersHave");
        GlobalGameStateServer.Instance.SendToAllClients(new GameMessageServerEventGeneric { Type = GameMessageServerEventGeneric.EventType.AllPlayersSpawned}, FG_NetworkManager.DeliveryType.Reliable);
        GlobalGameStateServer.Instance.SendToAllClients(new GameMessageServerEventGeneric { Type = GameMessageServerEventGeneric.EventType.StartIntroCameras}, FG_NetworkManager.DeliveryType.Reliable);
    }

    private void OnClientSetReady(GameConnection from, GameMessageClientSetReady message)
    {
        Plugin.Log.LogMessage($"[ServerLoadingState] User {message.playerNetworkID} requested readiness state {message.readinessState}");
        _readinessStates[message.playerNetworkID] = message.readinessState;

        if (_readinessStates.Count == GlobalGameStateServer.Instance.ActiveConnections.Count && _readinessStates.All(kvp => kvp.Value == PlayerReadinessState.ReadyToPlay))
        {
            Plugin.Log.LogMessage("All clients ready!");
            _gsm.ReplaceCurrentState(new ServerInGameState(_round, _serverGameManager, _gsm, _gameStateData));
        }
    }

    private IEnumerator LoadLevelAndSendRequest()
    {
        Plugin.Log.LogMessage($"[ServerLoadingState] Loading round {NetworkGameData.currentGameOptions_._roundID} with scene {_round.SceneName}");

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(_round.SceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        _serverGameManager.GameLevelLoaded();
        
        Plugin.Log.LogMessage($"[ServerLoadingState] Loaded into scene {SceneManager.GetActiveScene().name}! Sending GameMessageServerGameDataOptions.");
        
        GlobalGameStateServer.Instance.SendToAllClients(new GameMessageServerGameDataOptions
        {
            _gameOptions = NetworkGameData.currentGameOptions_
        }, FG_NetworkManager.DeliveryType.Reliable);
        
        GlobalGameStateServer.Instance.SendToAllClients(new GameMessageServerGetReadyForGame(), FG_NetworkManager.DeliveryType.Reliable);
    }

    public override void ProcessDebugInput()
    {
    }

    public override void ProcessInput()
    {
    }

    public override void OnDisconnect()
    {
        throw new NotImplementedException();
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
        ServerNetworkMessageProcessor.ClientSetReady -= OnClientSetReady;
        ServerNetworkMessageProcessor.ClientRequestSpawnPlayer -= OnClientRequestSpawnPlayer;
    }
}
