using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using FG.Common;
using FGClient;
using HarmonyLib;
using Newtonsoft.Json.Utilities;
using UnityEngine;

//TODO dont always send updates to client, register them on the server and use that info to send later e.g. on a tickrate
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
            Application.Quit();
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

    // [HarmonyPatch(typeof(NetMotorTasksSnapshot), nameof(NetMotorTasksSnapshot.FromMotorAgent)), 
    //  HarmonyPatch(typeof(NetMotorAgentStateSnapshot), nameof(NetMotorAgentStateSnapshot.FromMotorAgent)), HarmonyPostfix]
    // private static void ChangeTasks(ref SnapshotChange __result) => __result = SnapshotChange.Important;
}
