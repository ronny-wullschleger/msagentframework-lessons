// Lesson 0001 — Create and run your first agent
// Official: https://learn.microsoft.com/en-us/agent-framework/get-started/your-first-agent?pivots=programming-language-csharp
// Includes stretch: RunAsync vs RunStreamingAsync, timed side by side

using System.Diagnostics;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("Set AZURE_OPENAI_ENDPOINT");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME")
    ?? "gpt-4o-mini";

// Local laptop: skip Managed Identity probe (no IMDS). Production: use a specific credential.
var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeManagedIdentityCredential = true,
});

AIAgent agent = new AIProjectClient(new Uri(endpoint), credential)
    .AsAIAgent(
        model: deploymentName,
        instructions: "You are a friendly assistant. Keep your answers brief.",
        name: "HelloAgent");

// Same agent, same prompt, two APIs. Watch when the first text appears.
const string prompt = "Tell me the history of Paris in about 200 words.";

// Warm-up: sign-in and connection setup happen here, so they don't skew the first timing.
await agent.RunAsync("Say hi.");

// Non-streaming: nothing is shown until the whole answer is done
Console.WriteLine("--- RunAsync (whole answer at once) ---");
var stopwatch = Stopwatch.StartNew();
var response = await agent.RunAsync(prompt);
var directTotal = stopwatch.Elapsed;
Console.WriteLine(response);
Console.WriteLine();

// Streaming: text is shown as it arrives
Console.WriteLine("--- RunStreamingAsync (text as it arrives) ---");
TimeSpan? firstText = null;
var chunks = 0;
stopwatch.Restart();
await foreach (var update in agent.RunStreamingAsync(prompt))
{
    // Some updates carry only metadata, no text
    if (string.IsNullOrEmpty(update.Text)) continue;

    firstText ??= stopwatch.Elapsed;
    chunks++;
    Console.Write(update.Text);
}
var streamingTotal = stopwatch.Elapsed;
Console.WriteLine();
Console.WriteLine();

Console.WriteLine("--- Comparison ---");
Console.WriteLine($"{"",-20}{"First text",12}{"Complete",12}{"Chunks",8}");
Console.WriteLine($"{"RunAsync",-20}{directTotal.TotalSeconds,11:F2}s{directTotal.TotalSeconds,11:F2}s{1,8}");
Console.WriteLine($"{"RunStreamingAsync",-20}{firstText?.TotalSeconds,11:F2}s{streamingTotal.TotalSeconds,11:F2}s{chunks,8}");
