// Lesson 0012 — Host your agent (ASP.NET Core + OpenAI Responses)
// Official:  https://learn.microsoft.com/en-us/agent-framework/get-started/hosting
// Self-host: https://learn.microsoft.com/en-us/agent-framework/hosting/self-hosting/
// Protocol:  https://learn.microsoft.com/en-us/agent-framework/hosting/self-hosting/openai-endpoints
//
// Hosting model (who runs the process) is independent of protocol (how clients talk).
// This lesson is self-hosting: your ASP.NET Core app owns the HTTP surface.
// Foundry Hosted Agents (AddFoundryResponses / MapFoundryResponses) is the
// Microsoft-managed alternative — not deployed here.

using System.ComponentModel;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

var endpoint = builder.Configuration["AZURE_OPENAI_ENDPOINT"]
    ?? throw new InvalidOperationException("Set AZURE_OPENAI_ENDPOINT");
var deploymentName = builder.Configuration["AZURE_OPENAI_DEPLOYMENT_NAME"]
    ?? "gpt-4o-mini";

// Local laptop: skip Managed Identity probe (no IMDS). Production: use a specific credential.
var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeManagedIdentityCredential = true,
});

IChatClient chatClient = new AIProjectClient(new Uri(endpoint), credential)
    .GetProjectOpenAIClient()
    .GetProjectResponsesClient()
    .AsIChatClient(deploymentName);

builder.Services.AddSingleton(chatClient);

builder.AddOpenAIResponses();
builder.AddOpenAIConversations();

[Description("Get the weather for a given location.")]
static string GetWeather([Description("The city or place to get weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";

// Register a named agent in DI. Factory keeps tools on the agent (same pattern as 0002).
// withIsolation: false is local-only — no authenticated caller to partition sessions.
var weatherAgent = builder.AddAIAgent(
        "weather",
        (sp, key) =>
        {
            var client = sp.GetRequiredService<IChatClient>();
            return client.AsAIAgent(
                name: key,
                instructions:
                    "You are a concise weather assistant. " +
                    "When the user asks about weather, call GetWeather. " +
                    "Answers under 40 words.",
                description: "Local hosted weather agent.",
                tools: [AIFunctionFactory.Create(GetWeather)]);
        })
    .WithInMemorySessionStore(withIsolation: false);

var app = builder.Build();

app.MapGet("/", () => Results.Text(
    """
    Lesson 0012 — hosted weather agent
    GET  /health
    POST /weather/v1/responses   (OpenAI Responses protocol)
    POST /v1/conversations
    """,
    "text/plain"));

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    agent = "weather",
    responses = "/weather/v1/responses",
}));

app.MapOpenAIResponses(weatherAgent);
app.MapOpenAIConversations();

app.Run();
