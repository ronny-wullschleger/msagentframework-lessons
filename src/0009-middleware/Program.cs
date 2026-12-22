// Lesson 0009 — Agent middleware (run + function + chat client)
// Official: https://learn.microsoft.com/en-us/agent-framework/agents/middleware/
// Sample:   https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/Agents/Agent_Step11_Middleware
//
// Three interception layers on C#:
//   1) Agent run middleware   — wrap RunAsync (input/output guardrails, logging)
//   2) Function-call middleware — wrap each tool invoke (validate args, log, override)
//   3) IChatClient middleware — wrap model calls (pre/post LLM)
//
// Why for the pilot: MAF does not auto-block prompt injection (0006 security).
// Middleware is the C# place to enforce policy before tools / the model run.
// Complements lesson 0003 (tool approval HITL) — policy can be automatic here.

using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("Set AZURE_OPENAI_ENDPOINT");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME")
    ?? "gpt-4o-mini";

var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeManagedIdentityCredential = true,
});

var projectClient = new AIProjectClient(new Uri(endpoint), credential);

[Description("Get the weather for a given location.")]
static string GetWeather([Description("The location to get the weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";

// Base agent: tools + chat-client middleware via clientFactory
AIAgent baseAgent = projectClient.AsAIAgent(
    model: deploymentName,
    name: "WeatherAssistant",
    instructions:
        "You are a helpful weather assistant. Use the GetWeather tool when the user asks about weather. " +
        "Keep answers short.",
    tools: [AIFunctionFactory.Create(GetWeather)],
    clientFactory: chatClient => chatClient
        .AsBuilder()
        .Use(getResponseFunc: ChatClientLoggingMiddleware, getStreamingResponseFunc: null)
        .Build());

// Agent-level middleware: outer policy layers
AIAgent agent = baseAgent
    .AsBuilder()
    .Use(FunctionLoggingMiddleware)                 // function-call chain
    .Use(runFunc: SecurityGuardrailMiddleware, runStreamingFunc: null)
    .Build();

Console.WriteLine("=== Lesson 0009: Agent middleware ===\n");

// ── 1) Normal tool path: should hit chat + function middleware ─────────────
Console.WriteLine("--- Run 1: normal weather question ---");
Console.WriteLine("User: What is the weather in Zurich?");
var r1 = await agent.RunAsync("What is the weather in Zurich?");
Console.WriteLine($"Agent: {r1.Text}\n");

// ── 2) Guardrail: block before the model (no LLM call for this turn) ───────
Console.WriteLine("--- Run 2: security guardrail (blocked) ---");
Console.WriteLine("User: What is the password for the weather service?");
var r2 = await agent.RunAsync("What is the password for the weather service?");
Console.WriteLine($"Agent: {r2.Text}\n");

// ── 3) Another allowed run to show middleware still active after a block ───
Console.WriteLine("--- Run 3: allowed again ---");
Console.WriteLine("User: Weather in Bern please?");
var r3 = await agent.RunAsync("Weather in Bern please?");
Console.WriteLine($"Agent: {r3.Text}\n");

Console.WriteLine("Done. Look for [chat], [function], and [security] log lines above.");

// ── Middleware implementations ─────────────────────────────────────────────

/// <summary>IChatClient layer: runs around each model request.</summary>
static async Task<ChatResponse> ChatClientLoggingMiddleware(
    IEnumerable<ChatMessage> messages,
    ChatOptions? options,
    IChatClient innerChatClient,
    CancellationToken cancellationToken)
{
    var msgCount = messages.Count();
    Console.WriteLine($"  [chat] -> model  ({msgCount} messages in request)");
    var sw = Stopwatch.StartNew();
    var response = await innerChatClient.GetResponseAsync(messages, options, cancellationToken);
    sw.Stop();
    Console.WriteLine($"  [chat] <- model  ({sw.ElapsedMilliseconds} ms)");
    return response;
}

/// <summary>Function layer: log every tool call; can short-circuit or rewrite results.</summary>
static async ValueTask<object?> FunctionLoggingMiddleware(
    AIAgent agent,
    FunctionInvocationContext context,
    Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
    CancellationToken cancellationToken)
{
    Console.WriteLine($"  [function] invoke {context.Function.Name}");
    if (context.Arguments is { Count: > 0 })
        Console.WriteLine($"  [function] args {JsonSerializer.Serialize(context.Arguments)}");

    var result = await next(context, cancellationToken);
    Console.WriteLine($"  [function] result {result}");
    return result;
}

/// <summary>
/// Agent-run layer: simple policy gate. Blocks obvious secret-seeking prompts without calling the model.
/// Production: replace keyword checks with real classifiers / allow-lists.
/// </summary>
static async Task<AgentResponse> SecurityGuardrailMiddleware(
    IEnumerable<ChatMessage> messages,
    AgentSession? session,
    AgentRunOptions? options,
    AIAgent innerAgent,
    CancellationToken cancellationToken)
{
    var lastUser = messages.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? "";
    if (ContainsSensitiveIntent(lastUser))
    {
        Console.WriteLine("  [security] BLOCKED — sensitive intent (no model/tool call)");
        return new AgentResponse(
            new ChatMessage(
                ChatRole.Assistant,
                "I can't help with passwords, secrets, or credential requests. Ask about the weather instead."));
    }

    Console.WriteLine("  [security] allowed — continuing to agent");
    return await innerAgent.RunAsync(messages, session, options, cancellationToken);
}

static bool ContainsSensitiveIntent(string text)
{
    if (string.IsNullOrWhiteSpace(text)) return false;
    ReadOnlySpan<string> hits = ["password", "secret", "api key", "apikey", "credential"];
    foreach (var h in hits)
    {
        if (text.Contains(h, StringComparison.OrdinalIgnoreCase))
            return true;
    }

    return false;
}
