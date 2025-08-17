using Catapult.Protocol;
using Catapult.Protocol.Internal;
using Catapult.Services.Login.Protocol.Client.Requests;
using Catapult.Services.Login.Protocol.Client.Responses;
using FallGuysServer.Catapult;
using FallGuysServer.Catapult.Utils;
using WebSocketSharp;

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
        using var db = new AccountDatabase();
        Message message = e.RawData.Deserialize();
        Console.WriteLine("CLIENT -> LOGIN | Type = {0}", message.GetTypeName());

        if (message is Message<LoginRequest> loginRequest)
        {
            var user = db.Users.FirstOrDefault(u => u.Token == loginRequest.Body.IdentityToken);
            if (user != null)
            {
                SessionTokenResponse response = new("sessionToken" + loginRequest.Body.IdentityToken,
                    "accountId" + user.Profile.Id, ["User"], "http://192.168.1.9:5091/content", "test1",
                    CurrentContentEtag, "0", new Dictionary<string, string>());
                Result<SessionTokenResponse> result = new(response);
                if (loginRequest.Body.ContentETag != CurrentContentEtag)
                {
                    result.Error = new ErrorDescription()
                    {
                        ErrorCode = 473 //contentupdatestep.doeshandle says it needs a 471 to update
                    };
                }

                ReplyTo(message, result);
            }
            else
            {
                SessionTokenResponse response;
                Result result = new Result();
                result.Error = new ErrorDescription()
                {
                    ErrorCode = 403 //contentupdatestep.doeshandle says it needs a 471 to update
                };

                ReplyTo(message, result);
            }
        }
    }

    protected override void OnClose(CloseEventArgs e)
    {
        Console.WriteLine($"Closed connection: {e.Reason}");
    }
}
