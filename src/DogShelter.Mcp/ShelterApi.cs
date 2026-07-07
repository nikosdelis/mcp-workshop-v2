namespace DogShelter.Mcp;

// The MCP server is a thin wrapper: every tool calls the existing REST API over HTTP.
// We never reimplement shelter logic here.
public static class ShelterApi
{
    public static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("http://localhost:5199"),
        Timeout = TimeSpan.FromSeconds(5)
    };

    // Structured errors the LLM can recover from: what went wrong + which tool fixes it.
    public static string Error(string code, string message, string hint) =>
        $$"""{"error":"{{code}}","message":"{{message}}","hint":"{{hint}}"}""";

    public const string ApiDownError = "Error: the shelter REST API is not reachable at http://localhost:5199. " +
        "Start it with 'dotnet run --project src/DogShelter.AppHost' and try again.";
}
