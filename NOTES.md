# Teaching notes

## Preferences / stated intent
- Topic: Microsoft Agent Framework
- Language pivot: **C# only**
- Anchor tutorial: https://learn.microsoft.com/en-us/agent-framework/get-started/your-first-agent?pivots=programming-language-csharp
- **Why:** Evaluate MAF for the team (stack decision)
- **Near-term win:** Hello agent runs end-to-end

## Working notes
- Workspace started empty (2026-07-17)
- Mission established from interview answers
- Curriculum spine: First Agent → Tools → Tool approval → Multi-turn → Memory → Workflows → … → Hosting
- **One project per lesson** under `src/` (do not overwrite older Program.cs)
- Solution: `src/MsAgentFrameworkLessons.slnx`
- Legacy `src/HelloAgent` deprecated (may be locked by Rider); use numbered projects
- Shared packages: `src/Directory.Build.props`
- Env: each lesson `Properties/launchSettings.json` (<your-resource> / gpt-5.4-mini)
- Local DAC: `ExcludeManagedIdentityCredential = true`
- Docs vs SDK: `FunctionApproval*` → `ToolApproval*` in MEAI 10.x

## Lesson map

| # | Topic | HTML | Code |
|---|--------|------|------|
| 0001 | First agent + streaming | `lessons/0001-…html` | `src/0001-first-agent` |
| 0002 | Add tools | `lessons/0002-…html` | `src/0002-add-tools` |
| 0003 | Tool approval (HITL) | `lessons/0003-tool-approval.html` | `src/0003-tool-approval` |
| 0004 | Multi-turn sessions | `lessons/0004-…html` | `src/0004-multi-turn` |
| 0005 | Memory & persistence | `lessons/0005-memory-and-persistence.html` | `src/0005-memory` |
| 0006 | Workflows (sequential agents) | `lessons/0006-workflows.html` | `src/0006-workflows` |
| 0007 | Concurrent fan-out / fan-in | `lessons/0007-concurrent-workflows.html` | `src/0007-concurrent` |
| 0008 | Handoff orchestration | `lessons/0008-handoff-workflows.html` | `src/0008-handoffs` |
| 0009 | Agent middleware | `lessons/0009-middleware.html` | `src/0009-middleware` |
| 0010 | Agent Harness | `lessons/0010-harness.html` | `src/0010-harness` |
| 0011 | Observability (OpenTelemetry) | `lessons/0011-observability.html` | `src/0011-observability` |
| 0012 | Host your agent (ASP.NET + Responses) | `lessons/0012-host-your-agent.html` | `src/0012-hosting` |
| 0013 | Frontend tools over AG-UI | `lessons/0013-frontend-tools.html` | `src/0013-frontend-tools` (Server + Client) |

## Progress
- 0001 COMPLETE (quiz 4/4 + Paris + streaming)
- 0002 tools practiced (weather + content dump)
- 0003 approval practiced (approve path); dedicated lesson preserved
- 0004 multi-turn verified (same vs fresh session)
- 0005 practiced: AIContextProvider memory sample verified (Alice/20, serialize, new session copy). Quiz optional.
- 0006 COMPLETE (quiz 4/4 + sequential workflow + security section).
- 0007 COMPLETE (quiz 4/4 + concurrent Physicist || Chemist fan-in verified).
- 0008 practiced (handoffs + interactive follow-up; re-triage without EnableReturnToPrevious).
- 0009 COMPLETE (quiz 4/4 + middleware smoke: allowed / BLOCKED / allowed again).
- **0010 practiced** — harness + web search via Responses client (`GetProjectResponsesClient`); Chat Completions + HostedWebSearchTool → 400 `web_search_options`. Quiz optional.
- **0011 verified (2026-07-29)** — live console OTel: `invoke_agent` / `chat` / `execute_tool` + token metrics (TraceId shared). Quiz optional.
- **0012 ready** — local ASP.NET Core host + OpenAI Responses (`src/0012-hosting`). Not yet practiced.
- **0013 ready** (2026-12-23) — AG-UI frontend tools; sample verified by teacher (POSTs per question: 1 / 2 / 1). Uses MAF 1.29, isolated from the 1.13 pin. Not yet practiced.
- Next after 0013: AG-UI Step04 human-in-the-loop, team evaluation write-up, or Foundry Hosted Agents / App Insights.
- Say **continue** to pick up.

## Learning records
- `learning-records/0001-…` … `0011-observability.md`
