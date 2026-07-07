# M3 · `full-tools` — Wrap everything, teach the LLM to recover

All 5 REST endpoints are now MCP tools. The new craft in this milestone: **structured errors the LLM can self-correct from**.

## What's new

| Tool | Wraps | File |
|------|-------|------|
| `list_dogs` | `GET /dogs` | `Tools/DogTools.cs` (from M2) |
| `get_dog` | `GET /dogs/{id}` | `Tools/DogTools.cs` |
| `add_dog` | `POST /dogs` | `Tools/DogTools.cs` |
| `adopt_dog` | `POST /adoptions` | `Tools/AdoptionTools.cs` |
| `shelter_stats` | `GET /stats` | `Tools/StatsTools.cs` |

## The error pattern

The REST API answers a wrong id with a **bare 404** — fine for humans with DevTools, dead end for an LLM. The MCP layer translates status codes into errors with a **hint that names the tool that fixes the problem**:

```json
{"error":"dog_not_found","message":"No dog with id 99 exists in the shelter.","hint":"Call list_dogs to see all dogs and their valid ids."}
```

```json
{"error":"already_adopted","message":"The dog with id 6 has already been adopted.","hint":"Call list_dogs with status 'Available' to find dogs that can still be adopted."}
```

Watch what happens in Copilot: it reads the hint, calls `list_dogs`, and completes the task — no human intervention. That loop is the single biggest quality lever you have as an MCP author.

Also note `adopt_dog`'s description: *"This is a real state change … Only call it when the user has clearly chosen a dog."* Descriptions are not only about *when to use* a tool — also about *when NOT to*.

## Run it

1. `dotnet run --project src/DogShelter.AppHost`
2. Restart the `dog-shelter` MCP server in VS Code
3. Copilot Chat, **Agent mode**. Try in order:
   - **`How is the shelter doing? Any dog that's been waiting especially long?`** → `shelter_stats`
   - **`Tell me more about dog 6`** → `get_dog`
   - **`Adopt dog 99 for Familie Becker`** → watch the 404 hint + self-correction
   - **`Adopt Heidi for Familie Müller`** → `list_dogs` (id lookup) → `adopt_dog`, card flips on <http://localhost:5200> 🎉
   - **`A puppy was just found near the Hauptbahnhof, mixed breed, very playful. Register him as Strolch.`** → `add_dog`

## Expected result

- 🔧 tool list shows 6 tools (ping + 5 real ones)
- The "dog 99" prompt produces a visible recovery: failed call → `list_dogs` → sensible answer or follow-up question
- Adoptions show up on the frontend within 5 seconds

## Troubleshooting

- **Copilot asks for confirmation before every tool call** → that's a feature (tool approval). Use *Continue* / *Allow for this session*.
- **Copilot adopts the wrong dog** → your `list_dogs` output is its only source. Check the tool output in the chat expander — did it filter correctly?
- **Errors as exceptions instead of JSON hints** → make sure you `return` the error string, don't `throw`. Thrown exceptions become generic protocol errors the LLM understands far worse.
- **Everything else** → see M1/M2 READMEs (server restart, stdout poisoning, API not running).

## Next milestone

```bash
git checkout finished
```
