using FallGuysServer.GameServer.Utils;
using FG.Common;
using FG.Common.CMS;

namespace FallGuysServer.GameServer.States;

public class ServerLookingForPlayersState : ServerGameState
{
    private const float MaximumWaitSeconds = 5;
    private const float ShowTimeoutAfterSeconds = 0;
    private float _timeElapsedWaiting;
    
    private Show _show;
    private Guid _episodeGuid = new();
    private uint _serverId = 123456;
    private Round? _roundOverride;
    
    public ServerLookingForPlayersState(Show show, GameStateMachine gsm, ServerGameStateData gameStateData, Round? roundOverride = null) : base(gsm, gameStateData)
    {
        _show = show;
        Plugin.Log.LogMessage($"[ServerLookingForPlayersState] Show ID is {show?.Id ?? "[SHOW NULL]"}");
        _roundOverride = roundOverride;
    }

    public override void Initialise()
    {
        ServerNetworkMessageProcessor.ClientConnected += OnClientConnected;
        ServerNetworkMessageProcessor.Disconnection += OnDisconnection;
        NetworkGameData.currentGameOptions_ = NetworkGameOptions.CreateDefault();
    }

    private void OnClientConnected(GameConnection from, GameMessageClientConnectClient message)
    {
        GlobalGameStateServer.Instance.ConnectionToAccountId.Add(from, EntryTokenToAccountId(message.entryToken));
        // TODO at some point this should reject you for reasons
        from.SendReliable(new GameMessageServerConnectedClient
        {
            ClientRemoteAddress = from.RemoteAddress,
            EpisodeGuid = _episodeGuid,
            PlayerIds = [0], // this returns player indexes (used for getting controller ids) for LOCAL players - no splitscreen is implemented, this is always 0
            ResponseCode = GameMessageServerConnectedClient.EnumConnectionResponse.ECT_SUCCESSFUL_PARTICIPANT,
            ServerId = _serverId,
            ShowId = _show.Id
        });
        
        GlobalGameStateServer.Instance.ActiveConnections.Add(from, message.playerNetworkID);
        UpdateGameData();
    }

    private string EntryTokenToAccountId(string entryToken) => entryToken.Replace("entryToken|", string.Empty);

    private void UpdateGameData()
    {
        NetworkGameData.currentGameOptions_._currentParticipantCount = GlobalGameStateServer.Instance.ActiveConnections.Count;
        NetworkGameData.currentGameOptions_._maxParticipantsToStart = _show.GetMaxPlayers();
        NetworkGameData.currentGameOptions_._minParticipantsToStart = _show.GetMinPlayers();

        float timeoutRemaining = MaximumWaitSeconds - _timeElapsedWaiting;
        NetworkGameData.currentGameOptions_._gameDuration._lobbyTimeoutRemaining = _timeElapsedWaiting > ShowTimeoutAfterSeconds ? timeoutRemaining : 0; // Prefab_UI_Lobby: wont show timeout if lobbyTimeoutRemaining > 0f

        GlobalGameStateServer.Instance.SendToAllClients(new GameMessageServerGameDataOptions
        {
            _gameOptions = NetworkGameData.currentGameOptions_
        }, FG_NetworkManager.DeliveryType.Reliable);
    }
    
    private void OnDisconnection(GameConnection from)
    {
        GlobalGameStateServer.Instance.ActiveConnections.Remove(from);

        if (GlobalGameStateServer.Instance.ActiveConnections.Count == 0)
        {
            _timeElapsedWaiting = 0;
        }
    }

    public override void Update(float deltaTime)
    {
        if (GlobalGameStateServer.Instance.ActiveConnections.Count != 0)
        {
            _timeElapsedWaiting += deltaTime;
        }

        if (_timeElapsedWaiting > ShowTimeoutAfterSeconds && (int)(_timeElapsedWaiting - (deltaTime * 2)) != (int)_timeElapsedWaiting) // needs to refresh every second... mt why the fuck
        {
            UpdateGameData(); //update to make the timeout show
        }
        
        if (_timeElapsedWaiting > MaximumWaitSeconds || GlobalGameStateServer.Instance.ActiveConnections.Count == _show.GetMaxPlayers()) //TODO check if show max player count has been reached
        {
            Round? selectedRound = _roundOverride ?? _show.GetRandomRound(NetworkGameData.currentGameOptions_.RoundIndex + 1, NetworkGameData.currentGameOptions_._currentParticipantCount);
            _gsm.ReplaceCurrentState(new ServerLoadingState(selectedRound, _gsm, _gameStateData));
        }
    }

    public override void FixedUpdate(float fixedDeltaTime)
    {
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

    public override void Teardown()
    {
        ServerNetworkMessageProcessor.ClientConnected -= OnClientConnected;
        ServerNetworkMessageProcessor.Disconnection -= OnDisconnection;
    }
}
