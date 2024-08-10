using HarmonyLib;
using UnityEngine;
using UnityEngine.Networking;

namespace FallGuysServer.Client;

[HarmonyPatch]
public class AcceptAllCertHandler : CertificateHandler
{
    public override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }

    [HarmonyPatch(typeof(UnityWebRequest), nameof(UnityWebRequest.InternalSetDefaults)), HarmonyPostfix] // this is called in every constructor for UWR
    private static void SetCertHandler(UnityWebRequest __instance)
    {
        Debug.Log("     REPLACED CERT");
        __instance.certificateHandler = new AcceptAllCertHandler();
    }
}
