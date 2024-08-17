using FG.Common;
using FG.Common.Definition;
using FGClient;
using HarmonyLib;
using MPG.Utility;

namespace FallGuysServer.GameServer;

[HarmonyPatch]
public class GlobalGameStateServer : Singleton<GlobalGameStateServer>
{
    private float _logNetworkMetricsInterval = 15f;
    
    private GameStateMachine _gameStateMachine;
    private FG_NetworkManager? _networkManager;
    private MPGNetObjectManager _netObjectManager;
    private CommonConfig? _config;

    public ServerGameStateView GameStateView { get; } = new();
    public FG_NetworkManager? NetworkManager => _networkManager;
    public MPGNetObjectManager NetObjectManager => _netObjectManager;
    
    public void PreStart(CommonConfig config, EpisodesSO episodes, ShowsSO shows)
    {
        _config = config;
        _gameStateMachine = new();
        
        _netObjectManager = new MPGNetObjectManager(MPGNetObjectManager.NetworkMode.StandaloneServer);
        _netObjectManager.AssignTransformSenders(null, null);
        _netObjectManager.SetNetworkedObjectPrefabs(config.networkedObjectPrefabs);
        _netObjectManager._networkedObjectMaterials = config.materials;
        
        InvokeRepeatingRealtime(LogNetworkMetrics, _logNetworkMetricsInterval, _logNetworkMetricsInterval);
        StartServer();
    }

    public void SendToAllClients(GameMessageBase message, FG_NetworkManager.DeliveryType deliveryType)
    {
        foreach (GameConnection connection in NetworkManager?.AllGameConnections() ?? throw new Exception("NetworkManager was null! Can't SendToAll."))
        {
            switch (deliveryType)
            {
                case FG_NetworkManager.DeliveryType.Reliable:
                    connection.SendReliable(message);
                    break;
                case FG_NetworkManager.DeliveryType.Unreliable:
                    connection.SendUnreliable(message);
                    break;
                case FG_NetworkManager.DeliveryType.None:
                    throw new Exception("Tried to SendToAllClients with DeliveryType None. Why???");
            }
        }
    }

    public void StartServer()
    {
        SetNetworkManager(FG_UnityInternetNetworkManager.HostServer("127.0.0.1", 15099, new ServerNetworkMessageProcessor()).NetworkManager);
        Plugin.Log.LogMessage(($"[GlobalGameStateServer] Hosted server on {_networkManager.HostIPAddr}:{_networkManager.HostPortNo}"));
    }

    public void SetNetworkManager(FG_NetworkManager networkManager)
    {
        _networkManager = networkManager;
        // will do stuff here later idfk copied from GGSC
    }
    
    private void LogNetworkMetrics()
    {
        _networkManager?.LogMetrics();
    }

    [HarmonyPatch(typeof(GlobalGameStateClient), nameof(GlobalGameStateClient.PreStart)), HarmonyPrefix]
    private static bool InterceptClientStateCreation(CommonConfig configuration, PlayerProfile playerProfile, EpisodesSO episodesSO, ShowsSO showsSO, MPGNetObjectManager.NetworkMode clientNetworkMode)
    {
        Plugin.Log.LogMessage($"GGSC.PreStart called: intercepting! ({configuration}, {playerProfile}, {episodesSO}. {showsSO}, {clientNetworkMode})");
        Instance.PreStart(configuration, episodesSO, showsSO);
        return false;
    }
}
