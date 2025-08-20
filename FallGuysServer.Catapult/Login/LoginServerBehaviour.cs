using Catapult.Protocol;
using Catapult.Protocol.Headers;
using Catapult.Protocol.Internal;
using Catapult.Services.Login.Protocol.Client.Requests;
using Catapult.Services.Login.Protocol.Client.Responses;
using FallGuys.Player.Protocol.Client.Cosmetics;
using FallGuys.Player.Protocol.Client.PlayerLevel;
using FallGuys.Player.Protocol.Client.Profile;
using FallGuys.Player.Protocol.Client.Wallet;
using FallGuysServer.Catapult;
using FallGuysServer.Catapult.Gateway;
using FallGuysServer.Catapult.Utils;
using FallGuysServer.ServerCms;
using Microsoft.EntityFrameworkCore;
using WebSocketSharp;

namespace FallGuysServer.Catapult.Login;

public class LoginServerBehaviour : BaseServerBehaviour
{
    public string CurrentContentEtag = "1234";
    private static FullCmsData s_cms = ServerCmsLoader.Load(new Uri("https://cloudseeker.xyz/userstore/s5c_843728.json")).Result ?? throw new Exception("CMS load failed!");
    protected override void OnOpen()
    {
        Console.WriteLine("LOGIN | Opened connection.");
    }
    
    private static LoadoutDto DevTestLoadout()
    {
        UpperCostumePieceDto upper = s_cms.CustomiserCostumesTop["top_s4_pop_royalty_01"].ToDto().ToDto<UpperCostumePieceDto>();
        LowerCostumePieceDto lower = s_cms.CustomiserCostumesBottom["bottom_s4_pop_royalty_01"].ToDto().ToDto<LowerCostumePieceDto>();
        FaceplateDto faceplate = s_cms.CustomiserFaceplates["face_generic_001"].ToDto().ToDto<FaceplateDto>();
        ColourSchemeDto colour = s_cms.CustomiserColours["colour_generic_005"].ToDto().ToDto<ColourSchemeDto>();
        PatternDto pattern = s_cms.CustomiserPatterns["pattern_generic_001"].ToDto().ToDto<PatternDto>();
        PunchlineDto punchline = s_cms.CustomiserPunchlines["celebration_generic_004"].ToDto().ToDto<PunchlineDto>();
        EmoteDto emote = s_cms.CustomiserEmotes["emote_generic_001"].ToDto().ToDto<EmoteDto>();
        Dictionary<int, EmoteDto> emotes = new() { { 0, emote }, { 1, emote }, { 2, emote }, { 3, emote } };
        NameplateDto nameplate = s_cms.Nameplates["nameplate_crownrank_010"].ToDto().ToDto<NameplateDto>();
        NicknameDto nickname = s_cms.Nicknames["nickname_generic_001"].ToDto().ToDto<NicknameDto>();
        return new LoadoutDto(upper, lower, faceplate, colour, pattern, punchline, null, emotes, nameplate, nickname, null);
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
                    ErrorCode = 490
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
                "FALL GUYS ADMIN"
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
            newAccount.Wallet = new WalletDto(1000, 0, 0, 2147483647, 2147483647);
            newAccount.PrestigeCrowns = new PlayerLevelDto(
                0, []
            );
            newAccount.Loadout = DevTestLoadout();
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
            var connection = db.Database.GetDbConnection();
            Console.WriteLine("DB Path: " + connection.DataSource);
            Console.WriteLine(loginRequest.Body.IdentityType + "; " + loginRequest.Body.IdentityToken);
            var user = await db.Users.FirstOrDefaultAsync(u => u.Token == loginRequest.Body.IdentityToken);
            //Console.WriteLine(user);
            //var user = "";
            if (user != null)
            {
                SessionTokenResponse response = new(loginRequest.Body.IdentityToken,
                    user.Profile.Id, ["User"], "https://cloudseeker.xyz/userstore/s5c_843728.json", "test3",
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
                SessionTokenResponse response = new("",
                    "accountId", ["User"], "https://cloudseeker.xyz/userstore/s5c_843728.json", "test3",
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
