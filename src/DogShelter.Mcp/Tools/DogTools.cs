using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogShelter.Mcp.Tools;

[McpServerToolType]
public static class DogTools
{
    [McpServerTool(Name = "list_dogs"), Description(
        "List the dogs currently in the Tierheim Wuffhausen shelter. " +
        "Use this to browse adoptable dogs, to match a dog to an adopter's wishes " +
        "(size, traits like 'good-with-kids' or 'apartment-ok'), or to look up a dog's id by name. " +
        "Returns a JSON array of dogs with id, name, breed, ageYears, size, traits, description and status.")]
    public static async Task<string> ListDogs(
        [Description("Filter by adoption status: 'Available' or 'Adopted'. Omit for all dogs.")] string? status = null,
        [Description("Filter by size: 'Small', 'Medium' or 'Large'. Omit for all sizes.")] string? size = null,
        [Description("Filter by a single trait, e.g. 'good-with-kids', 'calm', 'apartment-ok', 'needs-yard'. Omit for all traits.")] string? trait = null)
    {
        var query = new List<string>();
        if (status is not null) query.Add($"status={Uri.EscapeDataString(status)}");
        if (size is not null) query.Add($"size={Uri.EscapeDataString(size)}");
        if (trait is not null) query.Add($"trait={Uri.EscapeDataString(trait)}");
        var url = "/dogs" + (query.Count > 0 ? "?" + string.Join("&", query) : "");

        try
        {
            var response = await ShelterApi.Client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            return "Error: the shelter REST API is not reachable at http://localhost:5199. " +
                   "Start it with 'dotnet run --project src/DogShelter.AppHost' and try again.";
        }
    }
}
