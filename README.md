# M0 · `start` — The AI-unaware REST API

Welcome to **Tierheim Wuffhausen** 🐕 — a perfectly ordinary dog-shelter system.
It has a REST API with Swagger, a little web frontend, an Aspire dashboard. It has **no idea AI agents exist**.

This is the starting point of the workshop. Everything we build in M1–M4 wraps the API without changing it.

## What's in this milestone

- `src/DogShelter.Api` — ASP.NET Core minimal API (.NET 10), in-memory data, 10 seeded dogs, Swagger UI
- `src/DogShelter.Web` — deliberately simple Blazor page showing the dogs (auto-refreshes every 5 s)
- `src/DogShelter.AppHost` — .NET Aspire AppHost that starts both with one command
- **No MCP anywhere.** That's the point.

## Endpoints

| Method | Route | What it does |
|--------|-------|--------------|
| GET | `/dogs` | List dogs. Filters: `?status=Available&size=Small&trait=good-with-kids` |
| GET | `/dogs/{id}` | One dog. Returns a **bare 404** if not found — remember this for M3 |
| POST | `/dogs` | Register a new dog |
| POST | `/adoptions` | Adopt a dog: `{ "dogId": 4, "adopterName": "Familie Schneider" }`. Bare **409** if already adopted |
| GET | `/stats` | Shelter statistics |

## Run it

Everything at once (recommended):

```bash
dotnet run --project src/DogShelter.AppHost
```

The console prints a dashboard link (`http://localhost:15000/login?t=…`) — open it to see both apps, their logs and endpoints. Fixed ports, always:

| App | URL |
|-----|-----|
| API + Swagger | <http://localhost:5199> |
| Web frontend | <http://localhost:5200> |
| Aspire dashboard | <http://localhost:15000> (token link in console) |

Just the API alone also works: `cd src/DogShelter.Api && dotnet run`.

Quick check from a terminal:

```bash
curl http://localhost:5199/dogs
curl http://localhost:5199/stats
```

## Expected result

- Dashboard shows `api` and `web` both green/Running
- <http://localhost:5200> shows 10 dog cards (Bruno, Frieda, Kaiser, …), all "Available"
- Swagger UI at <http://localhost:5199> shows 5 endpoints

Try it: adopt Frieda in Swagger (`POST /adoptions`, `{"dogId": 2, "adopterName": "you"}`) and watch her card flip to *Adopted 🎉* on the frontend within 5 seconds. An AI agent will do this for us later — hands-free.

## The question this milestone asks

Open Copilot Chat and ask: *"Which dog in my shelter would suit a family with small kids in an apartment?"*
Copilot can read the **code**, but an agent has no way to **call** this running API. OpenAPI describes *how* to call it, not *when* or *why*. That gap is what MCP fills → switch to branch `mcp-skeleton`.

## Troubleshooting

- **Port 5199/5200/15000 already in use** → a previous run is still alive. Kill it: `lsof -ti :5199 -ti :5200 -ti :15000 | xargs kill` (macOS/Linux) or `netstat -ano | findstr 5199` + Task Manager (Windows).
- **Dashboard asks for a token** → copy the full login URL from the console output, it contains `?t=<token>`.
- **`dotnet: command not found` / wrong SDK** → install .NET 10 SDK, verify with `dotnet --list-sdks` (see PREREQS.md on `main`).
- **Frontend shows "Can't reach the shelter API"** → the API isn't running (or still starting). The AppHost starts it for you; standalone, start `DogShelter.Api` first.
- **Data reset after restart** → intentional. It's an in-memory list, not a database.

## Next milestone

```bash
git checkout mcp-skeleton
```
