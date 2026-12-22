// Lesson 0002 — Add tools (function tools, no approval gate)
// Official: https://learn.microsoft.com/en-us/agent-framework/get-started/add-tools?pivots=programming-language-csharp
// Inspect tool calls via FunctionCallContent / FunctionResultContent on response.Messages

using System.ComponentModel;
using System.Text.Json;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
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

// A tool is a C# method + [Description] + AIFunctionFactory.Create
[Description("Get the weather for a given location.")]
static string GetWeather(
    [Description("The location to get the weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";

AIAgent agent = new AIProjectClient(new Uri(endpoint), credential)
    .AsAIAgent(
        model: deploymentName,
        instructions: "You are a helpful assistant. Use tools when they help answer the question.",
        tools: [AIFunctionFactory.Create(GetWeather)]);

// Full AgentResponse — includes tool call + result messages (not only final text)
var response = await agent.RunAsync("What is the weather like in Amsterdam?");

Console.WriteLine("=== Tool calls & results (from response.Messages / Contents) ===");
foreach (var message in response.Messages)
{
    foreach (var content in message.Contents)
    {
        switch (content)
        {
            case FunctionCallContent call:
                // Name + args live on FunctionCallContent — message.Text is empty here
                Console.WriteLine($"TOOL CALL  role={message.Role}  name={call.Name}");
                Console.WriteLine($"           callId={call.CallId}");
                Console.WriteLine($"           args={JsonSerializer.Serialize(call.Arguments)}");
                break;

            case FunctionResultContent result:
                Console.WriteLine($"TOOL RESULT role={message.Role}  callId={result.CallId}");
                Console.WriteLine($"           result={result.Result}");
                break;

            case TextContent text when !string.IsNullOrWhiteSpace(text.Text):
                Console.WriteLine($"TEXT        role={message.Role}  {text.Text}");
                break;
        }
    }
}

Console.WriteLine();
Console.WriteLine("=== Final answer (response.Text) ===");
Console.WriteLine(response.Text);
