# M1 · `mcp-skeleton` — A minimal MCP server that says pong

The shelter system from M0 (API, frontend, AppHost) is untouched. New in this milestone: `src/DogShelter.Mcp`,
a stdio MCP server with exactly **one trivial tool** (`ping`), wired into VS Code via `.vscode/mcp.json`.

Goal: see the full plumbing work end-to-end *before* touching the real API.

## What's new

- `src/DogShelter.Mcp` — console app using the official C# SDK ([`ModelContextProtocol` 1.4.0](https://www.nuget.org/packages/ModelContextProtocol))
- `Tools/PingTool.cs` — one attribute-decorated tool
- `.vscode/mcp.json` — tells VS Code / Copilot how to start the server

Note: the MCP server is **not** part of the Aspire AppHost. It's a stdio process that *VS Code* starts on demand — a different lifecycle than your web apps.

## The three moving parts

```
Copilot (host+client) ──stdio/JSON-RPC──> DogShelter.Mcp (server)
```

1. **`Program.cs`** — `AddMcpServer().WithStdioServerTransport().WithToolsFromAssembly()`.
   ⚠️ Logs go to **stderr** — stdout belongs to the protocol. Writing `Console.WriteLine` anywhere kills the server silently. This is the #1 gotcha of the whole workshop.
2. **`PingTool.cs`** — `[McpServerToolType]` class + `[McpServerTool]` method. The `[Description]` is what the LLM reads to decide when to call it.
3. **`.vscode/mcp.json`** — the launch recipe (`dotnet run --project src/DogShelter.Mcp`).

## Run it

**In VS Code:** open `.vscode/mcp.json` → click **Start** above the `dog-shelter` server
(or `Ctrl/Cmd+Shift+P` → *MCP: List Servers* → `dog-shelter` → *Start*).
Then open Copilot Chat in **Agent mode**, check the tools icon 🔧 — `ping` should be listed.

Ask Copilot: **`Ping the dog shelter server`** → it calls the tool and reports *pong*.

**From a terminal** (what VS Code does under the hood):

```bash
cd src/DogShelter.Mcp
printf '%s\n' \
 '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"test","version":"1.0"}}}' \
 '{"jsonrpc":"2.0","method":"notifications/initialized"}' \
 '{"jsonrpc":"2.0","id":2,"method":"tools/list"}' | dotnet run
```

## Expected result

- `tools/list` response contains one tool: `ping`
- In Copilot Agent mode, "Ping the dog shelter server" returns *pong 🐕 — Tierheim Wuffhausen MCP server is alive*

## Troubleshooting

- **Server shows red/error in VS Code** → check *Output* panel → dropdown *MCP: dog-shelter*. Most common: build error (run `dotnet build` yourself to see it) or wrong path in `mcp.json`.
- **Tool not appearing in Copilot** → Agent mode required (not Ask mode). Click the 🔧 tools icon and verify `dog-shelter` is enabled. Restart the server after code changes — VS Code does not hot-reload MCP servers.
- **Server starts then immediately dies** → something wrote to stdout. Grep your code for `Console.WriteLine`.
- **First start is slow** → `dotnet run` compiles first. Subsequent starts are fast.

## Next milestone

```bash
git checkout first-tool
```
