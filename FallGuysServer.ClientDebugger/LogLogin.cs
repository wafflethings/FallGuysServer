using System.Collections;
using Catapult.Network.Gateway.States;
using Catapult.Network.RemoteServices;
using Catapult.Network.Requests;
using Catapult.Network.Requests.ErrorHandling;
using Catapult.Protocol;
using Catapult.Services;
using Catapult.Services.Login.Protocol.Client.Requests;
using HarmonyLib;
using UnityEngine;

namespace FallGuysServer.ClientDebugger;

[HarmonyPatch]
public static class LogLogin
{
    [HarmonyPatch(typeof(LoginState), nameof(LoginState.LogInAndCreateAccountIfNecessary)), HarmonyPostfix]
    private static IEnumerator ChangeServicesEnvironment(IEnumerator __result, ILoginRemoteService service)
    {
        // runs original enumerator code
        while (__result.MoveNext())
        {
            yield return __result.Current;
        }
        
        Plugin.Logger.LogMessage($"Logging in with {service} ({service.GetType()})");
    }

    [HarmonyPatch(typeof(LoginRemoteService), nameof(LoginRemoteService.LoginWithDevice)), HarmonyPostfix]
    private static void LogLoginWithDevice(LoginRemoteService __instance, IRequestSender sender, RequestSenderConfig config, LoginRequest request)
    {
        Plugin.Logger.LogMessage($"Login from {__instance} {sender} {config} {request}");
    }

    [HarmonyPatch(typeof(RequestSenderWithErrorHandling), nameof(RequestSenderWithErrorHandling.SendRequest)), HarmonyPostfix]
    public static void LogSendRequest(RequestSenderWithErrorHandling __instance, Message message)
    {
        Plugin.Logger.LogMessage($"RequestSenderWithErrorHandling.SendRequest({message.GetType()}) - _requestSender = {__instance._requestSender}");
    }

    [HarmonyPatch(typeof(ActiveRequest), nameof(ActiveRequest.Send)), HarmonyPostfix]
    private static void LogActiveReq(ActiveRequest __instance)
    {
        Plugin.Logger.LogMessage($"ActiveRequest {__instance.GetType()} {__instance._sendOperationSpawner}");
    }

    [HarmonyPatch(typeof(RemoteServiceBase), nameof(RemoteServiceBase.Init)), HarmonyPostfix]
    private static void LogConnection(RemoteServiceBase __instance)
    {
        Plugin.Logger.LogMessage($"RSB Con: {__instance.Connection.GetType()}");
    }
}
