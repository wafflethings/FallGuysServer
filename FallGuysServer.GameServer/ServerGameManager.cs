using FG.Common;

namespace FallGuysServer.GameServer;

public class ServerGameManager : GameManager
{
    public ServerGameSession GameSession { get; private set; }
    public bool IsGameLevelLoaded { get; private set; }
    public bool IsShutdown { get; private set; }

    public ServerGameManager(MPGNetObjectManager netObjectManager) : base(netObjectManager)
    {
        GameSession = new ServerGameSession();
        GameSession.OnGameSessionStateChange += OnGameSessionStateChange;
    }

    private void OnGameSessionStateChange()
    {
        Plugin.Log.LogMessage($"GameSession State Change: {GameSession.CurrentSessionState}");
    }

    public void GameLevelLoaded()
    {
        //TODO copy GameLevelLoaded from ClientGameManager
        IsGameLevelLoaded = true;
    }

    public void FixedUpdate(float fixedDeltaTime)
    {
        GameSession.FixedUpdateState(fixedDeltaTime);
    }

    public void Update(float deltaTime)
    {
        GameSession.UpdateState(deltaTime);
    }

    public override void Shutdown()
    {
        IsShutdown = true;
        GlobalGameStateServer.Instance.GameStateView.GameManager = null;
        GameSession.EndSession();
    }
}
