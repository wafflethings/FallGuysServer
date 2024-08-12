using System.Diagnostics;
using Catapult.Modules.Items.Protocol.Dtos;
using Catapult.Modules.Store.Protocol.Commands.Retrieve;
using Catapult.Modules.Store.Protocol.Dtos;
using Catapult.Protocol;
using Catapult.Services.Gateway.Protocol.Client;
using FallGuys.Player.Protocol.Client.Achievements;
using FallGuys.Player.Protocol.Client.Challenges;
using FallGuys.Player.Protocol.Client.Cosmetics;
using FallGuys.Player.Protocol.Client.PlayerLevel;
using FallGuys.Player.Protocol.Client.Profile;
using FallGuys.Player.Protocol.Client.Rewards;
using FallGuys.Player.Protocol.Client.Seasons;
using FallGuys.Player.Protocol.Client.ShowSelector;
using FallGuys.Player.Protocol.Client.Wallet;
using FallGuysServer.Catapult.Cms;
using FallGuysServer.Catapult.Utils;
using FG.Common.CMS;
using Newtonsoft.Json;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace FallGuysServer.Catapult.Gateway;

public class GatewayServerBehaviour : BaseServerBehaviour
{
    private static FallGuysCMSData s_cms = ServerCmsLoader.Load(new Uri("http://localhost:5091/content")).Result;
    
    protected override void OnOpen()
    {
        Console.WriteLine("Opened connection.");
    }

    protected override void OnMessage(MessageEventArgs e)
    {
        Message message = e.RawData.Deserialize();
        Console.WriteLine($"CLIENT -> GATEWAY | Type = {message.GetTypeName()}");

        if (message is Message<AuthenticationRequest> authRequest)
        {
            AuthenticationResponse response = new("accountId");
            ReplyTo(message, new Result<AuthenticationResponse>(response));
            return;
        }

        // GameServices
        if (message is Message<ClaimRewardsCommand> claimRewardsCommand)
        {
            ClaimedRewardsDto response = new(null, null);
            ReplyTo(message, new Result<ClaimedRewardsDto>(response));
            return;
        }
        
        if (message is Message<GetAchievementsQuery> getAchievementsQuery)
        {
            AchievementsDto response = new([]);
            ReplyTo(message, new Result<AchievementsDto>(response));
            return;
        }

        if (message is Message<GetActiveShowsQuery> getActiveShowsQuery)
        {
            ActiveShowsDto response = new([s_cms.Shows["main_show"].ToDto()]);
            ReplyTo(message, new Result<ActiveShowsDto>(response));
            return;
        }
        
        if (message is Message<GetCompletedAchievementsQuery> getCompletedAchievementsQuery)
        {
            AchievementsDto response = new([]);
            ReplyTo(message, new Result<AchievementsDto>(response));
            return;
        }

        if (message is Message<GetCosmeticsCollectionQuery> getCosmeticsCollectionQuery)
        {
            CosmeticsCollectionDto response = new([], [], [], [], [], [], [], [], [], [], []);
            ReplyTo(message, new Result<CosmeticsCollectionDto>(response));
            return;
        }

        if (message is Message<GetChallengesQuery> getChallengesQuery)
        {
            ChallengesDto response = new([], DateTime.MaxValue);
            ReplyTo(message, new Result<ChallengesDto>(response));
        }

        if (message is Message<GetLoadoutQuery> getLoadoutQuery)
        {
            UpperCostumePieceDto upper = s_cms.CustomiserCostumesTop["top_s4_pop_royalty_01"].ToDto<UpperCostumePieceDto>();
            LowerCostumePieceDto lower = s_cms.CustomiserCostumesBottom["bottom_s4_pop_royalty_01"].ToDto<LowerCostumePieceDto>();
            FaceplateDto faceplate = s_cms.CustomiserFaceplates["face_generic_001"].ToDto<FaceplateDto>();
            ColourSchemeDto colour = s_cms.CustomiserColours["colour_generic_005"].ToDto<ColourSchemeDto>();
            PatternDto pattern = s_cms.CustomiserPatterns["pattern_generic_001"].ToDto<PatternDto>();
            PunchlineDto punchline = s_cms.CustomiserPunchlines["celebration_generic_004"].ToDto<PunchlineDto>();
            EmoteDto emote = s_cms.CustomiserEmotes["emote_generic_001"].ToDto<EmoteDto>();
            Dictionary<int, EmoteDto> emotes = new() { { 0, emote }, { 1, emote }, { 2, emote }, { 3, emote } };
            NameplateDto nameplate = s_cms.Nameplates["nameplate_crownrank_010"].ToDto<NameplateDto>();
            NicknameDto nickname = s_cms.Nicknames["nickname_generic_001"].ToDto<NicknameDto>();
            LoadoutDto response = new(upper, lower, faceplate, colour, pattern, punchline, null, emotes, nameplate, nickname, null);
            ReplyTo(message, new Result<LoadoutDto>(response));
            return;
        }

        if (message is Message<GetPlayerLevelQuery> getPlayerLevelQuery)
        {
            PlayerLevelDto response = new(0, []);
            ReplyTo(message, new Result<PlayerLevelDto>(response));
            return;
        }

        if (message is Message<GetPlayerSeasonQuery> getPlayerSeasonQuery)
        {
            PlayerSeasonDto response = new(null, 0, null);
            ReplyTo(message, new Result<PlayerSeasonDto>(response));
            return;
        }

        if (message is Message<GetProfileQuery> getProfileQuery)
        {
            ProfileDto response = new("accountId", "PlayerName", [],
                new PlayerNameDto(0, 0, 0, PlayerNameLanguage.En, "PName"), "PlayerName3");
            ReplyTo(message, new Result<ProfileDto>(response));
            return;
        }

        if (message is Message<GetStoreQuery> getStoreQuery)
        {
            StoreDto response = new([]);
            ReplyTo(message, new Result<StoreDto>(response));
            return;
        }

        if (message is Message<GetWalletQuery> getWalletQuery)
        {
            WalletDto response = new(int.MaxValue, int.MaxValue, int.MaxValue, int.MaxValue, int.MaxValue);
            ReplyTo(message, new Result<WalletDto>(response));
            return;
        }
        
        Trace.TraceWarning($"Gateway received unimplemented: | Type = {message.GetTypeName()} | Data = {JsonConvert.SerializeObject(message)}");
    }

    protected override void OnClose(CloseEventArgs e)
    {
        Console.WriteLine($"Closed connection: {e.Reason}");
    }
}
