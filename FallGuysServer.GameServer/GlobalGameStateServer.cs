using System.Collections;
using FallGuysServer.GameServer.MpgObjectSpawning;
using FallGuysServer.GameServer.States;
using FallGuysServer.ServerCms;
using FG.Common;
using FG.Common.CMS;
using FG.Common.Definition;
using FGClient;
using HarmonyLib;
using MPG.Utility;
using UniRx;
using UnityEngine;

namespace FallGuysServer.GameServer;

[HarmonyPatch]
public class GlobalGameStateServer : Singleton<GlobalGameStateServer>
{
    public Dictionary<GameConnection, string> ConnectionToAccountId = new();
    public Dictionary<GameConnection, FG_NetworkID> ActiveConnections = new();
    private bool _serverStarted;
    private float _logNetworkMetricsInterval = 15f;
    private GameStateMachine _gameStateMachine;
    private FG_NetworkManager? _networkManager;
    private MPGNetObjectManager _netObjectManager;

    public CommonConfig Config { get; private set; }
    public ServerGameStateView GameStateView { get; } = new();
    public FG_NetworkManager? NetworkManager => _networkManager;
    public MPGNetObjectManager NetObjectManager => _netObjectManager;
    
    public void PreStart(CommonConfig config, EpisodesSO episodes, ShowsSO shows)
    {
        StartCoroutine(PreStartRoutine(config, episodes, shows));
    }

    private IEnumerator PreStartRoutine(CommonConfig config, EpisodesSO episodes, ShowsSO shows)
    {
        Config = config;
        _gameStateMachine = new();
        
        NetworkPrefabUtils.FillHashDict(config.networkedObjectPrefabs);
        _netObjectManager = new MPGNetObjectManager(MPGNetObjectManager.NetworkMode.StandaloneServer);
        _netObjectManager.AssignTransformSenders(null, null);
        _netObjectManager.SetNetworkedObjectPrefabs(config.networkedObjectPrefabs);
        _netObjectManager._networkedObjectMaterials = config.materials;
        _netObjectManager._transformSnapshotRelay += (snapshot, recipients) => Plugin.Log.LogWarning("TransformSnapshotRelay");
        _netObjectManager._fullTransformSnapshotRelay += (snapshot, recipients) => Plugin.Log.LogWarning("FullTransformSnapshotRelay");

        yield return StartCoroutine(DownloadCms());
        
        InvokeRepeatingRealtime(LogNetworkMetrics, _logNetworkMetricsInterval, _logNetworkMetricsInterval);
        StartServer();
    }

    private IEnumerator DownloadCms()
    {
        Task<FullCmsData> task = ServerCmsLoader.Load(new Uri("http://localhost:5091/content"));
        yield return new WaitUntil(() => task.IsCompleted);
        CMSLoader.Instance.CMSData = task.Result ?? throw new Exception("CMS load failed!");
        Plugin.Log.LogMessage("Loaded CMS!");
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
        SetNetworkManager(FG_UnityInternetNetworkManager.HostServer("0.0.0.0", 15099, new ServerNetworkMessageProcessor()).NetworkManager);
        _gameStateMachine.ReplaceCurrentState(new ServerLookingForPlayersState(CMSLoader.Instance.CMSData.Shows["main_show"], _gameStateMachine, new ServerGameStateData(Config, _netObjectManager), CMSLoader.Instance.CMSData.Rounds["round_gauntlet_04"]));
        _serverStarted = true;
        Plugin.Log.LogMessage(($"[GlobalGameStateServer] Hosted server on {_networkManager.HostIPAddr}:{_networkManager.HostPortNo}"));
    }

    public void SetNetworkManager(FG_NetworkManager networkManager)
    {
        _networkManager = networkManager;
        // will do stuff here later idfk copied from GGSC
    }

    private void Update()
    {
        if (!_serverStarted)
        {
            return;
        }
        
        _gameStateMachine.Update(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if (!_serverStarted)
        {
            return;
        }
        //TODO do prevsimulationtime potentially from GGSC.Update, may be not needed from the server though
        _gameStateMachine.FixedUpdate(Time.fixedDeltaTime);
        if ((_networkManager?.IsConnected ?? false) && GameStateView.IsGamePlaying)
        {
            _netObjectManager.UpdateAllDuringPlay();
        }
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
