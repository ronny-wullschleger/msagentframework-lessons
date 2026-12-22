# Learning record — Lesson 0010

**Lesson:** Agent Harness (batteries-included multi-step agent)  
**Date:** 2026-07-22  
**Status:** PRACTICED (web search path verified; quiz optional)

## Code

- `src/0010-harness/Program.cs`

## Evidence

| Checkpoint | Status |
|---|---|
| Project builds | Verified |
| `AsHarnessAgent` + session turn 1 | Verified |
| Multi-turn same session | Verified (turn 2 half-day) |
| Web search via Responses client | Verified (exhibitions “today”) |
| Chat Completions + web search | Fails as expected (400 `web_search_options`) |
| Quiz | Optional / not recorded |

## Notes

- Package: `Microsoft.Agents.AI.Harness` **1.13.0-preview.260703.1** (aligned with Foundry 1.13 line)
- Create: `IChatClient.AsHarnessAgent(HarnessAgentOptions)`
- **Web search:** `HostedWebSearchTool` → needs **Responses** client (`GetProjectResponsesClient().AsIChatClient(deployment)`). Chat Completions path → `HTTP 400 web_search_options`.
- Demo can toggle `enableWebSearch`; file memory / file access / skills / OTel disabled for quiet local run
- Experimental: `MAAI001` / `OPENAI001` suppressed in csproj
- Contrast: plain agent + workflows (0001–0009) vs harness for long multi-step tasks
