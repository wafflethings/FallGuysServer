using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.Catapult.Cms;

public class ServerParsingUtilsLogger : ILogger
{
    public void Warning(object message)
    {
        Console.Error.WriteLine(message);
    }

    public void ErrorFormat(string format, params object[] args)
    {
        Console.Error.WriteLine(format, args);
    }
}
