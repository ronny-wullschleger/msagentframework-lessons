# Learning record — Lesson 0007

**Lesson:** Concurrent workflows (fan-out / fan-in)  
**Date:** 2026-07-20  
**Status:** COMPLETE

## Code

- `src/0007-concurrent/Program.cs`

## Evidence

| Checkpoint | Status |
|---|---|
| Project builds | Verified |
| Physicist \|\| Chemist parallel run | Verified (run) |
| Fan-in combined “Perspectives” output | Verified |
| Quiz | **4/4** |

## Verified output highlights

- Combined result includes **## Chemist** and **## Physicist** sections on “What is temperature?”
- Streaming tokens interleave when observed (expected for concurrent agents)

## Notes

- Packages: `Microsoft.Agents.AI.Workflows` + `Microsoft.Agents.AI.Workflows.Generators` 1.13.0
- Pattern: `AddFanOutEdge` + `AddFanInBarrierEdge` + start executor (ChatMessage + TurnToken) + aggregation executor
- High-level alternative: `AgentWorkflowBuilder.BuildConcurrent` (documented in lesson; low-level used for teaching edges)
