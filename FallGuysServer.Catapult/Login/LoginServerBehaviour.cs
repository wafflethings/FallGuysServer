using System.Runtime.CompilerServices;
using Catapult.Protocol;
using Catapult.Protocol.Headers;
using Catapult.Protocol.Internal;
using Catapult.Services.Gateway.Protocol.Client;
using Catapult.Services.Login.Protocol.Client.Requests;
using Catapult.Services.Login.Protocol.Client.Responses;
using FallGuysServer.Catapult.Utils;
using Newtonsoft.Json;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace FallGuysServer.Catapult.Login;

public class LoginServerBehaviour : BaseServerBehaviour
{
    public string CurrentContentEtag = "1234";
    protected override void OnOpen()
    {
        Console.WriteLine("Opened connection.");
    }

    protected override void OnMessage(MessageEventArgs e)
    {
        Message message = e.RawData.Deserialize();
        Console.WriteLine("CLIENT -> LOGIN | Type = {0}", message.GetTypeName());

        if (message is Message<LoginRequest> loginRequest)
        {
            SessionTokenResponse response = new("sessionToken", "accountId", ["User"], "http://localhost:5091/content", "test1", CurrentContentEtag, "0", new Dictionary<string, string>());
            Result<SessionTokenResponse> result = new(response);
            if (loginRequest.Body.ContentETag != CurrentContentEtag)
            {
                result.Error = new ErrorDescription()
                {
                    ErrorCode = 471 //contentupdatestep.doeshandle says it needs a 471 to update
                };
            }
            ReplyTo(message, result);
        }
    }

    protected override void OnClose(CloseEventArgs e)
    {
        Console.WriteLine($"Closed connection: {e.Reason}");
    }
}
