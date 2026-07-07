using System.ComponentModel;
using System.Net;
using System.Net.Http.Json;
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
            if (response.StatusCode == HttpStatusCode.BadRequest)
                return ShelterApi.Error("invalid_filter",
                    "One of the filter values is invalid.",
                    "Valid status: Available, Adopted. Valid size: Small, Medium, Large. Retry with corrected values or without filters.");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            return ShelterApi.ApiDownError;
        }
    }

    [McpServerTool(Name = "get_dog"), Description(
        "Get the full profile of one dog by its numeric id: breed, age, size, traits, description, " +
        "adoption status and intake date. Use this when the user asks about a specific dog, " +
        "or to double-check a dog is still available before adopting it.")]
    public static async Task<string> GetDog(
        [Description("The numeric id of the dog, e.g. 3. Get ids from list_dogs.")] int id)
    {
        try
        {
            var response = await ShelterApi.Client.GetAsync($"/dogs/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return ShelterApi.Error("dog_not_found",
                    $"No dog with id {id} exists in the shelter.",
                    "Call list_dogs to see all dogs and their valid ids.");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            return ShelterApi.ApiDownError;
        }
    }

    [McpServerTool(Name = "add_dog"), Description(
        "Register a new dog that just arrived at the shelter. Use this when the user reports a new " +
        "arrival or asks to add a dog. Returns the created dog including its newly assigned id.")]
    public static async Task<string> AddDog(
        [Description("The dog's name, e.g. 'Bello'.")] string name,
        [Description("The breed, e.g. 'Dackel' or 'Mischling' for mixed breed.")] string breed,
        [Description("Age in full years. Use 0 for puppies under one year.")] int ageYears,
        [Description("One of: 'Small', 'Medium', 'Large'.")] string size,
        [Description("Traits describing the dog, e.g. ['good-with-kids','calm','apartment-ok','needs-yard','energetic'].")] string[] traits,
        [Description("A short friendly description of the dog's personality.")] string description)
    {
        try
        {
            var response = await ShelterApi.Client.PostAsJsonAsync("/dogs",
                new { name, breed, ageYears, size, traits, description });
            if (response.StatusCode == HttpStatusCode.BadRequest)
                return ShelterApi.Error("invalid_dog",
                    "The dog data was rejected by the API.",
                    "Check that size is exactly 'Small', 'Medium' or 'Large' and ageYears is a non-negative number, then retry.");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            return ShelterApi.ApiDownError;
        }
    }
}
