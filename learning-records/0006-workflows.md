# Learning record — Lesson 0006

**Lesson:** Workflows (sequential agents as executors)  
**Date:** 2026-07-20  
**Status:** COMPLETE

## Code

- `src/0006-workflows/Program.cs`

## Evidence

| Checkpoint | Status |
|---|---|
| Project builds | Verified |
| French → Spanish → English pipeline runs | Verified (run) |
| Streaming `AgentResponseUpdateEvent` visible | Verified |
| Quiz | **4/4** |
| Security: MAF vs prompt injection (docs + lesson section) | Covered |

## Verified output highlights

- French: Bonjour le monde !
- Spanish: ¡Hola mundo!
- English: Hello World!

## Notes

- Package: `Microsoft.Agents.AI.Workflows` 1.13.0 (project-local)
- Pattern: `WorkflowBuilder` + `AddEdge` + `InProcessExecution.RunStreamingAsync` + `TurnToken`
- Official sample uses `FOUNDRY_*` env vars; this lesson keeps `AZURE_OPENAI_*` like 0001–0005
- Prompt injection: MAF does not auto-protect; C# has tool approval + middleware; FIDES is Python-only for now
