using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogShelter.Mcp.Tools;

[McpServerToolType]
public static class StatsTools
{
    [McpServerTool(Name = "shelter_stats"), Description(
        "Get shelter statistics: total dogs, how many are available vs adopted, the longest resident " +
        "(the dog waiting the longest for a home) and a per-breed breakdown. " +
        "Use this for overview questions like 'how is the shelter doing?' or to find the dog that needs a home most urgently.")]
    public static async Task<string> ShelterStats()
    {
        try
        {
            var response = await ShelterApi.Client.GetAsync("/stats");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            return ShelterApi.ApiDownError;
        }
    }
}
