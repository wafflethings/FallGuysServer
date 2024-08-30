using Mediatonic.Tools.ParsingUtils;
using SRF;

namespace FallGuysServer.ServerCms;

public static class ServerCmsLoader
{
    private static readonly ILogger s_logger = new ServerParsingUtilsLogger();
    private static readonly IAsserts s_assert = new ServerParsingUtilsAssert();
    
    public static async Task<FullCmsData> Load(Uri uri)
    {
        string fileContent = await (await new HttpClient().GetAsync(uri)).Content.ReadAsStringAsync();
        Dictionary<string, object> jsonData = Json.Deserialize(fileContent) as Dictionary<string, object> ?? throw new Exception("Failed to read JSON!!");
        return new FullCmsData(jsonData, s_logger, s_assert, () => s_logger.Warning("Logger paused?"));
    }
}
