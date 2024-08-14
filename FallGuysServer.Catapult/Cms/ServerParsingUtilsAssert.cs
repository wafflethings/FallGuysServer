using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.Catapult.Cms;

public class ServerParsingUtilsAssert : IAsserts
{
    public void IsTrue(bool condition, string message)
    {
        if (condition)
        {
            return;
        }
        Console.Error.WriteLine($"Failed assert: {message}");
    }

    public void Fail(string message)
    {

    }

    public void IsNotNull<T>(T value, string message) where T : class
    {

    }

    public void IsNotNull(object value, string message)
    {

    }
}
