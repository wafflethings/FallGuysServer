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

    public delegate void HandleClientGenericRequest(GameConnection from, GameMessageClientRequestGeneric message);
    public delegate void HandleClientConnected(GameConnection from, GameMessageClientConnectClient message);
    public delegate void HandleClientSetReady(GameConnection from, GameMessageClientSetReady message);
    public delegate void HandleClientRequestSpawnPlayer(GameConnection from, GameMessageClientRequestSpawnPlayer message);
    public delegate void HandleClientDisconnectPlayer(GameConnection from, GameMessageClientDisconnectPlayer message);
    public delegate void HandleClientObjectTransform(GameConnection from, GameMessageClientObjectTransform message);
    public delegate void HandleClientMotorTasks(GameConnection from, GameMessageClientMotorTasks message);
    public delegate void HandlePing(GameConnection from, GameMessagePing message);
    public delegate void HandleDisconnection(GameConnection from);
    public static event HandleClientGenericRequest? ClientGenericRequest;
    public static event HandleClientConnected? ClientConnected;
    public static event HandleClientSetReady? ClientSetReady;
    public static event HandleClientRequestSpawnPlayer? ClientRequestSpawnPlayer;
    public static event HandleClientDisconnectPlayer? ClientDisconnectPlayer;
    public static event HandleClientObjectTransform? ClientObjectTransform;
    public static event HandleClientMotorTasks? ClientMotorTasks;
    public static event HandlePing? Ping;
    public static event HandleDisconnection? Disconnection;
        
    public void processMessage(GameConnection pFrom, GameMessageBase msg)
    {
        switch (msg.getGameMessageType())
        {
            case EnumGameMessageType.GMT_CLIENT_REQUEST_GENERIC:
                ClientGenericRequest?.Invoke(pFrom, BoxOrThrow<GameMessageClientRequestGeneric>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_CONNECT_CLIENT:
                ClientConnected?.Invoke(pFrom, BoxOrThrow<GameMessageClientConnectClient>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_SET_READY:
                ClientSetReady?.Invoke(pFrom, BoxOrThrow<GameMessageClientSetReady>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_REQUEST_SPAWN_PLAYER:
                ClientRequestSpawnPlayer?.Invoke(pFrom, BoxOrThrow<GameMessageClientRequestSpawnPlayer>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_DISCONNECT_PLAYER:
                ClientDisconnectPlayer?.Invoke(pFrom, BoxOrThrow<GameMessageClientDisconnectPlayer>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_OBJECT_TRANSFORM:
                ClientObjectTransform?.Invoke(pFrom, BoxOrThrow<GameMessageClientObjectTransform>(msg));
                return;
            case EnumGameMessageType.GMT_CLIENT_MOTORTASKS:
                ClientMotorTasks?.Invoke(pFrom, BoxOrThrow<GameMessageClientMotorTasks>(msg));
                return;
            case EnumGameMessageType.GMT_PING:
                Ping?.Invoke(pFrom, BoxOrThrow<GameMessagePing>(msg));
                return;
            default:
                throw new NotImplementedException($"Message type {msg.GetType()} is unimplemented for the server.");
        }
    }

    private static T BoxOrThrow<T>(object obj) where T : class => obj as T ?? throw new Exception($"Could not cast {obj.GetType()} to {typeof(T)}");

    public void handleDisconnection(GameConnection netConn)
    {
        Disconnection?.Invoke(netConn);
    }
}
