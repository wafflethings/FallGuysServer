using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using Catapult.Network;
using Catapult.Network.Gateway;
using Catapult.Protocol;
using Catapult.Services;
using FallGuys.Player.Protocol.Client.Cosmetics;
using FallGuys.Player.Protocol.Client.ShowSelector;
using FGClient;
using HarmonyLib;
using MPG.Utility;
using TMPro;
using UnityEngine;

namespace FallGuysServer.ClientDebugger;

[HarmonyPatch]
[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public static ManualLogSource Logger;
    private const string Guid = "wafflethings.fallguysnetdebug";
    private const string Name = "Client Debugger";
    private const string Version = "1.0.0";
    
    private void Awake()
    {
        Logger = base.Logger;
        Harmony harmony = new(Guid);
        harmony.PatchAll();
        
        Logger.LogMessage($"Full calc is {Crc32.Calc("costumes_lower.bottom_none_01")}, not full is {Crc32.Calc("bottom_none_01")}");

        foreach (MethodInfo methodInfo in typeof(WebSocketConnection).GetMethods())
        {
            if (methodInfo.Name == nameof(WebSocketConnection.SendRequestAsync) && !methodInfo.IsGenericMethod)
            {
                Logger.LogMessage($"Patching {methodInfo}");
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
        Logger.LogMessage($"CreateInstance called!! {config?.GatewayServerHost?.Uri}");
    }
    
    [HarmonyPatch(typeof(ShowsManager), nameof(ShowsManager.UpdateShows)), HarmonyPostfix]
    private static void LogShows(List<ShowDto> showsDto)
    {
        Logger.LogMessage($"Shows {string.Join(",", showsDto.Select(s => s.ShowId))}");
    }
}
