using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.Catapult.Cms.DataTypes;

[CMSGroup("targets")]
public class Target : CMSDataGroup
{
    public class TargetCondition : CMSDataCollection
    {
        [CMSField("type")]
        public string Type { get; private set; }
        
        [CMSField("data")]
        public ConditionData Data { get; private set; }
    }

    public class ConditionData : CMSDataCollection
    {
        [CMSField("operator"), CMSDefault(null)] 
        public string Operator { get; private set; }
        
        [CMSField("start"), CMSDefault(null)] 
        public DateTime? Start { get; private set; }
            
        [CMSField("end"), CMSDefault(null)] 
        public DateTime? End { get; private set; }
        
        [CMSField("platform"), CMSDefault(null)] 
        public string? Platform { get; private set; }
    }
    
    [CMSField("conditions")]
    public TargetCondition[] Conditions { get; private set; }
}
