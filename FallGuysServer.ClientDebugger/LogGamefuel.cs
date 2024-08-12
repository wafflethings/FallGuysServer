using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Catapult.Network.Content;
using Catapult.Network.Gateway;
using Catapult.Network.Gateway.States;
using Catapult.Network.Requests.ErrorHandling;
using Catapult.Protocol;
using FG.Common.CMS;
using FGClient.CatapultServices;
using HarmonyLib;
using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.ClientDebugger;

[HarmonyPatch]
public static class LogGamefuel
{
    [HarmonyPatch(typeof(GamefuelContentService), nameof(GamefuelContentService.LoadCachedContent)), HarmonyPostfix]
    private static void LoadCached()
    {
        Plugin.Logger.LogMessage($"Cached");
    }
    
    [HarmonyPatch(typeof(GamefuelContentService), nameof(GamefuelContentService.DownloadContent)), HarmonyPostfix]
    private static void DownloadContent(string url, string contentVersion)
    {
        Plugin.Logger.LogMessage($"Content download {url} {contentVersion}");
    }

    [HarmonyPatch(typeof(ContentUpdateStep), nameof(ContentUpdateStep.RunStep), [typeof(Message), typeof(IContainStatusCode)]), HarmonyPostfix]
    private static void RunStep()
    {
        Plugin.Logger.LogMessage("RunStep");
    }

    [HarmonyPatch(typeof(LoginState), nameof(LoginState.GetCachedETag)), HarmonyPostfix]
    private static void LogEtag(IContentDetailsStore store, string __result)
    {
        Plugin.Logger.LogMessage($"{store.GetType()} store has etag {__result}");
    }

    [HarmonyPatch(typeof(CatapultServicesManager), nameof(CatapultServicesManager.HandleConnected)), HarmonyPrefix]
    private static void LoadCmsData(CatapultServicesManager __instance)
    {
        Plugin.Logger.LogMessage($"Connected + parsing: {__instance._lastParsedContentVersion} {__instance._contentService.ContentVersion} {__instance._lastParsedUrlVersion} {__instance._contentService.ContentUrl}");
    }

    [HarmonyPatch(typeof(CatapultGatewayConnectionManager), nameof(CatapultGatewayConnectionManager.RegisterToContentUpdateNotifications)), HarmonyPostfix]
    private static void LogRegisterToUpdate(CatapultGatewayConnectionManager __instance)
    {
        Plugin.Logger.LogMessage("REGISTERED FOR UPDATE!!!!!!");
    }

    [HarmonyPatch(typeof(GamefuelContentDownloader), nameof(GamefuelContentDownloader.DownloadContent)), HarmonyPostfix]
    private static void LogDownload(string url)
    {
        Plugin.Logger.LogMessage($"Full DL link is {url}");
    }
    
    [HarmonyPatch(typeof(Parsing), nameof(Parsing.ParseDictionaries)), HarmonyPrefix]
    private static void LogCmsParse(object obj, Dictionary<string, object> data)
    {
        foreach (KeyValuePair<string, object> kvp in data)
        {
            Plugin.Logger.LogMessage($"{kvp.Key} : {kvp.Value}");
        }
        Plugin.Logger.LogMessage($"Parsing {obj}");
        
        List<FieldInfo> list = new();
        list.AddRange(obj.GetType().GetFields());
        
        foreach (FieldInfo item in list)
        {
            Plugin.Logger.LogMessage($"Field type {item.FieldType}");
            Type fieldType = item.FieldType;
            object[] customAttributes;
            if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(Dictionary<, >))
            {
                customAttributes = fieldType.GetGenericArguments()[1].GetCustomAttributes(inherit: true);
            }
            else
            {
                if (!fieldType.BaseType.IsGenericType || !(fieldType.BaseType.GetGenericTypeDefinition() == typeof(Dictionary<, >)))
                {
                    continue;
                }
                customAttributes = fieldType.BaseType.GetGenericArguments()[1].GetCustomAttributes(inherit: true);
            }
            Plugin.Logger.LogMessage("parse3");
            object[] array = customAttributes;
            for (int i = 0; i < array.Length; i++)
            {
                Plugin.Logger.LogMessage($"Attribute {array[i]}");
                Plugin.Logger.LogMessage("parse4");
                CMSGroup cMSGroup = ((Attribute)array[i]) as CMSGroup;
                Plugin.Logger.LogMessage("parse5");
                if (cMSGroup != null)
                {
                    string key = cMSGroup.Key;
                    Plugin.Logger.LogMessage($"Checking if group has {key}");
                    List<object> list2 = (List<object>)data[key];
                    Type type = item.FieldType;
                    if (!type.IsGenericType)
                    {
                        type = type.BaseType;
                    }
                }
            }
        }
    }
}
