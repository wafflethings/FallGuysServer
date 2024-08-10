using System;
using System.Reflection;
using BepInEx;
using Catapult.Network;
using Catapult.Network.Gateway;
using FallGuysServer.ClientDebugger.WebSockets;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace FallGuysServer.ClientDebugger;

[HarmonyPatch]
[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    private const string Guid = "wafflethings.fallguysnetdebug";
    private const string Name = "Client Debugger";
    private const string Version = "1.0.0";

    private void Awake()
    {
        Harmony harmony = new(Guid);
        harmony.PatchAll();

        foreach (MethodInfo methodInfo in typeof(WebSocketConnection).GetMethods())
        {
            if (methodInfo.Name == nameof(WebSocketConnection.SendRequestAsync) && !methodInfo.IsGenericMethod)
            {
                Debug.Log($"Patching {methodInfo}");
                harmony.Patch(methodInfo, null, new HarmonyMethod(AccessTools.Method(typeof(LogSockets), nameof(LogSockets.LogMessage))));
            }
        }
    }

    [HarmonyPatch(typeof(TMP_Settings), "get_" + nameof(TMP_Settings.instance)), HarmonyPrefix]
    private static void SetInstance() // mono dll fixes get rid of resources.load on get_instance
    {
        TMP_Settings.s_Instance ??= new();
    }

    [HarmonyPatch(typeof(CatapultGatewayConnection), nameof(CatapultGatewayConnection.CreateInstance)), HarmonyPostfix]
    private static void CreateInstance(CatapultGatewayConnection.Config config)
    {
        Debug.Log($"CreateInstance called!! {config?.GatewayServerHost?.Uri}");
    }
}
