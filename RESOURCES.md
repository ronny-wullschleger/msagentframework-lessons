# Microsoft Agent Framework Resources

Primary track: **C#** via the official get-started tutorial path on Microsoft Learn.

## Knowledge

- [Docs: Agent Framework documentation hub](https://learn.microsoft.com/en-us/agent-framework/)
  Entry point for the whole product surface. Use for: finding the next official topic after each lesson.
- [Docs: Microsoft Agent Framework Overview](https://learn.microsoft.com/en-us/agent-framework/overview/)
  What agents, harness, and workflows are; when to use agents vs workflows; relationship to Semantic Kernel and AutoGen. Use for: conceptual framing before coding.
- [Tutorial: Step 1 — Your First Agent (C#)](https://learn.microsoft.com/en-us/agent-framework/get-started/your-first-agent?pivots=programming-language-csharp)
  Create an `AIAgent`, call `RunAsync` / `RunStreamingAsync`, NuGet packages, Azure credentials. Use for: Lesson 1 skill target.
- [Docs: Running Agents](https://learn.microsoft.com/en-us/agent-framework/agents/running-agents)
  Streaming vs non-streaming run APIs and related options. Use for: deepening Step 1 after the hello-world agent works.
- [Sample: `01_hello_agent` (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/01-get-started/01_hello_agent)
  Full runnable sample linked from the official tutorial. Use for: comparing against your own project when stuck.
- [GitHub: microsoft/agent-framework](https://github.com/microsoft/agent-framework)
  Open-source SDK source, issues, samples tree. Use for: API reality-check, bugs, and advanced samples.
- [Blog: Introducing Microsoft Agent Framework (Foundry)](https://devblogs.microsoft.com/foundry/introducing-microsoft-agent-framework-the-open-source-engine-for-agentic-ai-apps/)
  Product positioning and design intent from the shipping team. Use for: "why this framework exists" context.

## Wisdom (Communities)

- [GitHub Issues — microsoft/agent-framework](https://github.com/microsoft/agent-framework/issues)
  First-party place for bugs, API questions, and sample gaps. Use for: concrete failures and repros.
- [Azure AI Foundry Discord](https://aka.ms/foundry/discord)
  Official community space referenced by Microsoft. Use for: peer patterns and preview-era gotchas.
- [r/dotnet](https://www.reddit.com/r/dotnet/)
  Active .NET community; Agent Framework threads appear here. Use for: practical C# wiring questions (filter for signal).

- [Tutorial: Step 2 — Add Tools (C#)](https://learn.microsoft.com/en-us/agent-framework/get-started/add-tools?pivots=programming-language-csharp)
  `[Description]` methods, `AIFunctionFactory.Create`, `tools:` on `AsAIAgent`. Use for: Lesson 0002.
- [Docs: Function tools](https://learn.microsoft.com/en-us/agent-framework/agents/tools/function-tools)
  Deeper function-tool patterns. Use for: after Step 2 works.
- [Sample: `02_add_tools` (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/01-get-started/02_add_tools)
  Official weather-tool sample. Use for: comparing against HelloAgent after Lesson 0002.

- [Tutorial: Step 3 — Multi-Turn Conversations (C#)](https://learn.microsoft.com/en-us/agent-framework/get-started/multi-turn?pivots=programming-language-csharp)
  `AgentSession`, `CreateSessionAsync`, pass session to `RunAsync`. Use for: Lesson 0003.
- [Sample: `03_multi_turn` (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/01-get-started/03_multi_turn)
  Official multi-turn sample. Use for: comparing HelloAgent session demo.
- [Docs: Tool approval (HITL)](https://learn.microsoft.com/en-us/agent-framework/agents/tools/tool-approval?pivots=programming-language-csharp)
  Approval-required tools; session-based approve/reject loop. Use for: Lesson 0002 stretch / production gates.
  Note: package types may be `ToolApprovalRequestContent` while docs still say `FunctionApprovalRequestContent`.

- [Tutorial: Step 4 — Memory & Persistence (C#)](https://learn.microsoft.com/en-us/agent-framework/get-started/memory?pivots=programming-language-csharp)
  Chat history defaults + custom providers. Use for: Lesson 0005.
- [Sample: `04_memory` (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/01-get-started/04_memory)
  `AIContextProvider` / `UserInfoMemory`, serialize session. Use for: Lesson 0005 code comparison.

- [Docs: Workflows overview](https://learn.microsoft.com/en-us/agent-framework/workflows/)
  Agents vs workflows; executors, edges, checkpointing, multi-agent patterns. Use for: Lesson 0006 framing.
- [Docs: Agents in Workflows (C#)](https://learn.microsoft.com/en-us/agent-framework/workflows/agents-in-workflows?pivots=programming-language-csharp)
  Sequential agent pipeline, TurnToken, streaming events. Use for: Lesson 0006 skill target.
- [Sample: `02_AgentsInWorkflows` (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/03-workflows/_StartHere/02_AgentsInWorkflows)
  Official French→Spanish→English translation workflow. Use for: comparing against `src/0006-workflows`.
- [Samples: .NET workflows tree](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/03-workflows)
  Concurrent, handoff, checkpoint, HITL, sub-workflows. Use for: post-0006 deep dives.
- [NuGet: Microsoft.Agents.AI.Workflows](https://www.nuget.org/packages/Microsoft.Agents.AI.Workflows)
  Graph builder and in-process execution package. Use for: Lesson 0006 project reference.

- [Docs: Concurrent orchestration](https://learn.microsoft.com/en-us/agent-framework/workflows/orchestrations/concurrent)
  Parallel multi-agent / fan-out fan-in patterns. Use for: Lesson 0007.
- [Docs: Edges (fan-out / fan-in)](https://learn.microsoft.com/en-us/agent-framework/workflows/edges)
  `AddFanOutEdge`, `AddFanInBarrierEdge`, conditional routing. Use for: understanding 0007 graph wiring.
- [Sample: Concurrent (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/03-workflows/Concurrent/Concurrent)
  Physicist + Chemist parallel sample. Use for: comparing against `src/0007-concurrent`.
- [NuGet: Microsoft.Agents.AI.Workflows.Generators](https://www.nuget.org/packages/Microsoft.Agents.AI.Workflows.Generators)
  Source generator for `[MessageHandler]` / `[SendsMessage]` custom executors. Use for: Lesson 0007 project.

- [Docs: Handoff orchestration](https://learn.microsoft.com/en-us/agent-framework/workflows/orchestrations/handoff)
  Dynamic agent-to-agent transfer of ownership; mesh topology; interactive by default. Use for: Lesson 0008.
- [Docs: Workflow orchestrations index](https://learn.microsoft.com/en-us/agent-framework/workflows/orchestrations/)
  Sequential, concurrent, handoff, group chat, magentic. Use for: choosing a multi-agent pattern for the pilot.
- [Sample: Handoff (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/03-workflows/Orchestration/Handoff)
  Intake + expert mesh with streaming REPL. Use for: comparing against `src/0008-handoffs`.
- [Blog: A Tour of Handoff Orchestration](https://devblogs.microsoft.com/agent-framework/a-tour-of-handoff-orchestration-pattern/)
  Design narrative for when handoff fits. Use for: team evaluation framing.

- [Docs: Agent Middleware](https://learn.microsoft.com/en-us/agent-framework/agents/middleware/)
  Run / function / IChatClient interception chains. Use for: Lesson 0009.
- [Docs: Agent pipeline architecture](https://learn.microsoft.com/en-us/agent-framework/agents/agent-pipeline)
  Where middleware sits relative to context providers and the model. Use for: mental model.
- [Sample: Agent_Step11_Middleware (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/Agents/Agent_Step11_Middleware)
  Guardrails, PII, function override, HITL approval middleware. Use for: comparing against `src/0009-middleware`.

- [Docs: Agent Harnesses](https://learn.microsoft.com/en-us/agent-framework/agents/harness)
  Batteries-included multi-step agent (todos, modes, compaction, approvals). Use for: Lesson 0010.
- [Tutorial: Step 6 — Agent Harness (C#)](https://learn.microsoft.com/en-us/agent-framework/get-started/harness?pivots=programming-language-csharp)
  `AsHarnessAgent` + session loop. Use for: minimal create path.
- [Samples: .NET Harness tree](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/Harness)
  Research, background agents, file access, loop evaluators, “build your own claw”. Use for: post-0010 deep dives.
- [NuGet: Microsoft.Agents.AI.Harness](https://www.nuget.org/packages/Microsoft.Agents.AI.Harness)
  `HarnessAgent` / `AsHarnessAgent` package. Use for: Lesson 0010 project reference.

- [Docs: Observability (OpenTelemetry)](https://learn.microsoft.com/en-us/agent-framework/agents/observability)
  Enable traces/metrics/logs on chat client + agent; GenAI semantic conventions. Use for: Lesson 0011.
- [Sample: AgentOpenTelemetry (.NET)](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/AgentOpenTelemetry)
  Full OTLP + optional App Insights sample. Use for: comparing against `src/0011-observability`.
- [Docs: Workflows Observability](https://learn.microsoft.com/en-us/agent-framework/workflows/observability)
  Extra workflow spans beyond plain agents. Use for: multi-agent pilot monitoring.
- [OpenTelemetry GenAI semantic conventions](https://opentelemetry.io/docs/specs/semconv/gen-ai/)
  Attribute names for LLM/agent/tool spans. Use for: interpreting console/Aspire dumps.
- [Aspire Dashboard (standalone)](https://learn.microsoft.com/en-us/dotnet/aspire/fundamentals/dashboard/overview)
  Local UI for OTLP traces. Use for: Lesson 0011 stretch practice.
- [NuGet: OpenTelemetry.Exporter.Console](https://www.nuget.org/packages/OpenTelemetry.Exporter.Console)
  Terminal span dump without a collector. Use for: zero-infra proof runs.

- [Tutorial: Step 7 — Host Your Agent (C#)](https://learn.microsoft.com/en-us/agent-framework/get-started/hosting)
  ASP.NET Core `AddAIAgent` + protocol adapters. Use for: Lesson 0012 skill target.
- [Docs: Hosting overview](https://learn.microsoft.com/en-us/agent-framework/hosting/)
  Foundry Hosted Agents vs self-host vs Durable Extension. Use for: team evaluation hosting choice.
- [Docs: Self-hosting](https://learn.microsoft.com/en-us/agent-framework/hosting/self-hosting/)
  `Microsoft.Agents.AI.Hosting`, session store, isolation. Use for: what you still own in production.
- [Docs: OpenAI-compatible endpoints](https://learn.microsoft.com/en-us/agent-framework/hosting/self-hosting/openai-endpoints)
  `MapOpenAIResponses` / Chat Completions paths. Use for: Lesson 0012 HTTP practice.
- [Docs: Foundry Hosted Agents](https://learn.microsoft.com/en-us/agent-framework/hosting/foundry-hosted-agent)
  Microsoft-managed host (`AddFoundryResponses`). Use for: after 0012 if the pilot wants Foundry to run the process.
- [Docs: Durable Extension](https://learn.microsoft.com/en-us/agent-framework/hosting/azure-functions)
  Azure Functions / BYO-compute durable agents. Use for: long-running pilot workloads.
- [Sample: .NET hosting tree](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/04-hosting)
  Self-host Responses, Foundry Hosted Agents, Durable Agents. Use for: comparing against `src/0012-hosting`.
- [NuGet: Microsoft.Agents.AI.Hosting](https://www.nuget.org/packages/Microsoft.Agents.AI.Hosting)
  `AddAIAgent` / session store. Use for: Lesson 0012 project reference (prerelease).
- [NuGet: Microsoft.Agents.AI.Hosting.OpenAI](https://www.nuget.org/packages/Microsoft.Agents.AI.Hosting.OpenAI)
  Responses / Chat Completions HTTP mapping. Use for: Lesson 0012 protocol package (prerelease).

## AG-UI (agent to user interface)

- [Docs: AG-UI integration](https://learn.microsoft.com/en-us/agent-framework/integrations/ag-ui/?pivots=programming-language-csharp)
  Protocol overview and `MapAGUIServer`. Use for: agents behind a web or mobile UI.
- [Docs: Frontend tools](https://learn.microsoft.com/en-us/agent-framework/integrations/ag-ui/frontend-tools?pivots=programming-language-csharp)
  Tools that run in the client, plus the untrusted-input warning. Use for: Lesson 0013.
- [AG-UI protocol: Tools](https://docs.ag-ui.com/concepts/tools)
  Tool-call events and `tool` messages. Use for: what goes over the wire.
- [Samples: .NET AG-UI Step01–05](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/AGUI)
  Backend tools, frontend tools, approval, shared state. Use for: follow-ons. Its README says frontend tools execute on the server; the docs and our run show the client.

## Security (prompt injection & related)

MAF does **not** auto-block prompt injection. Safety is **shared responsibility** (framework hooks + app policy).
Documented in Lesson 0006 knowledge section.

| Capability | C# today? | Role |
|---|---|---|
| **FIDES** (info-flow labels + tool policy) | ❌ Python only (experimental; .NET “coming soon”) | Deterministic: block privileged tools / public sinks when context is untrusted or too confidential; optional quarantined LLM |
| **Tool approval (HITL)** | ✅ (`ApprovalRequiredAIFunction` / `ToolApproval*`) | Containment: human gate before side effects (Lesson 0003) |
| **Middleware** (agent run, function call, `IChatClient`) | ✅ | You implement inspect/block/rewrite rules |
| **Agent Safety practices** | Guidance | No untrusted text in `system`; validate tool args; vet context/history providers; sanitize LLM output; secure sessions; resource limits |
| **Workflow graph** | ✅ | Controls step order only — not injection immunity; multi-agent edges can *amplify* injection |

- [Docs: Agent Safety](https://learn.microsoft.com/en-us/agent-framework/agents/safety)
  Trust boundaries and developer obligations. Use for: C# baseline until FIDES.
- [Docs: Agent Security with FIDES](https://learn.microsoft.com/en-us/agent-framework/agents/security)
  Deterministic label-based defense (Python). Use for: what “full” MAF security story looks like; track .NET port for stack recommendation.
- [Docs: Agent Middleware](https://learn.microsoft.com/en-us/agent-framework/agents/middleware/)
  Run / function / chat-client interception. Use for: custom injection filters and tool-arg validation on .NET.
- [Docs: Tool approval](https://learn.microsoft.com/en-us/agent-framework/agents/tools/tool-approval?pivots=programming-language-csharp)
  Human-in-the-loop before tool execution. Use for: production side-effect gates (Lesson 0003).
- [Samples: Python FIDES](https://github.com/microsoft/agent-framework/tree/main/python/samples/02-agents/security)
  Email injection + repo confidentiality examples. Use for: reading the threat model even if pilot stays C#.

**Team evaluation takeaway:** “We use MAF” ≠ protected from prompt injection. On .NET: tool approval + middleware + strict tool validation; treat multi-agent workflows as higher surface unless you validate between edges. Track FIDES for .NET.

## Gaps

- Group chat / magentic still need lessons if the pilot requires them.
- Lesson 0012 covers **local** self-host (Responses). Foundry Hosted Agents deploy, Durable Functions, and App Insights export are follow-ons.
- Lesson 0011 covers agent OTel locally; workflow-level `WithOpenTelemetry` / Foundry-native tracing is a follow-on.
- Real tool approval modes, timeouts, and domain API auth are out of scope for the fake-weather Step 2 sample — track for pilot evaluation.
- FIDES .NET availability — re-check before final stack recommendation.
