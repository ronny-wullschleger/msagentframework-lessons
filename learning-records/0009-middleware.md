# Learning record — Lesson 0009

**Lesson:** Agent middleware (run + function + chat client)  
**Date:** 2026-07-22  
**Status:** COMPLETE

## Code

- `src/0009-middleware/Program.cs`

## Evidence

| Checkpoint | Status |
|---|---|
| Project builds | Verified |
| Run 1 weather + tool logs | Verified |
| Run 2 security BLOCKED (no chat/function) | Verified |
| Run 3 weather after block | Verified |
| Quiz | **4/4** |

## Verified output highlights

- Zurich: `[security] allowed` → `[chat]` → `[function] GetWeather location=Zurich` → answer
- Password prompt: `[security] BLOCKED` only — no model/tool
- Bern: full chain again

## Notes

- Register: `clientFactory` + `AsBuilder().Use` (function + run)
- Sample: `Agent_Step11_Middleware` (PII, HITL, more layers)
- Pilot takeaway: middleware + tool approval = C# safety baseline until FIDES .NET
