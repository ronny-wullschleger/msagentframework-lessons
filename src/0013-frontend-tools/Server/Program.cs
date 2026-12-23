// Lesson 0013 — Frontend tools over AG-UI: SERVER
// Official sample: https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/AGUI/Step03_FrontendTools
// Docs: https://learn.microsoft.com/en-us/agent-framework/integrations/ag-ui/frontend-tools?pivots=programming-language-csharp
//
// Additions to the official sample: a backend tool (GetWeather) for contrast, and a request log.
// Local only: this endpoint has no authentication.

using System.ComponentModel;
using System.Text.Json;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAGUIServer();
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning); // keep the request log readable

var endpoint = builder.Configuration["AZURE_OPENAI_ENDPOINT"]
    ?? throw new InvalidOperationException("Set AZURE_OPENAI_ENDPOINT");
var deploymentName = builder.Configuration["AZURE_OPENAI_DEPLOYMENT_NAME"]
    ?? "gpt-4o-mini";

// Local laptop: skip Managed Identity probe (no IMDS). Production: use a specific credential.
var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeManagedIdentityCredential = true,
});

// BACKEND tool: declared here, runs here.
[Description("Get the weather for a given location.")]
static string GetWeather([Description("The city to get the weather for.")] string location)
{
    Console.WriteLine($"[SERVER pid {Environment.ProcessId}] running get_weather({location})");
    return $"The weather in {location} is cloudy with a high of 15°C.";
}

AIAgent agent = new AIProjectClient(new Uri(endpoint), credential)
    .GetProjectOpenAIClient()
    .GetProjectResponsesClient()
    .AsIChatClient(deploymentName)
    .AsAIAgent(
        name: "AGUIAssistant",
        instructions: "You are a helpful assistant. Use tools when they help. Keep answers brief.",
        tools: [AIFunctionFactory.Create(GetWeather, name: "get_weather")]);

var app = builder.Build();

// Teaching aid: show which tools and messages the client sent in each request.
app.Use(async (context, next) =>
{
    if (HttpMethods.IsPost(context.Request.Method))
    {
        context.Request.EnableBuffering();
        using var body = await JsonDocument.ParseAsync(context.Request.Body);
        context.Request.Body.Position = 0;

        Console.WriteLine($"\n[SERVER pid {Environment.ProcessId}] POST received");
        Console.WriteLine($"   client tools: {Join(body, "tools", "name")}");
        Console.WriteLine($"   messages:     {Join(body, "messages", "role")}");
    }

    await next();
});

// No frontend tool is registered here: clients declare them in each request.
app.MapAGUIServer("/", agent);

app.Run();

static string Join(JsonDocument body, string array, string property) =>
    body.RootElement.TryGetProperty(array, out var items) && items.ValueKind == JsonValueKind.Array
        ? string.Join(", ", items.EnumerateArray().Select(i => i.GetProperty(property).GetString()))
        : "(none)";
