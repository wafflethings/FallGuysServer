using FG.Common;
using FGClient;

namespace FallGuysServer.GameServer.States;

public abstract class ServerGameState : GameStateMachine.IGameState
{
    protected readonly GameStateMachine _gsm;
    protected readonly ServerGameStateData _gameStateData;
    
    public abstract void Initialise();
    public abstract void ProcessDebugInput();
    public abstract void ProcessInput();
    public abstract void OnDisconnect();
    public abstract void Update(float deltaTime);
    public abstract void FixedUpdate(float fixedDeltaTime);
    public abstract void Teardown();

    protected ServerGameState(GameStateMachine gsm, ServerGameStateData gameStateData)
    {
        _gsm = gsm;
        _gameStateData = gameStateData;
    }
}
