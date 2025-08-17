using Catapult.Protocol;
using Catapult.Protocol.Headers;
using Catapult.Protocol.Internal;
using Catapult.Services.Login.Protocol.Client.Requests;
using Catapult.Services.Login.Protocol.Client.Responses;
using FallGuys.Player.Protocol.Client.Profile;
using FallGuysServer.Catapult;
using FallGuysServer.Catapult.Utils;
using Microsoft.EntityFrameworkCore;
using WebSocketSharp;

namespace FallGuysServer.Catapult.Login;

public class LoginServerBehaviour : BaseServerBehaviour
{
    public string CurrentContentEtag = "1234";
    protected override void OnOpen()
    {
        Console.WriteLine("LOGIN | Opened connection.");
    }

    protected async override void OnMessage(MessageEventArgs e)
    {
        using var db = new AccountDatabase();
        Message message = e.RawData.Deserialize();
        Console.WriteLine("CLIENT -> LOGIN | Type = {0}", message.GetTypeName());

        if (message is Message<LookupIdentityRequest> lookupRequest)
        {
            Console.WriteLine("LOGIN -> ACCOUNTS | Lookup request received!");
            var user = await db.Users.FirstOrDefaultAsync(u => u.Token == lookupRequest.Body.IdentityToken);
            if (user != null)
            {
                LookupIdentityResponse response = new LookupIdentityResponse(user.Profile.Id);
                Result<LookupIdentityResponse> result = new(response);
                Console.WriteLine("LOGIN -> CLIENT | Type = {0}", result.GetTypeName());
                ReplyTo(message, result);
            }
            else
            {
                Result result = new Result();
                result.Error = new ErrorDescription()
                {
                    ErrorCode = 401
                };
                Console.WriteLine("LOGIN -> CLIENT | ERROR! Type = {0}", result.GetTypeName());
                ReplyTo(message, result);
            }
        }
        
        if (message is Message<CreateAccountRequest> createAccountReq)
        {
            Console.WriteLine("LOGIN -> ACCOUNTS | Now creating account!");
            Random rng = new Random();
            var newAccount = new User();
            var userId = Guid.NewGuid().ToString();
            var internalName = new PlayerNameDto(
                rng.Next(0, 190), 
                rng.Next(0, 96), 
                rng.Next(0, 198), 
                PlayerNameLanguage.En, 
                ""
            );
            
            Console.WriteLine("LOGIN -> ACCOUNTS | Lookup request received!");
            newAccount.KeycardId = rng.Next(0, 99999999);
            newAccount.Token = createAccountReq.Body.IdentityToken;
            newAccount.AccountType = createAccountReq.Body.IdentityType;
            newAccount.Profile = new ProfileDto(
                userId,
                "Amazon Prime",
                ["User"],
                internalName,
                "Amazon Prime"
            );
            db.Users.Add(newAccount);
            await db.SaveChangesAsync();

            var response = new AccountResponse(
                userId,
                ["User"],
                DateTime.Now,
                false,
                false,
                null,
                null,
                0,
                true
            );
            Result<AccountResponse> result = new(response);
            Console.WriteLine("LOGIN -> CLIENT | Type = {0}", result.GetTypeName());
            ReplyTo(message, result);
        }
        
        if (message is Message<LoginRequest> loginRequest)
        {
            Console.WriteLine(loginRequest.Body.IdentityType + "; " + loginRequest.Body.IdentityToken);
            var user = await db.Users.FirstOrDefaultAsync(u => u.Token == loginRequest.Body.IdentityToken);
            Console.WriteLine(user.Profile.Id);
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
                        ErrorCode = 471 //contentupdatestep.doeshandle says it needs a 471 to update
                    };
                }
                Console.WriteLine("LOGIN -> CLIENT | Type = {0}", result.GetTypeName());

                ReplyTo(message, result);
            }
            else
            {
                SessionTokenResponse response = new("sessionToken" + loginRequest.Body.IdentityToken,
                    "accountId", ["User"], "http://192.168.1.9:5091/content", "test1",
                    CurrentContentEtag, "0", new Dictionary<string, string>());
                Result<SessionTokenResponse> result = new(response);
                result.Error = new ErrorDescription()
                {
                    ErrorCode = 490 // authentication failed, therefore you are Unauthorized
                };
                Console.WriteLine("LOGIN -> CLIENT | ERROR! Type = {0}", result.GetTypeName());

                ReplyTo(message, result);
            }
        }
    }

    protected override void OnClose(CloseEventArgs e)
    {
        Console.WriteLine($"LOGIN | Closed connection: {e.Reason}");
    }
}
