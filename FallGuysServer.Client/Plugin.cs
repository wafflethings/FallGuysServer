using System;
using System.Collections;
using BepInEx;
using FG.Common.CatapultServices;
using FGClient;
using FGClient.CatapultServices;
using HarmonyLib;
using UnityEngine;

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
    private static IEnumerator ChangeServicesEnvironment(SplashScreenViewModel __instance, IEnumerator result)
    {
        // runs original enumerator code
        while (result.MoveNext())
        {
            yield return result.Current;
        }

        Debug.Log($"Current env: {__instance._servicesEnvironment.LoginServer} {__instance._servicesEnvironment.GatewayServer} {__instance._servicesEnvironment.AnalyticsServer}");
       
        ServicesEnvironment env = ScriptableObject.CreateInstance<ServicesEnvironment>();
        __instance._servicesEnvironment = env;
    }
}
