using FG.Common;
using FG.Common.CMS;
using FG.Common.Utils;
using HarmonyLib;
using UnityEngine;

namespace FallGuysServer.GameServer;

[HarmonyPatch]
public class ServerGameStateView : IGameStateView
{
    public ServerGameManager? GameManager;
    
    public bool IsPlayer(GameObject potentialPlayer) => potentialPlayer.GetComponent<FallGuysCharacterController>() != null;

    public bool IsPlayerCollider(Collider potentialCollider)
    {
        if (GameManager != null)
        {
            return GameManager.IsPlayerCollider(potentialCollider);
        }
        Plugin.Log.LogWarning("[ServerGameStateView] Attempting to check if collider belongs to player before the game manager was set up. Fetching via GetComponent.");
        return potentialCollider.gameObject.IsPlayerLayer();
    }

    public bool IsPlayerCollider(Collider potentialCollider, out FallGuysCharacterController fgcc)
    {
        if (GameManager != null)
        {
            return GameManager.IsPlayerCollider(potentialCollider, out fgcc);
        }
        if (potentialCollider.gameObject.IsPlayerLayer())
        {
            Debug.LogWarning("[ServerGameStateView] Attempting to check if collider belongs to player before the game manager was set up. Fetching via GetComponent.");
            fgcc = potentialCollider.gameObject.GetComponentInParent<FallGuysCharacterController>();
            return fgcc != null;
        }
        fgcc = null;
        return false;
    }

    public bool IsPlayerOrRagdollCollider(Collider potentialPlayerCollider)
    {
        if (GameManager != null)
        {
            return GameManager.IsPlayerOrRagdollCollider(potentialPlayerCollider);
        }
        Plugin.Log.LogWarning("[ServerGameStateView] Attempting to check if collider belongs to player or ragdoll before the game manager was set up. Fetching via GetComponent.");
        return potentialPlayerCollider.gameObject.IsPlayerOrRagdollLayer();
    }

    public bool IsPlayerOrRagdollCollider(Collider potentialCollider, out FallGuysCharacterController fgcc)
    {
        if (GameManager != null)
        {
            return GameManager.IsPlayerOrRagdollCollider(potentialCollider, out fgcc);
        }
        if (potentialCollider.gameObject.IsPlayerOrRagdollLayer())
        {
            Plugin.Log.LogWarning("[ServerGameStateView] Attempting to check if collider belongs to player or ragdoll before the game manager was set up. Fetching via GetComponent.");
            fgcc = potentialCollider.gameObject.GetComponentInParent<FallGuysCharacterController>();
            return fgcc != null;
        }
        fgcc = null;
        return false;
    }

    public MPGNetObject? GetNetObjectByID(MPGNetID mpgNetID) => GameManager?.GetNetObjectByID(mpgNetID);

    public bool CanCompleteObjectives(MPGNetObject otherNetObject)
    {
        if (otherNetObject.spawnObjectType() != EnumSpawnObjectType.PLAYER)
        {
            return otherNetObject.spawnObjectType() == EnumSpawnObjectType.NPC;
        }
        return true;
    }
    
    public string PlayerNameForPlayerId(uint playerID) => throw new Exception($"PlayerNameForPlayerId {playerID}");
    public string PlayerPlatformForPlayerId(uint playerID) => throw new Exception($"PlayerPlatformForPlayerId {playerID}");
    public string PlayerNameForNetId(MPGNetID netID) => throw new Exception($"PlayerNameForNetId {netID}");
    public string PlayerPlatformForNetId(MPGNetID netID) => throw new Exception($"PlayerPlatformForNetId {netID}");
    public int CurrentTeamScore(int teamId) => throw new Exception($"CurrentTeamScore {teamId}");
    public float GetCurrentEstimatedLatencyFor(MPGNetObject netObject) => 0; //todo fix this

    public bool IsNetworkedGame => GlobalGameStateServer.Instance.NetworkManager != null;
    public bool IsGameServer => true;
    public bool IsLocalGameClient => false;
    public bool HasGameClient => false;
    public bool IsComboServer => false;
    public bool IsStandaloneServer => true;
    public bool IsGameCountingDown => GameManager?.GameSession.IsStartCountdownActive ?? false;
    public bool IsGamePlaying => GameManager?.GameSession.IsCountdownOrPlaying ?? false;
    public bool IsGameEnded => GameManager?.GameSession.IsGameOver ?? false;
    public bool IsGameAlive => !GameManager?.IsShutdown ?? false;
    public bool IsGameLevelLoaded => GameManager?.IsGameLevelLoaded ?? false;
    public string GameLevelName => CMSLoader.Instance.CMSData.Rounds.TryGetValue(NetworkGameData.currentGameOptions_._roundID, out Round round) ? round.DisplayName.Text : "NO NAME FOUND";
    public float CountdownTimeRemaining => GameManager?.GameSession.StartCountdownTimeRemaining ?? 0;
    public float GameplayTimeRemaining => GameManager?.GameSession.GamePlayingTimeRemaining ?? 0;
    public bool ShouldDisplayTimeRemainingNow => GameManager?.GameSession.ShouldDisplayTimeRemainingNow ?? false;
    public float GameplayTimeElapsed => GameManager?.GameSession.SimulationTime ?? 0;
    public float RoundProportionElapsed => GameManager?.GameSession.RoundProportionElapsed ?? 0;
    public float DiscreteRoundProportionElapsed => GameManager?.GameSession.DiscreteRoundProportionElapsed ?? 0;
    public float SimulationTime => GameManager?.GameSession.SimulationTime ?? 0;
    public float SimulationDeltaTime => GameManager?.GameSession.SimulationDeltaTime ?? 0;
    public float SimulationFixedTime => GameManager?.GameSession.SimulationFixedTime ?? 0;
    public float SimulationFixedDeltaTime => GameManager?.GameSession.SimulationFixedDeltaTime ?? 0;
    public float PlayoutBufferLength => FG_NetworkManager.PlayoutBufferLength;
    public float CurrentEstimatedLatency => 0;
    public ScreenManager.CanvasType Canvas { get; }
    public int RoundRandomSeed => NetworkGameData.currentGameOptions_._randomSeed;

    /// <summary>
    /// in the normal game, this is where GameStateView.Instance is set to GlobalGameStateClient.Instance.GameStateView
    /// </summary>
    [HarmonyPatch(typeof(StandaloneClientInitialisationStatic), nameof(StandaloneClientInitialisationStatic.AfterSceneLoad)), HarmonyPostfix]
    private static void SetGameStateViewInstance()
    {
        GameStateView.Instance = GlobalGameStateServer.Instance.GameStateView;
    }
    
}
