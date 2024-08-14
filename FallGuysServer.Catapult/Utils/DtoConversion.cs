using Catapult.Modules.Items.Protocol.Dtos;
using Catapult.Modules.Store.Protocol.Dtos;
using FallGuys.Player.Protocol.Client.Cosmetics;
using FallGuys.Player.Protocol.Client.Rewards;
using FallGuys.Player.Protocol.Client.SeasonPasses;
using FallGuys.Player.Protocol.Client.Seasons;
using FallGuys.Player.Protocol.Client.ShowSelector;
using FallGuysServer.Catapult.Cms.DataTypes;
using FG.Common.CMS;
using FGClient;
using FGClient.Customiser;

namespace FallGuysServer.Catapult.Utils;

public static class DtoConversion
{
    // TODO: all dto converters should take the player

    // CustomisationManager.Get[X]WithId(string itemId) Crc32.Calc hashes an id - this id is passed in from Customiser[X]Section.GetItemDto which uses ItemDto.ContentId
    // for example 475227608 is the crc32 for NoneBottomOption - i logged both the id including group and the one not including it, and the one not including was the same.
    // therefore, contentId is the short id, so i can assume id is the long id.
    public static ItemDto ToDto(this CMSItemDefinition inputItem) => new(inputItem.FullItemId, inputItem.Id, inputItem.GroupId, 1);
    
    #warning This needs to be deleted - as it returns OWNED cosmetics, it should be fetched from the player's inventory.
    public static TOutput ToDto<TOutput>(this ItemDto item) where TOutput : class, IOwnedCosmeticDto
    {
        Exception wrongType = new();
        
        switch (item.ContentType)
        {
            case "costumes_colour_schemes":
                return new ColourSchemeDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case "costumes_lower":
                return new LowerCostumePieceDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case "costumes_monolithic":
                return new MonolithicCostumeDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case "costumes_upper":
                return new UpperCostumePieceDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case "cosmetics_emotes":
                return new EmoteDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case "costumes_faceplates":
                return new FaceplateDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case "costumes_patterns":
                return new PatternDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case "cosmetics_punchlines":
                return new PunchlineDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case "cosmetics_nameplates":
                return new NameplateDto(item, DateTime.MinValue, 0, false) as TOutput ?? throw wrongType; // i have ZERO FUCKING IDEA what trackedvalue does. its unused
            case "cosmetics_nicknames":
                return new NicknameDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            default:
                throw new Exception("Input type has no Dto conversion.");
        }
    }
    
    // if closesat is null (should be to forever) it will instead be set to minvalue, meaning its already closed. gets set to null (as the dto takes a nullable datetime) so it goes forever
    public static ShowDto ToDto(this Show show) => new(show.Id, show.OpensAt, show.ClosesAt == DateTime.MinValue ? null : show.ClosesAt, show.Id == "main_show", show.Size.MinPlayers, show.Size.MaxPlayers);

    public static PlayerSeasonDto ToDto(this Season season)
    {
        int index = 0;
        List<SeasonFameTierDto?> tiers = new();
        foreach (SeasonFameTier tier in season.FameTiers)
        {
            tiers.Add(tier.ToDto(index++, season));
        }
        return new PlayerSeasonDto(new SeasonHistoryDto(season.Id, 0, tiers, []), 0, []);
    }

    public static SeasonFameTierDto ToDto(this SeasonFameTier tier, int index, Season season) => new(index, tier.UnlocksAt, false, tier.Reward.Id, true, tier.Reward.ToDto(season));

    public static List<SeasonFameTierRewardDto> ToDto(this Reward reward, Season season) => [new(reward.Id, season.Id)];
}
