using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogShelter.Mcp.Tools;

[McpServerToolType]
public static class PingTool
{
    [McpServerTool, Description("Health check for the dog shelter MCP server. Returns 'pong' if the server is alive.")]
    public static string Ping() => "pong 🐕 — Tierheim Wuffhausen MCP server is alive";
}
