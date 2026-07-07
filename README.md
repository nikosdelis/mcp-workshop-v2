# M2 · `first-tool` — Wrap one real endpoint

The `ping` tool proved the plumbing. Now the MCP server does something useful:
**`list_dogs`** wraps `GET /dogs` of the running REST API.

Key idea: the MCP server is a **thin wrapper**. It calls the existing API over HTTP — it does not reimplement anything. Your REST API stays the single source of truth.

## What's new

- `ShelterApi.cs` — one shared `HttpClient` pointed at `http://localhost:5199`
- `Tools/DogTools.cs` — the `list_dogs` tool: builds a query string, calls `GET /dogs`, returns the JSON as-is

## Anatomy of a good tool

```csharp
[McpServerTool(Name = "list_dogs"), Description(
    "List the dogs currently in the Tierheim Wuffhausen shelter. "
    + "Use this to browse adoptable dogs, to match a dog to an adopter's wishes "
    + "(size, traits like 'good-with-kids' or 'apartment-ok'), or to look up a dog's id by name. ...")]
```

Three things to notice — this is 80% of MCP craft:

1. **The description says *when* and *why*, not just *what*.** The LLM chooses tools by reading this text. "Gets dogs" would work; "use this to match a dog to an adopter's wishes" works *better*.
2. **Every parameter has its own `[Description]`** including valid values (`'Small', 'Medium' or 'Large'`). That's what stops the model from guessing `size="tiny"`.
3. **Return raw JSON.** The model reads JSON fluently; don't prettify.

## Run it

1. Start the shelter system: `dotnet run --project src/DogShelter.AppHost` (API must be up — the MCP server calls it live)
2. In VS Code: restart the `dog-shelter` MCP server (*MCP: List Servers* → *Restart*) so it picks up the new tool
3. Copilot Chat, **Agent mode**. Try:
   - **`Which small dogs that are good with kids are in the shelter?`**
   - **`Is there a calm dog that would be OK in an apartment?`**

## Expected result

Copilot calls `list_dogs` (you'll see the tool invocation in chat — expand it to show arguments like `{"size": "Small", "trait": "good-with-kids"}`), then answers in prose: *"Frieda, a 7-year-old Dackel…"*.

The frontend (<http://localhost:5200>) and Swagger still work unchanged — same API, two consumers.

## Troubleshooting

- **Tool answers "the shelter REST API is not reachable"** → start the AppHost/API first. This error text is *for the LLM too* — it will tell you exactly this in chat.
- **Copilot doesn't call the tool, answers from the code instead** → be explicit once: *"Use the dog shelter tools to check the live data."* After one success it keeps using them.
- **`list_dogs` missing in the 🔧 tool list** → the MCP server wasn't restarted after checkout/build. Restart it; watch the *Output → MCP: dog-shelter* panel.
- **Old tool list cached** → toggle the server off/on in the tools picker, or reload the VS Code window.

## Next milestone

```bash
git checkout full-tools
```
