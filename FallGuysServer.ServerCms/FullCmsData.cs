using FallGuysServer.ServerCms.DataTypes;
using FG.Common.CMS;
using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.ServerCms;

[FullCMSData]
public class FullCmsData : FallGuysCMSData
{
    //FallGuysCMSData is missing some fields from the cms needed for the server...
    public FullStoreBundleData FullStoreBundles; // base StoreBundle doesnt have everything, why mt
    public StoreBundleSlotData StoreBundleSlots;
    public StoreSectionData StoreSections;
    public PlayerNameDictionaryData PlayerNameDictionary;
    public TargetData Targets;
    
    public FullCmsData(Dictionary<string, object> jsonData, ILogger parsingLogger, IAsserts parsingAsserts, ParsingUtils.PauseApplicationDelegate pauseDelegate) : base(jsonData, parsingLogger, parsingAsserts, pauseDelegate)
    {

    }
}
