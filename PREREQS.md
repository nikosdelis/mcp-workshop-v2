# Prerequisites — do this BEFORE the workshop

⚠️ **Conference WiFi warning:** the first `dotnet restore` downloads the MCP SDK, Aspire and its orchestration binaries (a few hundred MB). On congress WiFi with 200 people this takes forever or fails. **Do everything on this page at home or in the hotel.** The workshop itself then works fully offline.

## 1. Install

| What | Version | Check |
|------|---------|-------|
| .NET SDK | **10.x** | `dotnet --list-sdks` shows a `10.0.*` entry |
| VS Code | current | `code --version` |
| Git | any recent | `git --version` |
| VS Code extension: **GitHub Copilot** (+ Chat) | current | Copilot icon in status bar |

**Copilot subscription:** you need working GitHub Copilot with **Agent mode** (Copilot Free works — it includes a monthly allowance of agent requests; Pro/Business obviously fine). Test at home: open Copilot Chat, switch mode dropdown to **Agent**, ask it anything. If Agent mode is missing: update VS Code + Copilot Chat extension.

macOS, Windows and Linux all work. No Docker, no Azure account, no API keys needed.

## 2. Clone and pre-restore

```bash
git clone <REPO-URL> mcp-workshop
cd mcp-workshop

# warm the NuGet cache for every branch (they share packages)
git checkout start      && dotnet restore
git checkout finished   && dotnet restore
git checkout start
```

## 3. Verify (2 minutes, saves you 30 tomorrow)

```bash
# 1) the app stack starts
dotnet run --project src/DogShelter.AppHost
```

Open <http://localhost:5200> → you should see 10 dog cards. `Ctrl+C` to stop.

```bash
# 2) the finished MCP server handshakes (run from repo root)
git checkout finished
printf '%s\n' \
 '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"test","version":"1.0"}}}' \
 '{"jsonrpc":"2.0","method":"notifications/initialized"}' \
 '{"jsonrpc":"2.0","id":2,"method":"tools/list"}' | dotnet run --project src/DogShelter.Mcp
git checkout start
```

You should see JSON containing `"serverInfo"` and a list of 7 tools. Ignore log lines — they're on stderr.

## 4. Optional but nice

- Familiarity with minimal APIs helps but isn't required — all API code is written for you.
- If you use a corporate proxy/VPN that intercepts localhost or blocks NuGet: sort that out at home too.

## Troubleshooting installs

- **`dotnet --list-sdks` shows only 8.x/9.x** → install .NET 10 SDK from <https://dotnet.microsoft.com/download/dotnet/10.0>; multiple SDKs coexist fine.
- **Copilot has no Agent mode** → update VS Code (needs a recent version) and the Copilot Chat extension; sign out/in of GitHub.
- **`dotnet restore` fails behind proxy** → set `HTTP_PROXY`/`HTTPS_PROXY` env vars or configure `%AppData%\NuGet\NuGet.Config`.
