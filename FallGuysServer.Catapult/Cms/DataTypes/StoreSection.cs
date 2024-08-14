using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.Catapult.Cms.DataTypes;

[CMSGroup("store_sections")]
public class StoreSection : CMSDataGroup
{
    [CMSField("name")]
    public string Name { get; private set; }
    
    [CMSField("priority")]
    public int Priority { get; private set; }
}
