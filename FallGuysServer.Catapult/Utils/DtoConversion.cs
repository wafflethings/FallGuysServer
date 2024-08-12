using Catapult.Modules.Items.Protocol.Dtos;
using FallGuys.Player.Protocol.Client.Cosmetics;
using FallGuys.Player.Protocol.Client.ShowSelector;
using FG.Common.CMS;
using FGClient.Customiser;

namespace FallGuysServer.Catapult.Utils;

public static class DtoConversion
{
    public static TOutput ToDto<TOutput>(this CMSItemDefinition inputItem) where TOutput : class, IOwnedCosmeticDto
    {
        // CustomisationManager.Get[X]WithId(string itemId) Crc32.Calc hashes an id - this id is passed in from Customiser[X]Section.GetItemDto which uses ItemDto.ContentId
        // for example 475227608 is the crc32 for NoneBottomOption - i logged both the id including group and the one not including it, and the one not including was the same.
        // therefore, contentId is the short id, so i can assume id is the long id.
        ItemDto item = new(inputItem.FullItemId, inputItem.Id, inputItem.GroupId, 1);
        Exception wrongType = new($"Incorrect output type for {inputItem.GetType()}.ToDto()");
        
        switch (inputItem)
        {
            case CustomiserColour:
                return new ColourSchemeDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case CustomiserCostumeBottom:
                return new LowerCostumePieceDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case CustomiserCostumeFull:
                return new MonolithicCostumeDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case CustomiserCostumeTop:
                return new UpperCostumePieceDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case CustomiserEmote:
                return new EmoteDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case CustomiserFaceplates:
                return new FaceplateDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case CustomiserPattern:
                return new PatternDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case CustomiserPunchlines:
                return new PunchlineDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            case Nameplate:
                return new NameplateDto(item, DateTime.MinValue, 0, false) as TOutput ?? throw wrongType; // i have ZERO FUCKING IDEA what trackedvalue does. its unused
            case Nickname:
                return new NicknameDto(item, DateTime.MinValue, false) as TOutput ?? throw wrongType;
            default:
                throw new Exception("Input type has no Dto conversion.");
        }
    }
    public static ShowDto ToDto(this Show show) => new(show.Id, show.OpensAt, show.ClosesAt, show.Id == "main_show", show.Size.MinPlayers, show.Size.MaxPlayers);
}
