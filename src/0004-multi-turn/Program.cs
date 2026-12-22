// Lesson 0004 — Multi-turn conversations (AgentSession)
// Official: https://learn.microsoft.com/en-us/agent-framework/get-started/multi-turn?pivots=programming-language-csharp
// Same session remembers; a fresh session does not share history.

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
        name: "ConversationAgent");

// ── Same session: history is preserved across RunAsync calls ──────────────
Console.WriteLine("=== Multi-turn (SAME session) ===");
AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine("User: My name is Alice and I love hiking.");
Console.WriteLine("Agent: " + await agent.RunAsync("My name is Alice and I love hiking.", session));
Console.WriteLine();

Console.WriteLine("User: What do you remember about me?");
Console.WriteLine("Agent: " + await agent.RunAsync("What do you remember about me?", session));
Console.WriteLine();

// ── New session: no access to the previous conversation ───────────────────
Console.WriteLine("=== Fresh session (NO shared history) ===");
AgentSession fresh = await agent.CreateSessionAsync();

Console.WriteLine("User: What do you remember about me?");
Console.WriteLine("Agent: " + await agent.RunAsync("What do you remember about me?", fresh));
