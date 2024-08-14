using Catapult.Modules.Items.Protocol.Dtos;
using FG.Common.CMS;

namespace FallGuysServer.Catapult.Utils;

public static class ItemUtils
{
    public static ItemDto GetItem(this FallGuysCMSData cms, string groupId, string itemId) => groupId switch
    {
        "cosmetics_emotes" => cms.CustomiserEmotes[itemId].ToDto(),
        "cosmetics_nameplates" => cms.Nameplates[itemId].ToDto(),
        "cosmetics_nicknames" => cms.Nicknames[itemId].ToDto(),
        "cosmetics_plinths" => throw new Exception("Plinths are unimplemented 😔"), //cms.CustomiserPlinths[itemId].ToDto(),
        "cosmetics_punchlines" => cms.CustomiserPunchlines[itemId].ToDto(),
        "costumes_colour_schemes" => cms.CustomiserColours[itemId].ToDto(),
        "costumes_faceplates" => cms.CustomiserFaceplates[itemId].ToDto(),
        "costumes_lower" => cms.CustomiserCostumesBottom[itemId].ToDto(),
        "costumes_monolithic" => cms.CustomiserCostumesFull[itemId].ToDto(),
        "costumes_patterns" => cms.CustomiserPatterns[itemId].ToDto(),
        "costumes_upper" => cms.CustomiserCostumesTop[itemId].ToDto(),
        _ => throw new Exception("No group with this ID!")
    };
}
