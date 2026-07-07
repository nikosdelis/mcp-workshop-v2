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
}
