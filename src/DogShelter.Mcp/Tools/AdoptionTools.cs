using System.ComponentModel;
using System.Net;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace DogShelter.Mcp.Tools;

[McpServerToolType]
public static class AdoptionTools
{
    [McpServerTool(Name = "adopt_dog"), Description(
        "Adopt a dog from the shelter for a named adopter. This is a real state change: the dog is " +
        "marked as adopted and leaves the available list. Only call it when the user has clearly " +
        "chosen a dog and wants to adopt. Returns the adoption record on success.")]
    public static async Task<string> AdoptDog(
        [Description("The numeric id of the dog to adopt. Get ids from list_dogs.")] int dogId,
        [Description("Full name of the person or family adopting, e.g. 'Familie Schneider'.")] string adopterName)
    {
        try
        {
            var response = await ShelterApi.Client.PostAsJsonAsync("/adoptions", new { dogId, adopterName });
            if (response.StatusCode == HttpStatusCode.NotFound)
                return ShelterApi.Error("dog_not_found",
                    $"No dog with id {dogId} exists in the shelter.",
                    "Call list_dogs to see all dogs and their valid ids.");
            if (response.StatusCode == HttpStatusCode.Conflict)
                return ShelterApi.Error("already_adopted",
                    $"The dog with id {dogId} has already been adopted.",
                    "Call list_dogs with status 'Available' to find dogs that can still be adopted.");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            return ShelterApi.ApiDownError;
        }
    }
}
