using Catapult.Network;
using Catapult.Protocol;
using Catapult.Services.Login.Protocol.Client.Requests;
using Catapult.Services.Login.Protocol.Client.Responses;
using Newtonsoft.Json;
using ProtoBuf;
using ProtoBuf.Meta;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace FallGuysServer.Login;

public class LoginServerBehaviour : WebSocketBehavior
{
    protected override void OnOpen()
    {
        Console.WriteLine("Opened connection.");
    }

    protected override void OnMessage(MessageEventArgs e)
    {
        Console.WriteLine($"Message received: {e.Data}");

        Message message = Serialization.Deserialize(e.RawData);
        Console.WriteLine("CLIENT -> LOGIN | Type = {0}", message.GetTypeName());

        if (message is Message<LoginRequest> loginRequest)
        {
            // TODO write response
        }
    }

    protected override void OnClose(CloseEventArgs e)
    {
        Console.WriteLine($"Closed connection: {e.Reason}");
    }
}
