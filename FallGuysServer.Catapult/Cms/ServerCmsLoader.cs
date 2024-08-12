using System.Reflection;
using FG.Common.CMS;
using Mediatonic.Tools.ParsingUtils;
using MiniJSON;
using UnityEngine;

namespace FallGuysServer.Catapult.Cms;

public static class ServerCmsLoader
{
    private static readonly Mediatonic.Tools.ParsingUtils.ILogger s_logger = new ServerParsingUtilsLogger();
    private static readonly IAsserts s_assert = new ServerParsingUtilsAssert();

    //slightly based off cmsloader class
    public static async Task<FallGuysCMSData> Load(Uri uri)
    {
        string fileContent = await (await Program.Client.GetAsync(uri)).Content.ReadAsStringAsync();
        Dictionary<string, object> jsonData = Json.Deserialize(fileContent) as Dictionary<string, object> ?? throw new Exception("Failed to read JSON!!");
        return new FallGuysCMSData(jsonData, s_logger, s_assert, () => s_logger.Warning("Logger paused?"));
    }
}
