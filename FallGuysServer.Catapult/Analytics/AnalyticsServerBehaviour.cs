using Catapult.Protocol;
using FallGuysServer.Catapult.Utils;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace FallGuysServer.Catapult.Analytics;

public class AnalyticsServerBehaviour : BaseServerBehaviour
{
    protected override void OnOpen()
    {
        Console.WriteLine("Opened connection.");
    }

    protected override void OnMessage(MessageEventArgs e)
    {
        Console.WriteLine($"Message received: {e.Data}");

        Message message = Serialization.Deserialize(e.RawData);
        Console.WriteLine("CLIENT -> ANALYTICS | Type = {0}", message.GetTypeName());
    }

    protected override void OnClose(CloseEventArgs e)
    {
        Console.WriteLine($"Closed connection: {e.Reason}");
    }
}
