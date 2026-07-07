# M4 · `finished` — Resources, prompts and the grand finale

Tools answered "what can the agent *do*". This milestone adds the other two MCP primitives and a finale tool that makes the agent **chain 3 tools** on one sentence.

## What's new

| Primitive | Name | File | Who triggers it |
|-----------|------|------|-----------------|
| Resource | `shelter://policy` | `Resources/ShelterResources.cs` | the **user** attaches it as context |
| Prompt | `find_my_match` | `Prompts/ShelterPrompts.cs` | the **user** picks it from the `/` menu |
| Tool | `generate_adoption_certificate` | `Tools/CertificateTools.cs` | the **model** decides |

That third column is the mental model for the three primitives: *model-controlled* (tools), *user-controlled* (prompts), *app/user-controlled* (resources).

`Program.cs` gains `.WithResourcesFromAssembly().WithPromptsFromAssembly()` — same discovery pattern as tools.

## The finale tool

`generate_adoption_certificate(dogId, adopterName)` refuses to issue paperwork for a dog that isn't adopted:

```json
{"error":"not_adopted","message":"Senta (id 10) has not been adopted yet…","hint":"Call adopt_dog with this dog's id and the adopter's name first…"}
```

So one sentence forces a plan: **`list_dogs` → `adopt_dog` → `generate_adoption_certificate`** — and the certificate applies shelter policy (fee waived after 180+ days) computed from live API data.

## Run the demo

1. `dotnet run --project src/DogShelter.AppHost` — put the frontend (<http://localhost:5200>) on the beamer
2. Restart the `dog-shelter` MCP server; 🔧 should show 7 tools + resource + prompt
3. Copilot Chat, **Agent mode**:

**The one-liner finale:**

> Familie Yilmaz — two kids (4 and 7), city apartment, first dog — wants to adopt today. Find the best match according to shelter policy, adopt, and hand me the certificate.

Watch: policy check → `list_dogs` (filtered) → `adopt_dog` → `generate_adoption_certificate`, card flips to *Adopted 🎉* on the beamer, certificate renders in chat. If the match is Senta (300+ days), the fee shows **0 € — waived**.

**Resource demo:** Chat → *Add Context…* → *MCP Resources* → `adoption_policy`. Ask *"Summarize the rules that apply to a senior adopter."*

**Prompt demo:** type `/` → `mcp.dog-shelter.find_my_match` → household: *"retired couple, 70, quiet house with garden"* → guided matching conversation.

## Expected result

- `resources/list` shows `shelter://policy`, `prompts/list` shows `find_my_match`
- The finale one-liner produces a 3-tool chain without any manual tool naming
- Certificate for a 180+ day resident shows the waived fee

## Troubleshooting

- **Resource/prompt missing** → `.WithResourcesFromAssembly()` / `.WithPromptsFromAssembly()` present in `Program.cs`? Server restarted?
- **Agent adopts without asking** → agents are eager. The `find_my_match` prompt explicitly tells it to confirm first — use it for the guided flow, or add "ask me before adopting" to your message.
- **Certificate for the wrong dog** → the agent passes `dogId` from its own earlier `adopt_dog` call. Check that call's arguments in the chat expander.
- **Everything else** → see M1–M3 READMEs.

## You are here

```
start → mcp-skeleton → first-tool → full-tools → finished ✔
```

Workshop overview and prerequisites live on the `main` branch.
