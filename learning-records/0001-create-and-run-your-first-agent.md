# Learning record — Lesson 0001

**Lesson:** Create and run your first agent (C#)  
**Date:** 2026-07-17  
**Status:** Complete (end-to-end)

## Evidence

| Checkpoint | Status |
|---|---|
| Knowledge (pipeline, agent vs workflow, env/auth) | Covered in chat + lesson HTML |
| Quiz | **4/4** |
| Practice (console app + real model response) | **Yes** — `dotnet run` returned Paris answer |
| Stretch (RunStreamingAsync) | **Done** — same agent, `await foreach` over updates |

## What ran

- Project: `src/0001-first-agent` (frozen; was `src/HelloAgent`)
- Endpoint: `https://<your-resource>.openai.azure.com/`
- Deployment: `gpt-5.4-mini`
- Auth: `DefaultAzureCredential` with `ExcludeManagedIdentityCredential = true` (local laptop; `az login` identity)
- Prompt: "What is the largest city in France?"
- Response: "The largest city in France is **Paris**."

## Gotchas learned (team-eval gold)

1. **NuGet DNS blips** — `No such host is known (api.nuget.org)` is network/DNS, not package names; retry works.
2. **Rider MSBuild** — SSMS MSBuild + empty `/t:` is IDE toolset misconfig; use `dotnet build` / point Rider at SDK.
3. **Deployment name ≠ model name** — use the deployment column (here `gpt-5.4-mini` happened to match).
4. **Local auth** — plain `DefaultAzureCredential()` can fail hard probing Managed Identity on a laptop; exclude MI or use `AzureCliCredential` after `az login`.
5. **Endpoint types** — classic `*.openai.azure.com` worked with this `AIProjectClient.AsAIAgent` path for their Foundry-linked resource.

## Next

- Optional stretch: `RunStreamingAsync`
- Lesson 0002: tools (next official get-started skill teams care about)
