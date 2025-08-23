using Catapult.Modules.Items.Protocol.Dtos;
using Catapult.Modules.Store.Protocol.Commands.Purchase;
using Catapult.Modules.Store.Protocol.Commands.Retrieve;
using Catapult.Modules.Store.Protocol.Dtos;
using Catapult.Protocol;
using Catapult.Services.Gateway.Protocol.Client;
using FallGuys.Gateway.Protocol.Client.Matchmaking;
using FallGuys.Player.Protocol.Client.Achievements;
using FallGuys.Player.Protocol.Client.Challenges;
using FallGuys.Player.Protocol.Client.Cosmetics;
using FallGuys.Player.Protocol.Client.PlayerLevel;
using FallGuys.Player.Protocol.Client.Profile;
using FallGuys.Player.Protocol.Client.Rewards;
using FallGuys.Player.Protocol.Client.Seasons;
using FallGuys.Player.Protocol.Client.ShowSelector;
using FallGuys.Player.Protocol.Client.Wallet;
using FallGuysServer.Catapult.Utils;
using FallGuysServer.ServerCms;
using FG.Common.CMS;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using WebSocketSharp;

namespace FallGuysServer.Catapult.Gateway;

public class GatewayServerBehaviour : BaseServerBehaviour
{
    private static FullCmsData s_cms = ServerCmsLoader.Load(new Uri("https://cloudseeker.xyz/userstore/s5c_843728.json")).Result ?? throw new Exception("CMS load failed!");
    
    private DateTime _lastKeepAlive = DateTime.UtcNow;
    private string _accountId; // acc id for this websocket instance
    private User localUser;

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
    
    protected override void OnOpen()
    {
        Console.WriteLine("Opened connection.");
        Task.Run(DisconnectOnKeepAliveLost);
    }

    private async Task DisconnectOnKeepAliveLost()
    {
        TimeSpan interval = TimeSpan.FromMinutes(1); //Catapult.Services.NetworkConfig keepalive interval is 45s - bigger is probably a good idea so its not an instant dc at 45.1s
        
        while (true)
        {
            await Task.Delay(interval);
            if (DateTime.UtcNow - _lastKeepAlive > interval)
            {
                Context.WebSocket.Close();
            }
        }
    }

    protected async override void OnMessage(MessageEventArgs e)
    {
        using AccountDatabase db = new();
        Message message = e.RawData.Deserialize();
        Console.WriteLine($"CLIENT -> GATEWAY | Type = {message.GetTypeName()}");

        //Console.WriteLine(JsonConvert.SerializeObject(message));
        
        if (message is KeepAliveMessage)
        {
            _lastKeepAlive = DateTime.UtcNow;
            return;
        }
        
        if (message is Message<AuthenticationRequest> authRequest)
        {
            User? user = await db.Users.FirstOrDefaultAsync(u => u.Token == authRequest.Body.Token);
            Console.WriteLine(authRequest.Body.Token);
            if (user != null)
            {
                Console.WriteLine(user.Profile.Id);
                localUser = user;
                AuthenticationResponse response = new(localUser.Profile.Id);
                ReplyTo(message, new Result<AuthenticationResponse>(response));
                return;
            }
            else
            {
                return;
            }
        }

        if (message is Message<CheckSteamDlcAndRefundCommand> checkSteam)
        {
            return;
        }
        
        // Matchmaking
        if (message is Message<JoinMatchmakingCommand> joinMatchmaking)
        {
            MatchFoundResponse response = new("192.168.1.9", new(), "192.168.1.9", "15099", "entryToken|" + _accountId);
            SendMessage(new Message<MatchFoundResponse>(response));
            return;
        }

        if (message is Message<CancelMatchmakingCommand> cancelMatchmaking)
        {
            MatchmakingCancelled response = new();
            SendMessage(new Message<MatchmakingCancelled>(response));
            return;
        }

        // GameServices
        if (message is Message<PurchaseBundleCommand> purchaseBundleCommand)
        {
            ItemPaymentOption payment = (purchaseBundleCommand.Body.Payment as ItemPaymentOption) ?? throw new NotImplementedException("Only itempaymentoptions can be purchased!");

            CMSStoreBundlesSchema bundle = s_cms.StoreBundles[payment.StoreBundleId];
            List<ItemAddedDto> items = new();
            List<RewardItem> rewardItems = new();
            foreach (CMSStoreBundlesSchema.StoreBundleRewardItem item in bundle.Reward.Items)
            {
                Reward reward = s_cms.Rewards[item.ItemId];
                foreach (RewardItem rewardItem in reward.Contents.Items)
                {
                    rewardItems.Add(rewardItem);
                    ItemChangedDto itemChangedDto = new ItemChangedDto(s_cms.GetItem(rewardItem.GroupIdString, rewardItem.ItemId), rewardItem.Quantity, rewardItem.Quantity, rewardItem.Quantity);
                    items.Add(new ItemAddedDto(rewardItem.ItemId, rewardItem.GroupIdString, [itemChangedDto])); //todo Should be qtyAfterChange
                }
            }

            List<ItemPaymentLineDto> lines = new();
            foreach (ItemPaymentLine line in payment.Lines)
            { 
                string[] splitLine = line.ItemId.Split('.'); // e.g. currencies.crowns
                string type = splitLine[0]; // e.g. currencies
                string id = splitLine[1]; // e.g. crowns
                lines.Add(new ItemPaymentLineDto(type, id, line.Quantity));
            }
            ItemPaymentDto paymentDto = new(lines);

            List<StoreBundleItemDto> storeBundleItemDtos = new();
            foreach (RewardItem rewardItem in rewardItems)
            {
                storeBundleItemDtos.Add(new StoreBundleItemDto(rewardItem.GroupIdString, rewardItem.ItemId, rewardItem.Quantity));
            }
            CompletedPurchaseDto purchaseDto = new(items, [new StoreBundleDto(payment.StoreBundleId, [paymentDto], new StoreBundleRewardDto(storeBundleItemDtos), payment.StoreSectionId, 1, DateTime.MaxValue)]);
            ReplyTo(message, new Result<CompletedPurchaseDto>(purchaseDto));
            return;
        }
        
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
            ActiveShowsDto response = new([s_cms.Shows["main_show"].ToDto(), s_cms.Shows["amazon_prime_show"].ToDto()]);
            Console.WriteLine($"ActiveShows: {JsonConvert.SerializeObject(response.Shows)}");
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
            List<LowerCostumePieceDto> bottoms = s_cms.CustomiserCostumesBottom.Select(x => x.Value.ToDto().ToDto<LowerCostumePieceDto>()).ToList(); //List<LowerCostumePieceDto> bottoms = [s_cms.CustomiserCostumesBottom["bottom_none_01"].ToDto().ToDto<LowerCostumePieceDto>()]; 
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
            ReplyTo(message, new Result<CosmeticsCollectionDto>(response));
            return;
        }

