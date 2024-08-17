using FG.Common;

namespace FallGuysServer.GameServer;

public struct ServerGameStateData
{
    public readonly CommonConfig Config;
    public readonly MPGNetObjectManager NetObjectManager;

    public ServerGameStateData(CommonConfig config, MPGNetObjectManager netObjectManager)
    {
        Config = config;
        NetObjectManager = netObjectManager;
    }
}

