// Lesson 0008 — Handoff orchestration (dynamic agent routing)
// Official: https://learn.microsoft.com/en-us/agent-framework/workflows/orchestrations/handoff
// Sample:   https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/03-workflows/Orchestration/Handoff
//
// 0006 = sequential pipeline (A → B → C, fixed order)
// 0007 = concurrent fan-out / fan-in (all at once, then merge)
// 0008 = handoff mesh (agent decides who owns the next turn)
//
// Multi-turn: ONE OpenStreamingAsync run. After each agent reply the console can take
// user input (agent may ask a follow-up).
//
// Routing: do NOT use EnableReturnToPrevious for this lesson.
// That API sticks the *next* user turn to the last specialist — so a new seed question
// or a topic change never re-enters triage and the wrong tutor answers.
// Instead: every user message starts at triage_agent; specialists hand off to triage
// when the user leaves their domain.
//
// IMPORTANT: AgentResponseUpdateEvent : WorkflowOutputEvent — do not break the stream on
// every WorkflowOutputEvent or you cut the turn after the first token.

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

const string HandoffOutOfDomain =
    "If the user asks about a different subject outside your domain, " +
    "immediately hand off to triage_agent — do not answer it yourself.";

// history_tutor deliberately asks back so you can practice user replies mid-conversation
AIAgent historyTutor = projectClient.AsAIAgent(
    model: deploymentName,
    name: "history_tutor",
    instructions:
        "You are the history specialist only. Explain historical events and context clearly. " +
        "Keep answers to 2-4 short sentences. " +
        "After your answer, ask one short follow-up (e.g. want more detail?). " +
        HandoffOutOfDomain);

AIAgent mathTutor = projectClient.AsAIAgent(
    model: deploymentName,
    name: "math_tutor",
    instructions:
        "You are the math specialist only. Explain reasoning briefly and give a clear answer. " +
        "Keep answers to 2-4 short sentences. " +
        "If the math question is incomplete, ask a clarifying question instead of guessing. " +
        HandoffOutOfDomain);

AIAgent triageAgent = projectClient.AsAIAgent(
    model: deploymentName,
    name: "triage_agent",
    instructions:
        """
        You are a router only — never answer math or history yourself. ALWAYS hand off.
        Route each NEW user message by its content (and recent context for short follow-ups):
        - Math (derivatives, integrals, equations, algebra, calculus, numbers/formulas) → math_tutor
        - History (wars, events, dates, historical figures) → history_tutor
        - Short follow-ups that continue the previous specialist's topic
          (e.g. "yes", "more detail", "that helped", "explain further") → the same domain specialist
        - If unclear, ask the user one brief clarifying question via handoff to the more likely specialist
        """);

// Every user turn enters at triage so seed questions and topic changes re-route correctly.
// (EnableReturnToPrevious would pin the next turn to the last specialist — wrong for new questions.)
var workflow = AgentWorkflowBuilder.CreateHandoffBuilderWith(triageAgent)
    .WithHandoffs(triageAgent, [mathTutor, historyTutor])
    .WithHandoffs([mathTutor, historyTutor], triageAgent)
    .Build();

// Seed questions (optional). After each agent turn you can answer follow-ups, then continue.
string[] demoQuestions =
[
    "What is the derivative of x^2?",
    "Tell me about World War 2 in two sentences.",
    "Can you help me with the integral of 2x?",
];

Console.WriteLine("=== Handoff workflow: triage → math | history ===");
Console.WriteLine("Every message goes through triage_agent first (correct tutor for new questions).");
Console.WriteLine("Interactive: when an agent asks you something, type a reply.");
Console.WriteLine("  blank line  → next seed question (or free-form if seeds are done)");
Console.WriteLine("  exit        → quit");
Console.WriteLine();

await using StreamingRun run = await InProcessExecution.OpenStreamingAsync(workflow);

var seeds = new Queue<string>(demoQuestions);

while (true)
{
    string? userText = await ReadNextUserInputAsync(seeds);
    if (userText is null)
        break;

    Console.WriteLine($"You: {userText}");

    if (!await run.TrySendMessageAsync(userText))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine("TrySendMessageAsync rejected the user message (run not ready).");
        Console.ResetColor();
        break;
    }

    // Agent executors process after TurnToken (same idea as 0006/0007)
    await run.TrySendMessageAsync(new TurnToken(emitEvents: true));

    bool sawText = await PrintAgentTurnAsync(run);

    Console.WriteLine();
    if (!sawText)
        Console.WriteLine("(no agent text this turn — triage may only have issued a handoff, or routing stalled)");
    Console.WriteLine();
}

Console.WriteLine("Done.");

/// <summary>
/// Prefer remaining seed questions; otherwise read from the console.
/// Returns null when the user exits or stdin ends.
/// </summary>
static async Task<string?> ReadNextUserInputAsync(Queue<string> seeds)
{
    // After an agent asks back, the user can reply before the next seed is consumed.
    if (seeds.Count > 0)
    {
        Console.WriteLine($"[next seed] {seeds.Peek()}");
        Console.Write("You (Enter = use seed, or type a reply / new question, 'exit' to quit): ");
    }
    else
    {
        Console.Write("You (type a question or reply, 'exit' to quit): ");
    }

    string? line = await Task.Run(Console.ReadLine);

    if (line is null)
        return null;

    line = line.Trim();
    if (line.Equals("exit", StringComparison.OrdinalIgnoreCase))
        return null;

    if (line.Length == 0)
    {
        if (seeds.Count == 0)
        {
            Console.WriteLine("(no more seed questions — type a free-form question or 'exit')");
            return await ReadNextUserInputAsync(seeds);
        }

        return seeds.Dequeue();
    }

    return line;
}

/// <summary>
/// Stream one agent turn until the run goes idle (agent answered without further handoff).
/// </summary>
static async Task<bool> PrintAgentTurnAsync(StreamingRun run)
{
    string? lastSpeaker = null;
    bool sawText = false;

    await foreach (WorkflowEvent evt in run.WatchStreamAsync())
    {
        switch (evt)
        {
            case AgentResponseUpdateEvent e:
            {
                var text = e.Update?.Text;
                if (string.IsNullOrEmpty(text))
                    break;

                sawText = true;
                var speaker = e.Update?.AuthorName;
                if (string.IsNullOrEmpty(speaker))
                    speaker = ShortId(e.ExecutorId);

                if (speaker != lastSpeaker)
                {
                    if (lastSpeaker is not null)
                        Console.WriteLine();
                    Console.Write($"{speaker}: ");
                    lastSpeaker = speaker;
                }

                Console.Write(text);
                break;
            }
            // Pure conversation snapshot only — AgentResponseUpdateEvent subclasses WorkflowOutputEvent
            case WorkflowOutputEvent output
                when output is not AgentResponseUpdateEvent
                     && output is not AgentResponseEvent
                     && output.Data is List<ChatMessage>:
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
            case WorkflowWarningEvent warning when warning.Data is string msg:
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(msg);
                Console.ResetColor();
                break;
        }
    }

    return sawText;
}

static string ShortId(string? id)
{
    if (string.IsNullOrEmpty(id)) return "agent";
    var slash = id.LastIndexOf('/');
    var name = slash >= 0 && slash < id.Length - 1 ? id[(slash + 1)..] : id;
    var under = name.LastIndexOf('_');
    if (under > 0 && name.Length - under - 1 is >= 20 and <= 40)
        return name[..under];
    return name;
}
