using FG.Common;

namespace FallGuysServer.GameServer;

public class ServerGameSession : GameSession
{
    private readonly NetworkTimeManager _networkTimeManager = new(0f);
    private readonly NetworkTimeManager _networkFixedTimeManager = new(0f);

    public override float SimulationTime => !IsGamePlaying && !IsGameOver ? 0 : _networkTimeManager.SmoothedExtrapolatedRemoteTime;
    public float SimulationDeltaTime => _networkTimeManager.SmoothedExtrapolatedRemoteTimeStep;
    public override float SimulationFixedTime => !IsGamePlaying && !IsGameOver ? 0 : _networkFixedTimeManager.SmoothedExtrapolatedRemoteTime;
    public float SimulationFixedDeltaTime => _networkFixedTimeManager.SmoothedExtrapolatedRemoteTimeStep;
    
    public override void OnStartCountdown()
    {
        
    }

    public void FixedUpdateState(float fixedDeltaTime)
    {
        FixedUpdate(fixedDeltaTime);
        if (CurrentSessionState == SessionState.Playing)
        {
            _networkFixedTimeManager.UpdateSimulationTime(fixedDeltaTime);
        }
    }
    
    public void UpdateState(float deltaTime)
    {
        Update();
        if (CurrentSessionState == SessionState.Playing)
        {
            _networkTimeManager.UpdateSimulationTime(deltaTime);
        }
    }
}
