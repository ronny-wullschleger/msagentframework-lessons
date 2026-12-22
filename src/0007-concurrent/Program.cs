// Lesson 0007 — Concurrent workflows (fan-out / fan-in)
// Official: https://learn.microsoft.com/en-us/agent-framework/workflows/orchestrations/concurrent
// Sample:   https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/03-workflows/Concurrent/Concurrent
//
// 0006 = sequential (A → B → C)
// 0007 = concurrent: same input → many agents in parallel → aggregate
//
// Graph: StartExecutor ──fan-out──► Physicist ──┐
//                              └─► Chemist  ──┴─fan-in─► Aggregator → output

using System.Text;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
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

// Bind agents as executors; do not forward the raw user message past the agent
var physicist = projectClient
    .AsAIAgent(
        model: deploymentName,
        name: "Physicist",
        instructions: "You are an expert in physics. Answer in 2-3 short sentences from a physics perspective only.")
    .BindAsExecutor(new AIAgentHostOptions { ForwardIncomingMessages = false });

var chemist = projectClient
    .AsAIAgent(
        model: deploymentName,
        name: "Chemist",
        instructions: "You are an expert in chemistry. Answer in 2-3 short sentences from a chemistry perspective only.")
    .BindAsExecutor(new AIAgentHostOptions { ForwardIncomingMessages = false });

var startExecutor = new ConcurrentStartExecutor();
var aggregationExecutor = new ConcurrentAggregationExecutor();

var workflow = new WorkflowBuilder(startExecutor)
    .AddFanOutEdge(startExecutor, [physicist, chemist])
    .AddFanInBarrierEdge([physicist, chemist], aggregationExecutor)
    .WithOutputFrom(aggregationExecutor)
    .Build();

const string question = "What is temperature?";
Console.WriteLine("=== Concurrent workflow: Physicist || Chemist → aggregate ===");
Console.WriteLine($"Input: {question}\n");

await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, question);

// Note: AgentResponseUpdateEvent tokens from parallel agents interleave — we print the final fan-in only.
await foreach (WorkflowEvent evt in run.WatchStreamAsync())
{
    switch (evt)
    {
        case WorkflowOutputEvent output when output is not AgentResponseUpdateEvent:
            Console.WriteLine("--- Combined result (fan-in) ---");
            Console.WriteLine(output.Data);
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

/// <summary>
/// Broadcasts the user string as a chat message + TurnToken so agent-executors start in parallel.
/// </summary>
[SendsMessage(typeof(ChatMessage))]
[SendsMessage(typeof(TurnToken))]
internal sealed partial class ConcurrentStartExecutor() : Executor("ConcurrentStartExecutor")
{
    [MessageHandler]
    public async ValueTask HandleAsync(string message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        // Fan-out: both agents receive the same message (queued until TurnToken)
        await context.SendMessageAsync(new ChatMessage(ChatRole.User, message), cancellationToken: cancellationToken);
        // Kick off processing on all agent executors
        await context.SendMessageAsync(new TurnToken(emitEvents: true), cancellationToken: cancellationToken);
    }
}

/// <summary>
/// Fan-in barrier target: collects assistant messages from all parallel agents, then yields one string.
/// </summary>
[YieldsOutput(typeof(string))]
internal sealed partial class ConcurrentAggregationExecutor() : Executor<List<ChatMessage>>("ConcurrentAggregationExecutor")
{
    private readonly List<ChatMessage> _messages = [];

    public override ValueTask HandleAsync(
        List<ChatMessage> message,
        IWorkflowContext context,
        CancellationToken cancellationToken = default)
    {
        _messages.AddRange(message);
        return default;
    }

    protected override ValueTask OnMessageDeliveryFinishedAsync(
        IWorkflowContext context,
        CancellationToken cancellationToken = default)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Perspectives:");
        sb.AppendLine();

        foreach (var m in _messages.Where(m => !string.IsNullOrWhiteSpace(m.Text)))
        {
            var who = string.IsNullOrEmpty(m.AuthorName) ? "Agent" : m.AuthorName!;
            sb.AppendLine($"## {who}");
            sb.AppendLine(m.Text!.Trim());
            sb.AppendLine();
        }

        _messages.Clear();
        return context.YieldOutputAsync(sb.ToString(), cancellationToken);
    }
}
