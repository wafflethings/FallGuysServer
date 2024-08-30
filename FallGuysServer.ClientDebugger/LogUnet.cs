using System.Diagnostics;
using System.Linq;
using FG.Common;
using FGClient;
using HarmonyLib;
using UnityEngine;

namespace FallGuysServer.ClientDebugger;

[HarmonyPatch]
public class LogUnet
{
    /*[HarmonyPatch(typeof(StateConnectToGame), nameof(StateConnectToGame.HandleFailedConnection)), HarmonyPrefix]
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
    }

    [HarmonyPatch(typeof(StateGameLoading), nameof(StateGameLoading.Initialise)), HarmonyPostfix]
    private static void Init(StateGameLoading __instance)
    {
        Plugin.Logger.LogMessage($"StateGameLoading called!!!! cgm = [{__instance._clientGameManager}]");
    }*/
    
    
    [HarmonyPatch(typeof(MPGNetMotorTasks), nameof(MPGNetMotorTasks.SendMessage)), HarmonyPostfix]
    private static void SendMotorTasks(MPGNetMotorTasks __instance)
    {
        Plugin.Logger.LogMessage("######## Sent message ########");
        Plugin.Logger.LogMessage($"POS: M {__instance._nextMotorAgentMessage._snapShots[^1].TransformData.position} | P {__instance._character.transform.position}");
        if (__instance._nextMotorAgentMessage._snapShots[^1].TransformData.position.ToString() != __instance._character.transform.position.ToString())
        {
            Plugin.Logger.LogMessage($"BadPos: {__instance._nextMotorAgentMessage.NumSnapshots}");
        }
        Plugin.Logger.LogMessage($"ROT: M {__instance._nextMotorAgentMessage._snapShots[^1].TransformData.rotation.eulerAngles} | P {__instance._character.transform.rotation.eulerAngles}");
        if (__instance._nextMotorAgentMessage._snapShots[^1].TransformData.rotation.eulerAngles.ToString() != __instance._character.transform.rotation.eulerAngles.ToString())
        {
            Plugin.Logger.LogMessage($"BadRot: {__instance._nextMotorAgentMessage.NumSnapshots}");
        }
        Plugin.Logger.LogMessage("########################");
    }
    
    [HarmonyPatch(typeof(MPGNetMotorAgentStateReceiver), nameof(MPGNetMotorAgentStateReceiver.AcceptStateMessage)), HarmonyPrefix]
    private static void AcceptStateMessage(MPGNetMotorAgentStateReceiver __instance, ref bool detailedLogs)
    {
        Plugin.Logger.LogMessage("------ Begin accept state message ------");
        detailedLogs = true;
        __instance._detailedSnapshotLogs = true;
    }
    
    [HarmonyPatch(typeof(MPGNetMotorAgentStateReceiver), nameof(MPGNetMotorAgentStateReceiver.AcceptStateMessage)), HarmonyPostfix]
    private static void EndLog(MPGNetMotorAgentStateReceiver __instance)
    {
        Plugin.Logger.LogMessage("---------------------------");
    }
}
