using System.Collections;
using System.Text;
using FallGuysServer.GameServer.MpgObjectSpawning;
using FG.Common;
using FG.Common.CMS;
using FG.Common.Messages;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace FallGuysServer.GameServer;

internal class ServerNetworkMessageProcessor : INetworkMessageProcessor
{
    private static uint s_serverId = 123456;
    private static Guid s_episodeGuid = new();
    private static GameManager s_gameManager;
    
    public void processMessage(GameConnection pFrom, GameMessageBase msg)
    {
        switch (msg.getGameMessageType())
        {
            case EnumGameMessageType.GMT_PING:
                ProcessPing(pFrom, BoxOrThrow<GameMessagePing>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_CONNECT_CLIENT:
                ProcessClientConnection(pFrom, BoxOrThrow<GameMessageClientConnectClient>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_SET_READY:
                ProcessSetReady(pFrom, BoxOrThrow<GameMessageClientSetReady>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_REQUEST_SPAWN_PLAYER:
                ProcessSpawnPlayer(pFrom, BoxOrThrow<GameMessageClientRequestSpawnPlayer>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_MOTORTASKS:
                ProcessMotorTasks(pFrom, BoxOrThrow<GameMessageClientMotorTasks>(msg));
                return;
            default:
                throw new NotImplementedException($"Message type {msg.GetType()} is unimplemented.");
        }
    }

    private static T BoxOrThrow<T>(object obj) where T : class => obj as T ?? throw new Exception($"Could not cast {obj.GetType()} to {typeof(T)}");

    private void ProcessPing(GameConnection from, GameMessagePing message)
    {
        Plugin.NetworkManager.SendMessageToClient(from, new GameMessagePong(message), FG_NetworkManager.DeliveryType.Reliable);
    }
    
    private void ProcessClientConnection(GameConnection from, GameMessageClientConnectClient message)
    {
        Plugin.Log.LogMessage("ConnectClient");
        message.
        GameMessageServerConnectedClient msg = new GameMessageServerConnectedClient()
        {
            ClientRemoteAddress = from.RemoteAddress,
            EpisodeGuid = s_episodeGuid,
            PlayerIds = [(uint)message.playerNetworkID.m_NetworkID],
            ResponseCode = GameMessageServerConnectedClient.EnumConnectionResponse.ECT_SUCCESSFUL_PARTICIPANT,
            ServerId = s_serverId,
            ShowId = "main_show"
        };
        
        from.SendReliable(msg);
        Plugin.Log.LogMessage($"Sent {msg.getGameMessageType()}");
        from.SendReliable(new GameMessageServerGameDataOptions()
        {
            _gameOptions = new NetworkGameOptions()
            {
                _roundID = "round_door_dash",
                _loadingScreenAssetName = "FallGuy_SlimeClimb_2", //"Splash_DoorRush",
                _playerNameMaxDistance = 50,
                _minParticipantsToStart = 1,
                _maxParticipantsToStart = 1,
                _currentParticipantCount = 1,
                _randomSeed = UnityEngine.Random.Range(1, 1000000000), //almost sure this isnt faithful to the original server but its just a seed
                TeamCount = 0,
                QualificationPercentage = 100,
                SquadsQualificationPercentage = 100,
                EndRoundIfEnoughTeamsQuit = false,
                IsFinalRound = false,
                TeamMode = TeamModes.Solo,
                RequiredTeamEliminations = 0,
                IsScoringGame = false,
                ScoreTarget = 0,
                GameManagerSpawnType = GameManagerSpawnTypes.None,
                OvertimeAmount = 0,
                RoundEndCondition = RoundEndCondition.SuccessQuota
            }
        });
        // (!CMSLoader.Instance.CMSData?.Rounds.TryGetValue(NetworkGameData.currentGameOptions_._roundID, out Round _round))
       // {
         //   Debug.LogWarning("Could not find Round in CMS data with ID = " + NetworkGameData.currentGameOptions_._roundID);
        //}
        SceneManager.LoadScene("FallGuy_DoorDash");
        from.SendReliable(new GameMessageServerGetReadyForGame());
        //from.SendReliable(new GameMessageServerStartGame());
    }

    private void ProcessSetReady(GameConnection from, GameMessageClientSetReady message)
    {
        
        //TODO wait until all clients ready to start game, or for a time period to pass or all spawned, or something

        if (message.readinessState == PlayerReadinessState.ReadyToPlay)
        {
            from.SendReliable(new GameMessageServerStartGame(3, 120, 0, 1, 0));
        }
    }

    private void ProcessSpawnPlayer(GameConnection from, GameMessageClientRequestSpawnPlayer message)
    {
        //TODO this will probably need to do to all clients
        
        from.SendReliable(new GameMessageServerEventGeneric() { Type = GameMessageServerEventGeneric.EventType.AllPlayersSpawned});
        from.SendReliable(new GameMessageServerEventGeneric() { Type = GameMessageServerEventGeneric.EventType.StartIntroCameras});
    }

    private void ProcessMotorTasks(GameConnection from, GameMessageClientMotorTasks message)
    {
        GameMessageServerMotorTasks response = new();
        response.CopyFrom(message);
        from.SendReliable(message); // TODO this MAY have to go to everyone?
    }
    
    public void handleDisconnection(GameConnection netConn)
    {

    }
}
