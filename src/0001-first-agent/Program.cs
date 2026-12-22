// Lesson 0001 — Create and run your first agent
// Official: https://learn.microsoft.com/en-us/agent-framework/get-started/your-first-agent?pivots=programming-language-csharp
// Includes stretch: RunStreamingAsync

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

// Non-streaming: one full response when the model is done
Console.WriteLine("--- RunAsync (whole answer at once) ---");
Console.WriteLine(await agent.RunAsync("What is the largest city in France?"));
Console.WriteLine();

// Streaming: tokens as they arrive (same agent, different API)
Console.WriteLine("--- RunStreamingAsync (tokens as they arrive) ---");
await foreach (var update in agent.RunStreamingAsync("Tell me a one-sentence fun fact about Paris."))
{
    Console.Write(update);
}
Console.WriteLine();
