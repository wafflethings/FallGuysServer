using UnityEngine;

namespace FallGuysServer.Catapult.Cms;

public class ServerLogHandler : ILogHandler
{
    public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
    {
        
    }

    public void LogException(Exception exception, UnityEngine.Object context)
    {

    }
}
