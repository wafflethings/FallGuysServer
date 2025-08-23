using System.Data.Common;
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
    public List<string> cmsFirstWords =
    [
        "Rapid", "Big", "Small", "Fast", "Snappy", "Round", "Super", "Spicy", "Cold", "Freezing", "Happy", "Cheery",
        "Quiet", "Loud", "Crafty", "Clever", "Goofy", "Sweet", "Friendly", "Tiny", "Great", "Scary", "Angry", "Strong",
        "Shiny", "Hyper", "Googly", "Bitter", "Special", "Stumbly", "Mad", "Keen", "Scared", "Chic", "Weird", "Bouncy",
        "Superb", "Swift", "Chilly", "Toothy", "Dizzy", "Spiky", "Posh", "Firey", "Smooth", "Brave", "Smashing",
        "Smart", "Grey", "Orange", "Bumbly", "Rolly", "Powerful", "Janky", "Prized", "Prickly", "Tumbly", "Nippy",
        "Quick", "Nerdy", "Dreamy", "Bright", "Chrome", "Mighty", "Sneaky", "Always", "Electric", "Chaotic", "Clumsy",
        "Cool", "Famous", "Infamous", "Clever", "Amazing", "Graceful", "Awesome", "Joyful", "Sparkly", "Bonkers", "Rad",
        "Silly", "Sleepy", "Fabulous", "Lucky", "Unbeaten", "Popular", "Magic", "Perfect", "Groovy", "Fun", "Funky",
        "Dramatic", "Glorious", "Nifty", "Best", "Upbeat", "Sunny", "Jolly", "Bubbly", "Chilled", "Playful", "Merry",
        "Talented", "Gifted", "Jumpy", "Shady", "Vivid", "Bold", "Wacky", "Tricky", "Wobbly", "Rocky", "Wonky",
        "Steady", "Unsteady", "Balanced", "Giddy", "Colossal", "Klutzy", "Majestic", "Zany", "Nimble", "Epic", "Wise",
        "Chatty", "Feisty", "Secret", "Mega", "Tough", "Lone", "Rare", "Valiant", "Noble", "Gutsy", "Royal", "Hasty",
        "Hazy", "Unlucky", "Chill", "Real", "Mystic", "Wild", "Classic", "Stout", "Heroic", "Marvelous", "Infallible",
        "First", "Second", "Third", "Last", "Slimy", "Fancy", "Cloudy", "Jittery", "Fluffy", "Crazy", "Gentle",
        "Cuddly", "Slick", "Cheeky"
    ];

    public List<string> cmsSecondWords =
    [
        "Yellow", "Singing", "Blue", "Green", "Lilac", "Pink", "Dark", "Light", "Evil", "Good", "Golden", "Silver",
        "Little", "Bitter", "Googly", "Flying", "Cyan", "Stumbling", "Hopping", "Honking", "Charging", "Green",
        "Bumbling", "Scarlet", "Raring", "Fall", "Fleeing", "Crying", "Diving", "Bronze", "Zooming", "Toppling", "Boss",
        "Mini", "Beaming", "Fizzing", "Popping", "Major", "Laughing", "Yeeted", "Dazzling", "Falling", "Fallen",
        "Secret", "Master", "Daring", "Giggling", "Chasing", "Stomping", "Stamping", "Sliding", "Rolling", "Tumbling",
        "Dreaming", "Sneaking", "Sparkling", "Sleeping", "Bubbling", "Chilling", "Dodging", "Rocking", "Smiling",
        "Adoring", "Snoring", "Streaming", "Swimming", "Winning", "Scheming", "Vibrant", "Jumping", "Leaping",
        "Skipping", "Bouncing", "Thinking", "Puzzling", "Relaxing", "Frantic", "Gleaming", "Teal", "Ruby", "Diamond",
        "Crystal", "Jeweled", "Confused", "Sledding", "Running", "Sprinting", "Gaming", "Playing", "Tiptoeing",
        "Travelling", "Talking", "Dancing", "Glowing", "Red", "Snoozy", "Chuffed"
    ];

    public List<string> cmsThirdWords =
    [
        "Dog", "Cat", "Cheetah", "Master", "Bear", "Puppy", "Bike", "Guy", "Gal", "Hill", "Tree", "Flower", "Snowflake",
        "Runner", "Racer", "Hugger", "Climber", "Toon", "Coffee", "Tea", "Orange", "Tiger", "Lion", "Baller", "Zebra",
        "Pigeon", "Pirate", "Dino", "Crown", "Champ", "Giggler", "Joker", "Hotdog", "Burger", "Fries", "Fish", "Shark",
        "Sheep", "Ghost", "Ninja", "IceCream", "Feast", "Sponge", "Skelly", "Samurai", "Monster", "Athlete", "King",
        "Queen", "Prince", "Villain", "Grabber", "Hero", "Snake", "Winner", "Bean", "Diver", "Jumper", "Moon", "Sun",
        "Star", "Celeb", "Flyer", "Wolf", "Gamer", "Goof", "Cheese", "Knight", "Kitten", "Biscuit", "Cookie", "Lemon",
        "Apple", "Grape", "Melon", "Hammer", "Yeetus", "Owl", "Duck", "Dove", "Mouse", "Spinner", "Hammer", "Royalty",
        "Tail", "Blob", "Chaser", "Boss", "Bonkus", "Oliver", "Skills", "Dragon", "Witch", "Wizard", "Viking", "Horse",
        "Charger", "Yeti", "Penguin", "Elf", "Orange", "Meme", "Planet", "Moon", "Roller", "Sweeper", "Treasure",
        "Tomato", "Boxer", "Robot", "Android", "Dash", "Champion", "Zoomer", "Victor", "Ogre", "Princess", "Dream",
        "Bolt", "Cyborg", "Fizz", "Sparrow", "Jelly", "Grizzly", "Eagle", "Night", "Day", "Morning", "Comet", "Yeeter",
        "Dancer", "Sidekick", "Diver", "Cactus", "Lionheart", "Butler", "Baron", "Bunny", "Panther", "Muffin", "Senior",
        "Junior", "Cookie", "Pudding", "Hippo", "Koala", "Frog", "Peanut", "Duke", "Griffin", "Unicorn", "Dude",
        "Artist", "Charmer", "Wallflower", "Clown", "Punk", "Acrobat", "Rookie", "VIP", "Rebel", "Chum", "Friend",
        "MVP", "Student", "Mermaid", "Streamer", "Creature", "Animal", "Butterfly", "Bird", "Virtuoso", "Superhero",
        "Challenger", "Surfer", "Lad", "Lass", "Vampire", "Werewolf", "Spirit", "Buddy", "Bestie", "Sloth", "Hare",
        "Turtle", "Disco", "Champ", "Domino", "Autumn", "Spring", "Summer", "Winter", "Goliath", "Bolt", "Hamster",
        "Raptor", "Dandy", "Goose", "Gubbins"
    ];
    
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
    
    private static LoadoutDto DefaultLoadout()
    {
        UpperCostumePieceDto upper = s_cms.CustomiserCostumesTop["top_none_01"].ToDto().ToDto<UpperCostumePieceDto>();
        LowerCostumePieceDto lower = s_cms.CustomiserCostumesBottom["bottom_none_01"].ToDto().ToDto<LowerCostumePieceDto>();
        FaceplateDto faceplate = s_cms.CustomiserFaceplates["face_generic_001"].ToDto().ToDto<FaceplateDto>();
        ColourSchemeDto colour = s_cms.CustomiserColours["colour_generic_005"].ToDto().ToDto<ColourSchemeDto>();
        PatternDto pattern = s_cms.CustomiserPatterns["pattern_generic_023"].ToDto().ToDto<PatternDto>();
        PunchlineDto punchline = s_cms.CustomiserPunchlines["celebration_generic_001"].ToDto().ToDto<PunchlineDto>();
        EmoteDto emote = s_cms.CustomiserEmotes["emote_generic_001"].ToDto().ToDto<EmoteDto>();
        Dictionary<int, EmoteDto> emotes = new() { { 0, emote }, { 1, emote }, { 2, emote }, { 3, emote } };
        NameplateDto nameplate = s_cms.Nameplates["nameplate_generic_003"].ToDto().ToDto<NameplateDto>();
        NicknameDto nickname = s_cms.Nicknames["nickname_generic_001"].ToDto().ToDto<NicknameDto>();
        return new LoadoutDto(upper, lower, faceplate, colour, pattern, punchline, null, emotes, nameplate, nickname, null);
    }

    private static CosmeticsCollectionDto DefaultCollection()
    {
        List<LowerCostumePieceDto> bottoms = s_cms.CustomiserCostumesBottom.Select(x => x.Value.ToDto().ToDto<LowerCostumePieceDto>()).ToList();
        List<UpperCostumePieceDto> tops = s_cms.CustomiserCostumesTop.Select(x => x.Value.ToDto().ToDto<UpperCostumePieceDto>()).ToList();
        List<FaceplateDto> faceplates = s_cms.CustomiserFaceplates.Select(x => x.Value.ToDto().ToDto<FaceplateDto>()).ToList();
        List<ColourSchemeDto> colours = s_cms.CustomiserColours.Select(x => x.Value.ToDto().ToDto<ColourSchemeDto>()).ToList();
        List<PatternDto> patterns = s_cms.CustomiserPatterns.Select(x => x.Value.ToDto().ToDto<PatternDto>()).ToList();
        List<EmoteDto> emotes = s_cms.CustomiserEmotes.Select(x => x.Value.ToDto().ToDto<EmoteDto>()).ToList();
        List<PunchlineDto> punchlines = s_cms.CustomiserPunchlines.Select(x => x.Value.ToDto().ToDto<PunchlineDto>()).ToList();
        List<MonolithicCostumeDto> monolithics = s_cms.CustomiserCostumesFull.Select(x => x.Value.ToDto().ToDto<MonolithicCostumeDto>()).ToList();
        List<NameplateDto> nameplates = s_cms.Nameplates.Select(x => x.Value.ToDto().ToDto<NameplateDto>()).ToList();
        List<NicknameDto> nicknames = s_cms.Nicknames.Select(x => x.Value.ToDto().ToDto<NicknameDto>()).ToList();
        CosmeticsCollectionDto response = new(bottoms, tops, faceplates, colours, patterns, emotes, punchlines, monolithics, nameplates, nicknames, []);
        return response;
    }

    protected async override void OnMessage(MessageEventArgs e)
    {
        using AccountDatabase db = new AccountDatabase();
        Message message = e.RawData.Deserialize();
        Console.WriteLine("CLIENT -> LOGIN | Type = {0}", message.GetTypeName());

        if (message is Message<LookupIdentityRequest> lookupRequest)
        {
            Console.WriteLine("LOGIN -> ACCOUNTS | Lookup request received!");
            User? user = await db.Users.FirstOrDefaultAsync(u => u.Token == lookupRequest.Body.IdentityToken);
            if (user != null)
            {
                LookupIdentityResponse response = new(user.Profile.Id);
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
            Random rng = new();
            User newAccount = new();
            string userId = Guid.NewGuid().ToString();
            int fwIndex = rng.Next(0, 189);
            int swIndex = rng.Next(0, 95);
            int twIndex = rng.Next(0, 197);
            PlayerNameDto internalName = new(
                fwIndex,
                swIndex,
                twIndex,
                PlayerNameLanguage.En,
                "FALL GUYS ADMIN"
            );

            Console.WriteLine("LOGIN -> ACCOUNTS | Lookup request received!");
            newAccount.KeycardId = rng.Next(0, 99999999);
            newAccount.Token = createAccountReq.Body.IdentityToken;
            newAccount.AccountType = createAccountReq.Body.IdentityType;
            newAccount.Profile = new ProfileDto(
                userId,
                s_cms.PlayerNameDictionary.Values.ElementAt(1).FirstWords[fwIndex] + " " + 
                s_cms.PlayerNameDictionary.Values.ElementAt(1).SecondWords[swIndex] + " " + 
                s_cms.PlayerNameDictionary.Values.ElementAt(1).ThirdWords[twIndex],
                ["User"],
                internalName,
                "Amazon Prime"
            );
            newAccount.Wallet = new WalletDto(1000, 0, 0, 2147483647, 2147483647);
            newAccount.PrestigeCrowns = new PlayerLevelDto(
                0, []
            );
            newAccount.Loadout = DefaultLoadout();
            newAccount.CosmeticsCollection = DefaultCollection();
            db.Users.Add(newAccount);
            await db.SaveChangesAsync();

            AccountResponse response = new(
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
            DbConnection connection = db.Database.GetDbConnection();
            Console.WriteLine("DB Path: " + connection.DataSource);
            Console.WriteLine(loginRequest.Body.IdentityType + "; " + loginRequest.Body.IdentityToken);
            User? user = await db.Users.FirstOrDefaultAsync(u => u.Token == loginRequest.Body.IdentityToken);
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
