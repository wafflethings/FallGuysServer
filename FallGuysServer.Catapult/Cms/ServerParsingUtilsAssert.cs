using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.Catapult.Cms;

public class ServerParsingUtilsAssert : IAsserts
{
    public void IsTrue(bool condition, string message)
    {
        Console.WriteLine($"JSON | IsTrue assert {message} is {condition}");
    }

    public void Fail(string message)
    {
        Console.WriteLine($"JSON | Failed assert {message}");
    }

    public void IsNotNull<T>(T value, string message) where T : class
    {
        Console.WriteLine($"JSON | IsNotNull assert {message} for {value}");
    }

    public void IsNotNull(object value, string message)
    {
        Console.WriteLine($"JSON | IsNotNull assert {message} for object {value}");
    }
}
