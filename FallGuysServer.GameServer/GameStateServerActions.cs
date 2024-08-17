using System.Diagnostics;
using FG.Common;
using FG.Common.Network;
using UnityEngine;

namespace FallGuysServer.GameServer;

public class GameStateServerActions : IGameStateServerActions
{
    public void MarkPlayerAsSuccessful(MPGNetObject playerNetObject, bool shouldDespawn)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void MarkTeamAsSuccessful(int teamId, bool shouldDespawn)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void EliminateParticipant(MPGNetObject playerNetObject, bool isCheater)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void RequestDestroy(MPGNetObject go)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void BootstrapNetworkObject(MPGNetObjectBootstrapper bootstrapper, Action<GameObject> fixupNewObject)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void BootstrapNetworkObject(MPGNetObjectBootstrapper bootstrapper, Vector3 spawnPosition, Quaternion spawnRotation, Vector3 spawnScale, Action<GameObject> fixupNewObject)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void PossessNetworkObject(MPGNetObjectPossessable possessable)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void PlayNamedActionOnObject(IUniqueSceneIdComponent component, int actionIndex)
    {
        Plugin.Log.LogWarning($"PlayNamedActionOnObject(IUniqueSceneIdComponent {component}, int {actionIndex})");
        // (component as StaticNetworkedObject).networkedActions[actionIndex].action.Invoke();
    }

    public void PlayNamedActionOnObject(MPGNetObject mpgNetObject, int actionIndex)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void AwardTeamPoints(int teamId, int amount)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void AwardAllTeamsPoints(int amount)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void SetTeamScore(int teamId, int newScore)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void AwardPoints(MPGNetObject playerNetObj, int amount)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void SetScore(MPGNetObject playerNetObj, int newScore)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void TeleportNetObject(MPGNetObject netObject, Vector3 targetPosition, Quaternion targetRotation)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void IncreasePlayingTime(float amountInSeconds)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void DecreasePlayingTime(float amountInSeconds)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void SetPlayingTimeRemaining(float newTimeRemaining)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }

    public void SetJumbotronDisplay(JumbotronDisplayNetworkData displaydata)
    {
        Plugin.Log.LogWarning($"Unimplemented server action called from {new StackTrace()}");
    }
}
