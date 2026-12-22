# Learning record — Lesson 0008

**Lesson:** Handoff orchestration (dynamic agent routing)  
**Date:** 2026-07-22  
**Status:** READY (smoke-run verified; quiz pending learner)

## Code

- `src/0008-handoffs/Program.cs`

## Evidence

| Checkpoint | Status |
|---|---|
| Project builds | Verified |
| Math Q → math_tutor | Verified (smoke run) |
| History Q → history_tutor | Verified (smoke run) |
| Second math → math_tutor | Verified (smoke run) |
| Quiz | Pending |

## Verified output highlights

- Q1 derivative → `math_tutor` (2x via power rule)
- Q2 WWII → `history_tutor` (1939–1945 summary)
- Q3 integral of 2x → `math_tutor` (x² + C)
- Triage often silent on stream (handoff tool only) — expected

## Notes

- API: `AgentWorkflowBuilder.CreateHandoffBuilderWith` + `WithHandoffs`
- Packages: `Microsoft.Agents.AI.Workflows` 1.13.0 (shared Foundry packages via Directory.Build.props)
- Contrast: sequential (fixed edges) / concurrent (fan-out) / handoff (agent chooses next owner)
- **Bug fixed (Q3 silent):** `AgentResponseUpdateEvent` subclasses `WorkflowOutputEvent`. Breaking on every `WorkflowOutputEvent` aborts mid-stream. Use `OpenStreamingAsync` + natural `WatchStreamAsync` end; exclude update/response subclasses if you match pure output.
