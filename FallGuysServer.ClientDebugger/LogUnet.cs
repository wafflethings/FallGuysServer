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
    
    
    /*[HarmonyPatch(typeof(MPGNetMotorTasks), nameof(MPGNetMotorTasks.SendMessage)), HarmonyPostfix]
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
    }*/
    
    // [HarmonyPatch(typeof(MPGNetMotorAgentStateReceiver), nameof(MPGNetMotorAgentStateReceiver.CharacterReplication)), HarmonyPostfix]
    // private static void Replication(MPGNetMotorAgentStateReceiver __instance, float simulationTime)
    // {
    //     Plugin.Logger.LogMessage($"[Replication] at {simulationTime} for character {__instance._character.gameObject} (self is {GlobalGameStateClient.Instance._clientPlayerManager?.GetMyLocalPlayer?.fgcc}) | {__instance.ReplicationMethod}");
    // }
    
    /*[HarmonyPatch(typeof(MPGNetMotorAgentStateReceiver), nameof(MPGNetMotorAgentStateReceiver.InterpolateSnapshot)), HarmonyPostfix]
    private static void InterpolateSnapshot(MPGNetMotorAgentStateReceiver __instance, float t, bool hasSnapshotWindowChanged)
    {
        Plugin.Logger.LogMessage($"[InterpolateSnapshot] at {t} | [HasChanged {hasSnapshotWindowChanged}] [IsRemote {__instance._character.IsRemoteCharacterOnClient}] [{(t <= __instance._futureSnapshot.Timestamp._timestamp ? "interp" : "extrap")}");
    }*/
    
    /*[HarmonyPatch(typeof(ClientGameManager), nameof(ClientGameManager.HandleServerMotorAgentState)), HarmonyPrefix]
    private static void HandleServerMotorAgentState(ClientGameManager __instance, GameMessageServerMotorAgentState msg)
    {
        MPGNetObject? netObject = __instance._netObjectManager.GetNetObject(msg._netObjectID);
        Plugin.Logger.LogMessage($"{msg._netObjectID} had netObject {netObject}");
        if (!netObject.FGCharacterContoller.IsRemoteCharacterOnClient)
        {
            return;
        }
        Plugin.Logger.LogMessage($"[MotorAgentState] for other player");
    }*/

    /*[HarmonyPatch(typeof(MPGNetTransform), nameof(MPGNetTransform.ReceiveTransformData)), HarmonyPrefix]
    private static void Rtd(MPGNetTransform __instance, ref TransformData transformData, ref TransformFlags flags, ReceiveTransformInterpolate interpolateOption, ref float blendDuration, float blendDeltaTime = -1f)
    {
        // Plugin.Logger.LogMessage($"[ReceiveTransformData] {interpolateOption} {blendDuration}");
    }*/
}
