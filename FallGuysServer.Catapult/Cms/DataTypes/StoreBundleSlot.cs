using FG.Common.CMS;
using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.Catapult.Cms.DataTypes;

[CMSGroup("store_bundle_slots")]
public class StoreBundleSlot : CMSDataGroup
{
    [CMSField("bundle")]
    public FullStoreBundle Bundle { get; private set; }
    
    [CMSField("bundle_group_id")] 
    public string BundleGroupId { get; private set; }
    
    [CMSField("weight")] 
    public int Weight { get; private set; }
    
    [CMSField("priority")] 
    public int Priority { get; private set; }
    
    [CMSField("refresh_cycle_length_seconds")]
    public int RefreshCycleLengthSeconds { get; private set; }
    
    [CMSField("targets")]
    public Target[] Targets { get; private set; }
}
