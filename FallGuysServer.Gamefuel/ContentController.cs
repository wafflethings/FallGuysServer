using Microsoft.AspNetCore.Mvc;

namespace FallGuysServer.Gamefuel;

[ApiController]
[Route("/")]
public class ContentController : Controller
{
    private static readonly string s_contentPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "content.json");
    private static readonly string s_content = System.IO.File.ReadAllText(s_contentPath);
    
    [HttpGet("content")]
    public async Task<ContentResult> GetContent()
    {
        return new ContentResult
        {
            Content = s_content,
            ContentType = "application/json"
        };
    }
}
