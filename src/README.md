# Lesson sample projects (C#)

Each lesson has its **own** project and `Program.cs` so you can revisit code without overwriting.

| Lesson | Project | Run |
|--------|---------|-----|
| 0001 First agent (+ streaming) | `0001-first-agent` | `dotnet run --project src/0001-first-agent` |
| 0002 Add tools | `0002-add-tools` | `dotnet run --project src/0002-add-tools` |
| 0003 Tool approval (HITL) | `0003-tool-approval` | `dotnet run --project src/0003-tool-approval` |
| 0004 Multi-turn sessions | `0004-multi-turn` | `dotnet run --project src/0004-multi-turn` |
| 0005 Memory & persistence | `0005-memory` | `dotnet run --project src/0005-memory` |
| 0006 Workflows (sequential agents) | `0006-workflows` | `dotnet run --project src/0006-workflows` |
| 0007 Concurrent (fan-out / fan-in) | `0007-concurrent` | `dotnet run --project src/0007-concurrent` |
| 0008 Handoffs | `0008-handoffs` | `dotnet run --project src/0008-handoffs` |
| 0009 Middleware | `0009-middleware` | `dotnet run --project src/0009-middleware` |
| 0010 Harness | `0010-harness` | `dotnet run --project src/0010-harness` |
| 0011 Observability (OTel) | `0011-observability` | `dotnet run --project src/0011-observability` |
| 0012 Host your agent (HTTP) | `0012-hosting` | `dotnet run --project src/0012-hosting` |
| 0013 Frontend tools (AG-UI) | `0013-frontend-tools` | `dotnet run --project src/0013-frontend-tools/Server`, then in a second terminal `dotnet run --project src/0013-frontend-tools/Client` |

Solution: `src/MsAgentFrameworkLessons.slnx`

Env vars are set in each project's `Properties/launchSettings.json` (used by `dotnet run`).

Shared packages: `src/Directory.Build.props` (0013 has its own, on a newer package line)
