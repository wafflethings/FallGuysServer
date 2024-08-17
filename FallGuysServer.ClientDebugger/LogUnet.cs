using System.Diagnostics;
using FG.Common;
using FGClient;
using HarmonyLib;

namespace FallGuysServer.ClientDebugger;

[HarmonyPatch]
public class LogUnet
{
    public static FG_NetworkManager.NetworkRequest RequestToSeeInUnityExplorer;
    
    [HarmonyPatch(typeof(StateConnectToGame), nameof(StateConnectToGame.HandleFailedConnection)), HarmonyPrefix]
    private static void LogDc()
    {
        Plugin.Logger.LogMessage($"Failed to connect: {new StackTrace()}");
    }

    [HarmonyPatch(typeof(StateWaitingForGameToStart), nameof(StateWaitingForGameToStart.HandleGameServerConnectedClient)), HarmonyPrefix]
    private static void LogCon(GameMessageServerConnectedClient msg)
    {
        Plugin.Logger.LogMessage($"HandleGameServerConnectedToClient called {msg.ResponseCode}");
    }

    [HarmonyPatch(typeof(ClientNetworkMessageProcessor), nameof(ClientNetworkMessageProcessor.processMessage), [typeof(GameConnection), typeof(GameMessageBase)]), HarmonyPrefix]
    private static void LogMsg(GameConnection sender, GameMessageBase msg)
    {
        Plugin.Logger.LogMessage($"Message {msg.getGameMessageType()}");
    }
    
    [HarmonyPatch(typeof(UnityNetworkMessageHandler), nameof(UnityNetworkMessageHandler.HandleAndFreeInboundGameMessage)), HarmonyPrefix]
    private static void LogMsg2(UnityNetworkMessageHandler __instance, MessageEnvelope envelope)
    {
        Plugin.Logger.LogMessage($"Envelope {envelope.msg} for processor {__instance._pMessageProcessor.GetType()}");
    }
    
    [HarmonyPatch(typeof(FG_UnityInternetNetworkManager), nameof(FG_UnityInternetNetworkManager.ClientHandleMessageReceived)), HarmonyPrefix]
    private static void LogMsg3()
    {
        Plugin.Logger.LogMessage($"NetMsg");
    }
    
    [HarmonyPatch(typeof(FG_UnityInternetNetworkManager), nameof(FG_UnityInternetNetworkManager.JoinServer)), HarmonyPostfix]
    private static void SetUe(FG_NetworkManager.NetworkRequest __result)
    {
        Plugin.Logger.LogMessage($"Joined server");
        RequestToSeeInUnityExplorer = __result;
    }

    [HarmonyPatch(typeof(StateGameLoading), nameof(StateGameLoading.Initialise)), HarmonyPostfix]
    private static void Init(StateGameLoading __instance)
    {
        Plugin.Logger.LogMessage($"StateGameLoading called!!!! cgm = [{__instance._clientGameManager}]");
    }
}
