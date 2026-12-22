// Lesson 0006 — Workflows (sequential agents)
// Official: https://learn.microsoft.com/en-us/agent-framework/workflows/agents-in-workflows?pivots=programming-language-csharp
// Sample:   https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/03-workflows/_StartHere/02_AgentsInWorkflows
//
// Agent  = LLM-driven, open path (tools, planning).
// Workflow = explicit graph of steps (executors + edges). Agents can be executors.
//
// Pipeline: French → Spanish → English (round-trip translation of "Hello World!")

using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("Set AZURE_OPENAI_ENDPOINT");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME")
    ?? "gpt-4o-mini";

// Local laptop: skip Managed Identity probe (no IMDS). Production: use a specific credential.
var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeManagedIdentityCredential = true,
});

var projectClient = new AIProjectClient(new Uri(endpoint), credential);

AIAgent frenchAgent = GetTranslationAgent("French", projectClient, deploymentName);
AIAgent spanishAgent = GetTranslationAgent("Spanish", projectClient, deploymentName);
AIAgent englishAgent = GetTranslationAgent("English", projectClient, deploymentName);

// Explicit sequential graph: output of each agent becomes input of the next
var workflow = new WorkflowBuilder(frenchAgent)
    .AddEdge(frenchAgent, spanishAgent)
    .AddEdge(spanishAgent, englishAgent)
    .Build();

Console.WriteLine("=== Sequential workflow: French → Spanish → English ===");
Console.WriteLine("Input: Hello World!\n");

await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
    workflow,
    new ChatMessage(ChatRole.User, Console.ReadLine()));

// Agents wrapped as executors cache messages and only process after a TurnToken
await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

string? lastExecutorId = null;
await foreach (WorkflowEvent evt in run.WatchStreamAsync())
{
    switch (evt)
    {
        case AgentResponseUpdateEvent agentUpdate:
            // Prefer Update.Text (token stream); skip empty / non-text chunks
            var text = agentUpdate.Update?.Text;
            if (string.IsNullOrEmpty(text))
                break;

            // Print executor id once per agent so the chain is easy to read
            if (agentUpdate.ExecutorId != lastExecutorId)
            {
                if (lastExecutorId is not null)
                    Console.WriteLine();
                Console.Write($"{ShortId(agentUpdate.ExecutorId)}: ");
                lastExecutorId = agentUpdate.ExecutorId;
            }

            Console.Write(text);
            break;
        case WorkflowErrorEvent workflowError:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine(workflowError.Exception?.ToString() ?? "Unknown workflow error.");
            Console.ResetColor();
            break;
        case ExecutorFailedEvent executorFailed:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine(
                $"Executor '{executorFailed.ExecutorId}' failed: {executorFailed.Data?.ToString() ?? "unknown"}");
            Console.ResetColor();
            break;
    }
}

if (lastExecutorId is not null)
    Console.WriteLine();

// Executor ids look like "FrenchTranslator_<guid>" — show the name part only
static string ShortId(string executorId)
{
    var underscore = executorId.IndexOf('_');
    return underscore > 0 ? executorId[..underscore] : executorId;
}

static ChatClientAgent GetTranslationAgent(string targetLanguage, AIProjectClient client, string model) =>
    client.AsAIAgent(
        model: model,
        instructions: $"You are a translation assistant that translates the provided text to {targetLanguage}. Return only the translation.",
        name: $"{targetLanguage}Translator");
