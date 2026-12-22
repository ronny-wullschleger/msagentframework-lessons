// Lesson 0010 — Agent Harness (batteries-included multi-step agent)
// Official: https://learn.microsoft.com/en-us/agent-framework/agents/harness
// Get-started: https://learn.microsoft.com/en-us/agent-framework/get-started/harness?pivots=programming-language-csharp
// Samples: https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/Harness
//
// Plain AIAgent (0001) = model + optional tools you wire yourself.
// HarnessAgent = opinionated pipeline around IChatClient:
//   function loop, todos, plan/execute modes, compaction hooks, tool approval, optional web search, etc.
//
// WEB SEARCH PITFALL:
// Default harness web search adds HostedWebSearchTool, which sends `web_search_options`.
// That only works on the **Responses API** client path.
// Chat Completions (GetChatClient(...).AsIChatClient()) returns HTTP 400 unknown_parameter: web_search_options.
// Fix: use GetProjectResponsesClient().AsIChatClient(deploymentName) when web search is enabled.
// Offline-friendly demos: DisableWebSearch = true and Chat Completions is fine.

#pragma warning disable MAAI001 // HarnessAgentOptions experimental
#pragma warning disable OPENAI001

using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("Set AZURE_OPENAI_ENDPOINT");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME")
    ?? "gpt-4o-mini";

// Toggle: true = live HostedWebSearchTool (needs Responses client). false = offline Chat Completions path.
const bool enableWebSearch = true;

var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeManagedIdentityCredential = true,
});

var projectClient = new AIProjectClient(new Uri(endpoint), credential);
var projectOpenAI = projectClient.GetProjectOpenAIClient();

// Harness is built from IChatClient (not projectClient.AsAIAgent)
IChatClient chatClient = enableWebSearch
    // Responses API — required for HostedWebSearchTool / web_search_options
    ? projectOpenAI.GetProjectResponsesClient().AsIChatClient(deploymentName)
    // Chat Completions — fine when DisableWebSearch = true
    : projectOpenAI.GetChatClient(deploymentName).AsIChatClient();

AIAgent agent = chatClient.AsHarnessAgent(new HarnessAgentOptions
{
    Name = "TripPlanner",
    Description = "Plans short multi-stop day trips; can use web search for current events.",
    DisableWebSearch = !enableWebSearch,
    DisableFileMemory = true,
    DisableFileAccess = true,
    DisableAgentSkillsProvider = true,
    DisableOpenTelemetry = true,
    // Compaction for long tool loops (optional):
    // MaxContextWindowTokens = 128_000,
    // MaxOutputTokens = 16_384,
    ChatOptions = new ChatOptions
    {
        Instructions =
            "You are a trip-planning assistant. Prefer short, practical plans. " +
            "When the user asks about events/exhibitions 'today', use web search if available and state the date. " +
            "For multi-step requests: use your built-in todo / planning tools when available, " +
            "then present a clear ordered itinerary (3–5 bullets). Keep total answer under ~180 words.",
    },
});

// Session holds harness state (history, todos, mode) across turns
AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine("=== Lesson 0010: Agent Harness ===");
Console.WriteLine(enableWebSearch
    ? "Web search ON (Responses API client).\n"
    : "Web search OFF (Chat Completions client).\n");

const string task =
    "Plan a one-day trip to Bern for someone who likes museums and coffee. " +
    "Break the day into 3–4 concrete stops in a sensible walking order. " +
    "Include what exhibitions or events are on today and name it exactly if you can check. Also add the most current opening times.";

Console.WriteLine($"User: {task}\n");
Console.WriteLine("--- Turn 1 (plan) ---");
Console.WriteLine(await agent.RunAsync(task, session));
Console.WriteLine();

const string followUp = "Tighten that into a half-day morning-only version.";
Console.WriteLine($"User: {followUp}\n");
Console.WriteLine("--- Turn 2 (same session) ---");
Console.WriteLine(await agent.RunAsync(followUp, session));
Console.WriteLine();

Console.WriteLine("Done.");
Console.WriteLine("If you saw HTTP 400 web_search_options before: that was Chat Completions + HostedWebSearchTool.");
Console.WriteLine("Use GetProjectResponsesClient().AsIChatClient(deployment) when web search is enabled.");
