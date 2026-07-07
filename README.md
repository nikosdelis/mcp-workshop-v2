# MCP is all you need 🐕 — Workshop repo

**"MCP is all you need to make an AI agent consume your RESTful API"**
WeAreDevelopers World Congress · hands-on workshop · .NET 10, VS Code, GitHub Copilot (Agent mode)

You build a dog shelter's REST API into a full MCP server, milestone by milestone, and finish with an AI agent that finds, adopts and certifies a dog on a single sentence.

## Branch map

| Branch | Milestone | You get |
|--------|-----------|---------|
| `start` | M0 | The "AI-unaware" victim: REST API + Swagger, Blazor frontend, Aspire AppHost |
| `mcp-skeleton` | M1 | MCP server skeleton, `ping` tool, `.vscode/mcp.json` |
| `first-tool` | M2 | `list_dogs` wraps the first real endpoint |
| `full-tools` | M3 | All endpoints wrapped + self-correcting errors |
| `finished` | M4 | Resource, prompt, certificate finale (3-tool chain) |
| `main` | — | = `finished` + this overview + PREREQS.md |

Missed a step during the workshop? Jump ahead: `git stash && git checkout <next-branch>`. Every branch builds and runs out of the box. Each branch's `README.md` explains that milestone.

## Quick start

```bash
git clone <this-repo> && cd mcp-workshop-v2
git checkout start
dotnet run --project src/DogShelter.AppHost
```

API+Swagger <http://localhost:5199> · Frontend <http://localhost:5200> · Aspire dashboard <http://localhost:15000> (token in console).

## Before the workshop

Read **[PREREQS.md](PREREQS.md)** *before* the conference — the NuGet restore is not something you want to do on conference WiFi.
