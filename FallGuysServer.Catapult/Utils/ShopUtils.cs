using Catapult.Modules.Store.Protocol.Commands.Purchase;
using Catapult.Modules.Store.Protocol.Dtos;
using FallGuysServer.Catapult.Cms;
using FallGuysServer.Catapult.Cms.DataTypes;
using FG.Common.CMS;

namespace FallGuysServer.Catapult.Utils;

public static class ShopUtils
{
    public static StoreSectionDto BuildShopResponse(StoreSection section, FullStoreBundle[] bundles, DateTime? availableTo)
    {
        List<StoreBundleDto> bundleDtos = new();

        foreach (FullStoreBundle bundle in bundles)
        {
            bundleDtos.Add(new StoreBundleDto(bundle.Id, bundle.GetPaymentOptions(), bundle.GetReward(), bundle.Category, bundle.Stock, availableTo));
        }

        return new StoreSectionDto(section.Id, section.Name, section.Priority, bundleDtos);
    }

    private static StoreBundleRewardDto GetReward(this FullStoreBundle bundle)
    {
        List<StoreBundleItemDto> items = new();
        foreach (CMSStoreBundlesSchema.StoreBundleRewardItem reward in bundle.Reward.Items)
        {
            items.Add(reward.GetBundleItem());
        }
        return new StoreBundleRewardDto(items);
    }

    private static StoreBundleItemDto GetBundleItem(this CMSStoreBundlesSchema.StoreBundleRewardItem reward) => new StoreBundleItemDto(reward.Type.GetContentType(), reward.ItemId, reward.Quantity);

    private static string GetContentType(this RewardItem.RewardItemGroup rewardItemGroup) => rewardItemGroup switch
    { 
        RewardItem.RewardItemGroup.cosmetics_emotes => "cosmetics_emotes",
        RewardItem.RewardItemGroup.cosmetics_nameplates => "cosmetics_nameplates",
        RewardItem.RewardItemGroup.cosmetics_nicknames => "cosmetics_nicknames",
        RewardItem.RewardItemGroup.cosmetics_punchlines => "cosmetics_punchlines",
        RewardItem.RewardItemGroup.costumes_colour_schemes => "cosmetics_colour_schemes",
        RewardItem.RewardItemGroup.costumes_faceplates => "cosmetics_faceplates",
        RewardItem.RewardItemGroup.costumes_lower => "cosmetics_lower",
        RewardItem.RewardItemGroup.costumes_patterns => "cosmetics_patterns",
        RewardItem.RewardItemGroup.costumes_upper => "cosmetics_upper",
        RewardItem.RewardItemGroup.currencies => "currencies",
        RewardItem.RewardItemGroup.rewards => "rewards",
    };

    private static List<PaymentDto> GetPaymentOptions(this FullStoreBundle bundle)
    {
        List<PaymentDto> result = new();
        foreach (FullStoreBundle.PurchaseOption option in bundle.PurchaseOptions)
        {
            result.Add(option.GetPaymentOption());
        }
        return result;
    }
    
    private static PaymentDto GetPaymentOption(this FullStoreBundle.PurchaseOption option) => option.PaymentType switch
    {
        "inventory_items" => new ItemPaymentDto(option.PaymentItems.Select(item => new ItemPaymentLineDto(item.Type, item.ItemId, item.Quantity)).ToList()),
        "iap" => new IapPaymentDto(option.Iap),
        _ => throw new Exception($"PaymentType {option.PaymentType} does not exist or is not implemented!")
    };
}
