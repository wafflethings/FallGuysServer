using System;
using System.Collections;
using BepInEx;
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
        
        Debug.Log($"Current env: {__instance._servicesEnvironment.LoginServer.Address} {__instance._servicesEnvironment.GatewayServer.Address} {__instance._servicesEnvironment.AnalyticsServer.Address}");
        Debug.Log($"Current ports: {__instance._servicesEnvironment.LoginServer.Port} {__instance._servicesEnvironment.GatewayServer.Port} {__instance._servicesEnvironment.AnalyticsServer.Port}");
       
        ServicesEnvironment env = ScriptableObject.CreateInstance<ServicesEnvironment>();
        env.LoginServer.Address = "127.0.0.1";
        env.LoginServer.Port = 443;
        __instance._servicesEnvironment = env;
    }

    [HarmonyPatch(typeof(ServicesEnvironment.Server), nameof(ServicesEnvironment.Server.ToWebSocketNetworkHost)), HarmonyPrefix]
    private static void MakeWsInsecure(ref bool isSecure)
    {
        Debug.Log("Made insecure");
        isSecure = false;
    }
}
