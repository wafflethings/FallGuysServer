using System;
using System.Collections;
using BepInEx;
using Catapult.Network.Gateway.States;
using Catapult.Network.RemoteServices;
using FG.Common;
using FG.Common.CatapultServices;
using FGClient;
using FGClient.CatapultServices;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Networking;

namespace FallGuysServer.Client;

[HarmonyPatch]
[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    private const string Guid = "wafflethings.fgpsclient";
    private const string Name = "FallGuys Private Server";
    private const string Version = "1.0.0";

    private void Awake()
    {
        Harmony harmony = new(Guid);
        harmony.PatchAll();
    }

    [HarmonyPatch(typeof(SplashScreenViewModel), nameof(SplashScreenViewModel.LoadServicesData)), HarmonyPostfix]
    private static IEnumerator ChangeServicesEnvironment(IEnumerator __result, SplashScreenViewModel __instance)
    {
        // runs original enumerator code
        while (__result.MoveNext())
        {
            yield return __result.Current;
        }

        ServicesEnvironment env = ScriptableObject.CreateInstance<ServicesEnvironment>();
        env.LoginServer.Address = "127.0.0.1";
        env.LoginServer.Port = 443;
        env.GatewayServer.Address = "127.0.0.1";
        env.GatewayServer.Port = 80;
        env.AnalyticsServer.Address = "127.0.0.1";
        env.AnalyticsServer.Port = 160;
        __instance._servicesEnvironment = env;
    }

    [HarmonyPatch(typeof(ServicesEnvironment.Server), nameof(ServicesEnvironment.Server.ToWebSocketNetworkHost)), HarmonyPrefix]
    private static void MakeWsInsecure(ref bool isSecure)
    {
        isSecure = false;
    }

    [HarmonyPatch(typeof(PlatformServicesInitialiser), nameof(PlatformServicesInitialiser.GetAntiCheatService)), HarmonyPrefix]
    private static bool BypassEac(ref IAntiCheatClientService __result)
    {
        __result = new DefaultAntiCheatClientService();
        return false;
    }
}
