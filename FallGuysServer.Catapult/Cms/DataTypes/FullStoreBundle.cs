using Catapult.Modules.Store.Protocol.Commands.Purchase;
using FG.Common.CMS;
using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.Catapult.Cms.DataTypes;

[CMSGroup("store_bundles")]
public class FullStoreBundle : CMSDataGroup
{
    [CMSField("category")] 
    public string Category { get; private set; }
    
    [CMSField("has_stock")] 
    public bool HasStock { get; private set; }
    
    [CMSField("stock")] 
    public int Stock { get; private set; }
    
    [CMSField("purchase_options")]
    public PurchaseOption[] PurchaseOptions { get; private set; }
    
    //these are from the base type, i tried to inherit but doesnt work
    [CMSField("display_name"), CMSReference]
    public LocalisedString DisplayName { get; private set; }

    [CMSField("rarity"), CMSReference]
    public CMSRaritySchema ItemRarity { get; private set; }
    
    [CMSField("reward")]
    public CMSStoreBundlesSchema.StoreBundleReward Reward { get; private set; }
    
    public class PurchaseOption : CMSDataCollection
    {
        [CMSField("payment_type")] 
        public string PaymentType { get; private set; }
        
        [CMSField("payment_items"), CMSDefault(null)]
        public PaymentItem[] PaymentItems { get; private set; }
        
        [CMSField("purchase_quantity")] 
        public int PurchaseQuantity { get; private set; }
        
        [CMSField("iap"), CMSDefault(null)]
        public string Iap { get; private set; }
    }

    public class PaymentItem : CMSDataCollection
    {
        [CMSField("type")]
        public string Type { get; private set; }
        
        [CMSField("item_id")] 
        public string ItemId { get; private set; }
        
        [CMSField("quantity")] 
        public int Quantity { get; private set; }
    }
}
