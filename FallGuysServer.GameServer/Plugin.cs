using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using FG.Common;
using FGClient;
using HarmonyLib;
using Newtonsoft.Json.Utilities;
using UnityEngine;

namespace FallGuysServer.GameServer;

[HarmonyPatch]
[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    private const string Guid = "wafflethings.fgpsserver";
    private const string Name = "FGPS Game Server";
    private const string Version = "1.0.0";
    
    public static ManualLogSource Log;
    public static FG_NetworkManager? NetworkManager;
    
    private void Awake()
    {
        Harmony harmony = new(Guid);
        harmony.PatchAll();
        Log = Logger;

        if (!ConfigureNetworkSettings())
        {
            return;
        }
    }

    private bool ConfigureNetworkSettings()
    {
        UnityNetworkingGameConnection.NoMessageBuffer = true; // no idea why this fixes it - may need to reimplement msg buffer - this fucking sucks TODO
        
        FieldInfo? instance = typeof(ServerGameStateActions).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
        if (instance == null)
        {
            Logger.LogError("Could not set ServerGameStateActions._instance! Field not found.");
            return false;
        }
        instance.SetValue(null, new GameStateServerActions());

        return true;
    }

    [HarmonyPatch(typeof(GraphicsSettings), nameof(GraphicsSettings.ApplySettings)), HarmonyPostfix]
    private static void ConfigureGameSettings()
    {
        Screen.SetResolution(1080, 720, FullScreenMode.Windowed, 30);
        QualitySettings.SetQualityLevel(QualitySettings.names.IndexOf(settingName => settingName == "Low"));
    }

    [HarmonyPatch(typeof(ClientGameStateView), "get_" + nameof(ClientGameStateView.IsGameServer)), HarmonyPrefix]
    private static bool SetIsGameServer(ref bool __result)
    {
        __result = true;
        return false; //todo replace this, implement servergamestateview
    }
}
