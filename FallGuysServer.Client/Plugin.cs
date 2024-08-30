using System;
using System.Collections;
using BepInEx;
using Catapult.Credentials;
using Catapult.Network.Gateway.States;
using Catapult.Network.RemoteServices;
using FG.Common;
using FG.Common.CatapultServices;
using FG.Common.Character.MotorSystem;
using FGClient;
using FGClient.CatapultServices;
using HarmonyLib;
using UniRx;
using UnityEngine;
using UnityEngine.Networking;

//TODO sync start of simulation time on client and server
namespace FallGuysServer.Client;

[HarmonyPatch]
[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    private const string Guid = "wafflethings.fgpsclient";
    private const string Name = "FallGuys Private Server";
    private const string Version = "1.0.0";

    public static ServicesEnvironment ServicesEnvironment;

    private void Awake()
    {
        Harmony harmony = new(Guid);
        harmony.PatchAll();
        // GlobalGameStateClient.Instance.gameObject.AddComponent<DebugConnectionUi>();
    }

    [HarmonyPatch(typeof(SplashScreenViewModel), nameof(SplashScreenViewModel.LoadServicesData)), HarmonyPostfix]
    private static IEnumerator ChangeServicesEnvironment(IEnumerator __result, SplashScreenViewModel __instance)
    {
        // runs original enumerator code
        while (__result.MoveNext())
        {
            yield return __result.Current;
        }

        ServicesEnvironment = ScriptableObject.CreateInstance<ServicesEnvironment>();
        __instance._servicesEnvironment = ServicesEnvironment;
        ServicesEnvironment.LoginServer.Address = "192.168.1.9";
        ServicesEnvironment.LoginServer.Port = 443;
        ServicesEnvironment.GatewayServer.Address = "192.168.1.9";
        ServicesEnvironment.GatewayServer.Port = 80;
        ServicesEnvironment.AnalyticsServer.Address = "192.168.1.9";
        ServicesEnvironment.AnalyticsServer.Port = 160;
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

    private static Debug_GuidCredentialProvider s_debugGuidCredentialProvider = new("DebugFgpsGuid");
    
    [HarmonyPatch(typeof(SteamIdentityProvider.SteamCredentialProvider), nameof(SteamIdentityProvider.SteamCredentialProvider.GetCredential)), HarmonyPrefix]
    private static bool DebugReplaceSteamCredentials(ref IObservable<LoginCredential> __result)
    {
        __result = s_debugGuidCredentialProvider.GetCredential();
        return false;
    }
}
