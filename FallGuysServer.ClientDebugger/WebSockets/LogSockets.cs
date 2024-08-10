using System;
using System.Net.WebSockets;
using Catapult.Network;
using Catapult.Protocol;
using Catapult.Services.Login.Protocol.Client.Requests;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;

namespace FallGuysServer.ClientDebugger.WebSockets;

[HarmonyPatch]
public static class LogSockets
{
    // Patches WebSocketConnection.SendRequestAsync in Plugin.Awake
    public static void LogMessage(Message request)
    {
        Debug.Log($"    WSLOG REQ: {request} type {request.GetType()}");

        if (request.GetType() == typeof(Message<LoginRequest>))
        {
            Debug.Log("It is");
            Debug.Log(JsonConvert.SerializeObject((request as Message<LoginRequest>).Body));
        }
    }
    
    [HarmonyPatch(typeof(WebSocketConnection), nameof(WebSocketConnection.SerializeAndSendMessageAsync)), HarmonyPostfix]
    public static void LogSendAndSerialize(WebSocketConnection __instance, Message message)
    {
        Debug.Log($"    WSLOG S+S: {message.GetType()} serialized by {__instance._messageSerializer} of type {(__instance._messageSerializer as ProtobufMessageSerializer)._model}");
    }
    
    [HarmonyPatch(typeof(ClientWebSocket), nameof(ClientWebSocket.ConnectAsync)), HarmonyPostfix]
    private static void LogConnection(Uri uri)
    {
        Debug.Log($"    WSLOG CON: {uri}");
    }
}
