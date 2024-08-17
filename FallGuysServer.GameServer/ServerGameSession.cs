using FG.Common;

namespace FallGuysServer.GameServer;

public class ServerGameSession : GameSession
{
    private readonly NetworkTimeManager _networkTimeManager = new(0f);
    private readonly NetworkTimeManager _networkFixedTimeManager = new(0f);
    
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
