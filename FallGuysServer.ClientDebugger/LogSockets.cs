using System;
using System.Diagnostics;
using System.Net.WebSockets;
using Catapult.Network;
using Catapult.Protocol;
using Catapult.Services.Login.Protocol.Client.Requests;
using Catapult.Services.Login.Protocol.Client.Responses;
using HarmonyLib;
using Newtonsoft.Json;

namespace FallGuysServer.ClientDebugger;

[HarmonyPatch]
public static class LogSockets
{
    // Patches WebSocketConnection.SendRequestAsync in Plugin.Awake
    public static void LogMessage(Message request)
    {
        Plugin.Logger.LogMessage($"    WSLOG REQ: {request.GetType()}");
    }
    
    [HarmonyPatch(typeof(WebSocketConnection), nameof(WebSocketConnection.SerializeAndSendMessageAsync)), HarmonyPostfix]
    public static void LogSendAndSerialize(WebSocketConnection __instance, Message message)
    {
        Plugin.Logger.LogMessage($"    WSLOG S+S: {message.GetType()} serialized by {__instance._messageSerializer} of type {(__instance._messageSerializer as ProtobufMessageSerializer)._model}");
    }
    
    [HarmonyPatch(typeof(ClientWebSocket), nameof(ClientWebSocket.ConnectAsync)), HarmonyPostfix]
    private static void LogConnection(Uri uri)
    {
        Plugin.Logger.LogMessage($"    WSLOG CON: {uri}");
    }
    
    [HarmonyPatch(typeof(WebSocketConnection), nameof(WebSocketConnection.OnIncomingMessage)), HarmonyPostfix]
    public static void LogIncoming(WebSocketConnection __instance, Message msg)
    {
        Plugin.Logger.LogMessage($"    WSLOG INC: {msg.GetType()} serialized by {__instance._messageSerializer} of type {(__instance._messageSerializer as ProtobufMessageSerializer)._model}");
    }
    
    [HarmonyPatch(typeof(WebSocketConnection), nameof(WebSocketConnection.ReceiveMessagesAsync)), HarmonyPostfix]
    public static void LogReceive(WebSocketConnection __instance)
    {
        Plugin.Logger.LogMessage($"    WSLOG recieve");
    }

    [HarmonyPatch(typeof(WebSocketConnection), nameof(WebSocketConnection.CanReceiveMessages)), HarmonyPostfix]
    public static void CanRecieveLog(bool __result)
    {
        Plugin.Logger.LogMessage($"    WSLOG canrecieve: {__result}");
    }
}
