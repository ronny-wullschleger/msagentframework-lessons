# Learning record — Lesson 0011

**Lesson:** Observability with OpenTelemetry  
**Date:** 2026-07-29  
**Status:** VERIFIED (live console telemetry)

## Code

- `src/0011-observability/Program.cs`
- Lesson: `lessons/0011-observability.html`

## Evidence

| Checkpoint | Status |
|---|---|
| Project builds | Verified |
| Agent turns (Zurich + Bern weather) | Verified |
| Console OTel Activity / span dump | Verified |
| Parent TraceId printed | Verified (`d21f181d68d32802a4eee68112a31577`) |
| Tool path visible in telemetry | Verified (`execute_tool …GetWeather…`) |
| GenAI metrics (`token.usage`, `operation.duration`) | Verified |
| (Optional) Aspire Traces UI | Not run |
| Quiz | Optional / learner |

## Notes

- Console exporter always on for local proof without a backend
- OTLP optional via `OTEL_EXPORTER_OTLP_ENDPOINT` (launchSettings: `http://localhost:4317`)
- Disable OTLP with `OTEL_DISABLE_OTLP=1` if nothing listens (used in verified run)
- `EnableSensitiveData = true` for demo only — saw prompts, tool args, token counts on spans
- Instrument both `IChatClient.UseOpenTelemetry` and `AIAgent.UseOpenTelemetry` (source: `Lesson0011.Observability`)
- Observed spans: `Lesson run` → `Turn N` → `invoke_agent WeatherObserver` → `chat gpt-5.4-mini` + `execute_tool` + HTTP `POST …/openai/v1/responses`
- Packages: OpenTelemetry **1.17.0** (+ Console, OTLP, Http instrumentation)
- Official sample: `dotnet/samples/02-agents/AgentOpenTelemetry`
