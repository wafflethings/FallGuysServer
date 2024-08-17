using System.Collections;
using FG.Common;
using FG.Common.CMS;
using FGClient;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallGuysServer.GameServer.States;

public class ServerLoadingState : ServerGameState
{
    private ServerGameManager _serverGameManager;
    private Round _round;
    
    
    public ServerLoadingState(Round round, GameStateMachine gsm, ServerGameStateData gameStateData) : base(gsm, gameStateData)
    {
        _round = round;
    }

    public override void Initialise()
    {
        _serverGameManager = new ServerGameManager(_gameStateData.NetObjectManager);
        GlobalGameStateServer.Instance.GameStateView.GameManager = _serverGameManager;
        NetworkGameData.currentGameOptions_ = new NetworkGameOptions
        {
            _currentParticipantCount = 1, // MAJOR TODO change this
            TeamMode = _round.GameRules.TeamMode,
            TeamCount = _round.GameRules.TeamCount,
            RequiredTeamEliminations = _round.GameRules.RequiredTeamEliminations,
            IsScoringGame = _round.GameRules.IsScoringGame,
            ScoreTarget = _round.GameRules.ScoreTarget,
            _gameDuration = new GameDurationSettings
            {
                _initialGameDuration = _round.GameRules.Duration,
                _gameTimerVisibility = _round.GameRules.TimerVisibilityThreshold,
                _lobbyTimeoutRemaining = 0 //no idea what this does
            },
            _loadingScreenAssetName = _round.LoadingScreenName,
            _maxParticipantsToStart = _round.GameRules.MaxParticipants,
            _minParticipantsToStart = _round.GameRules.MinParticipants,
            _playerNameMaxDistance = _round.PlayerNameMaxDistance,
            _randomSeed = UnityEngine.Random.Range(1, 1000000000), //almost sure this isnt faithful to the original server but its just a seed
            _roundID = _round.Id,
            EndRoundIfEnoughTeamsQuit = _round.GameRules.EndRoundIfEnoughTeamsQuit,
            IsFinalRound = false,
            RoundIndex = 0,
            GameManagerSpawnType = _round.GameRules.GameManagerSpawnType,
            OvertimeMode = _round.GameRules.OvertimeMode,
            OvertimeAmount = _round.GameRules.OvertimeAmount,
            RoundEndCondition = _round.GameRules.RoundEndCondition,
            QualificationPercentage = _round.GameRules.QualificationPercentage,
            SquadsQualificationPercentage = _round.GameRules.SquadsQualificationPercentage
        };
        
        GlobalGameStateServer.Instance.StartCoroutine(LoadLevelAndSendRequest());
    }

    private IEnumerator LoadLevelAndSendRequest()
    {
        Plugin.Log.LogMessage($"[ServerLoadingState] Loading round {NetworkGameData.currentGameOptions_._roundID} with scene {_round.SceneName}");

        while (!SceneManager.LoadSceneAsync(_round.SceneName).isDone)
        {
            Plugin.Log.LogMessage("Loading...");
            yield return null;
        }

        _serverGameManager.GameLevelLoaded();
        
        Plugin.Log.LogError($"[ServerLoadingState] Loaded into scene {SceneManager.GetActiveScene().name}! Sending GameMessageServerGameDataOptions.");
        
        GlobalGameStateServer.Instance.SendToAllClients(new GameMessageServerGameDataOptions
        {
            _gameOptions = NetworkGameData.currentGameOptions_
        }, FG_NetworkManager.DeliveryType.Reliable);
    }

    public override void ProcessDebugInput()
    {
    }

    public override void ProcessInput()
    {
    }

    public override void OnDisconnect()
    {
        throw new NotImplementedException();
    }

    public override void Update(float deltaTime)
    {
        _serverGameManager.Update(deltaTime);
    }

    public override void FixedUpdate(float fixedDeltaTime)
    {
        _serverGameManager.FixedUpdate(fixedDeltaTime);
    }

    public override void Teardown()
    {
        _serverGameManager.Shutdown();
    }
}
