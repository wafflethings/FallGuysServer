using System;
using System.Net.WebSockets;
using Catapult.Network;
using Catapult.Protocol;
using HarmonyLib;
using UnityEngine;

namespace FallGuysServer.ClientDebugger.WebSockets;

[HarmonyPatch]
public static class LogSockets
{
    public static void LogRequest(Message request)
    {
        Debug.Log($"    WSLOG REQ: {request}");
    }
    
    [HarmonyPatch(typeof(ClientWebSocket), nameof(ClientWebSocket.ConnectAsync)), HarmonyPostfix]
    private static void LogRequest(Uri uri)
    {
        Debug.Log($"    WSLOG CON: {uri}");
    }
}
