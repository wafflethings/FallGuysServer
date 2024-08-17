using FG.Common;
using HarmonyLib;
using UnityEngine;

namespace FallGuysServer.GameServer;

[HarmonyPatch]
public class ServerGameStateView : IGameStateView
{
    public ServerGameManager? GameManager;
    
    public bool IsPlayer(GameObject potentialPlayer)
    {
        throw new NotImplementedException();
    }

    public bool IsPlayerCollider(Collider potentialCollider)
    {
        throw new NotImplementedException();
    }

    public bool IsPlayerCollider(Collider potentialCollider, out FallGuysCharacterController fgcc)
    {
        throw new NotImplementedException();
    }

    public bool IsPlayerOrRagdollCollider(Collider potentialPlayerCollider)
    {
        throw new NotImplementedException();
    }

    public bool IsPlayerOrRagdollCollider(Collider potentialCollider, out FallGuysCharacterController fgcc)
    {
        throw new NotImplementedException();
    }

    public MPGNetObject GetNetObjectByID(MPGNetID mpgNetID)
    {
        throw new NotImplementedException();
    }

    public bool CanCompleteObjectives(MPGNetObject otherNetObject)
    {
        throw new NotImplementedException();
    }

    public string PlayerNameForPlayerId(uint playerID)
    {
        throw new NotImplementedException();
    }

    public string PlayerPlatformForPlayerId(uint playerID)
    {
        throw new NotImplementedException();
    }

    public string PlayerNameForNetId(MPGNetID netID)
    {
        throw new NotImplementedException();
    }

    public string PlayerPlatformForNetId(MPGNetID netID)
    {
        throw new NotImplementedException();
    }

    public int CurrentTeamScore(int teamId)
    {
        throw new NotImplementedException();
    }

    public float GetCurrentEstimatedLatencyFor(MPGNetObject netObject)
    {
        throw new NotImplementedException();
    }

    public bool IsNetworkedGame => GlobalGameStateServer.Instance.NetworkManager != null;
    public bool IsGameServer => true;
    public bool IsLocalGameClient => false;
    public bool HasGameClient => false;
    public bool IsComboServer => false;
    public bool IsStandaloneServer => true;
    public bool IsGameCountingDown => GameManager?.GameSession.IsStartCountdownActive ?? false;
    public bool IsGamePlaying => GameManager?.GameSession.IsStartCountdownActive ?? false;
    public bool IsGameEnded => GameManager?.GameSession.IsGameOver ?? false;
    public bool IsGameAlive => !GameManager?.IsShutdown ?? false;
    public bool IsGameLevelLoaded => GameManager.IsGameLevelLoaded;
    public string GameLevelName { get; }
    public float CountdownTimeRemaining { get; }
    public float GameplayTimeRemaining { get; }
    public bool ShouldDisplayTimeRemainingNow { get; }
    public float GameplayTimeElapsed { get; }
    public float RoundProportionElapsed { get; }
    public float DiscreteRoundProportionElapsed { get; }
    public float SimulationTime { get; }
    public float SimulationDeltaTime { get; }
    public float SimulationFixedTime { get; }
    public float SimulationFixedDeltaTime { get; }
    public float PlayoutBufferLength { get; }
    public float CurrentEstimatedLatency { get; }
    public ScreenManager.CanvasType Canvas { get; }
    public int RoundRandomSeed { get; }

    /// <summary>
    /// in the normal game, this is where GameStateView.Instance is set to GlobalGameStateClient.Instance.GameStateView
    /// </summary>
    [HarmonyPatch(typeof(StandaloneClientInitialisationStatic), nameof(StandaloneClientInitialisationStatic.AfterSceneLoad)), HarmonyPostfix]
    private static void SetGameStateViewInstance()
    {
        GameStateView.Instance = GlobalGameStateServer.Instance.GameStateView;
    }
    
}