        if (message is Message<GetChallengesQuery> getChallengesQuery)
        {
            ChallengesDto response = new([], DateTime.MaxValue);
            ReplyTo(message, new Result<ChallengesDto>(response));
            return;
        }

        if (message is Message<GetLoadoutQuery> getLoadoutQuery)
        {
            ReplyTo(message, new Result<LoadoutDto>(localUser.Loadout));
            return;
        }

        if (message is Message<GetPlayerLevelQuery> getPlayerLevelQuery)
        {
            PlayerLevelDto response = localUser.PrestigeCrowns;
            ReplyTo(message, new Result<PlayerLevelDto>(response));
            return;
        }

        if (message is Message<ConfigureLoadoutCommand> configureLoadoutCommand)
        {
            LoadoutDto response = localUser.Loadout;
            ReplyTo(message, new Result<LoadoutDto>(response));
            return;
        }

        if (message is Message<GetPlayerSeasonQuery> getPlayerSeasonQuery)
        {
            PlayerSeasonDto response = s_cms.Seasons["season_004"].ToDto();
            ReplyTo(message, new Result<PlayerSeasonDto>(response));
            return;
        }

        if (message is Message<GetProfileQuery> getProfileQuery)
        {
            ProfileDto response = localUser.Profile;
            ReplyTo(message, new Result<ProfileDto>(response));
            return;
        }

        if (message is Message<GetStoreQuery> getStoreQuery)
        {
            Console.WriteLine($"{s_cms} {s_cms?.StoreSections} {s_cms?.FullStoreBundles}");
            StoreSectionDto crowns = ShopUtils.BuildShopResponse(s_cms.StoreSections["featured_crowns"], [s_cms.FullStoreBundles["bottom_goose_01"], s_cms.FullStoreBundles["colour_generic_047"], s_cms.FullStoreBundles["nickname_generic_019"]], DateTime.MaxValue);
            StoreSectionDto regularCrowns = ShopUtils.BuildShopResponse(s_cms.StoreSections["regular_crowns"], [s_cms.FullStoreBundles["bottom_goose_01"], s_cms.FullStoreBundles["colour_generic_047"], s_cms.FullStoreBundles["nickname_generic_019"]], DateTime.MaxValue);
            StoreSectionDto regularKudos = ShopUtils.BuildShopResponse(s_cms.StoreSections["regular_kudos"], [s_cms.FullStoreBundles["bottom_bananawater_01"], s_cms.FullStoreBundles["top_bananawater_01"]], DateTime.MaxValue);
            StoreDto response = new([crowns, regularCrowns, regularKudos]);
            ReplyTo(message, new Result<StoreDto>(response));
            return;
        }

        if (message is Message<GetWalletQuery> getWalletQuery)
        {
            WalletDto response = localUser.Wallet;
            ReplyTo(message, new Result<WalletDto>(response));
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Gateway received unimplemented: | Type = {message.GetTypeName()} | Data = {JsonConvert.SerializeObject(message, Formatting.None)}");
        Console.ResetColor();
    }

    private async Task<User?> TokenToAccountId(string bodyToken)
    {
        //TODO this is only for the shit basic placeholder token
        using var db = new AccountDatabase();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Token == bodyToken);
        if (user != null)
        {
            Console.WriteLine(user.Profile.Id);
            return user;
        }
        else
        {
            return null;
        }
    }

    protected override void OnClose(CloseEventArgs e)
    {
        Console.WriteLine($"Closed connection: {e.Reason}");
    }
}
