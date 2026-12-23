// Lesson 0013 — Frontend tools over AG-UI: CLIENT
// Official sample: https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/AGUI/Step03_FrontendTools
// Start the server first. This process has no Azure credentials and no model access.

using System.ComponentModel;
using AGUI.Client;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

var serverUrl = Environment.GetEnvironmentVariable("AGUI_SERVER_URL") ?? "http://localhost:5290";

// FRONTEND tool: declared here, runs here. The server only ever sees name + description + schema.
[Description("Get the user's current location from GPS.")]
static string GetUserLocation()
{
    Console.WriteLine($"\n[CLIENT pid {Environment.ProcessId}] running get_user_location()");
    return "Amsterdam, Netherlands (52.37°N, 4.90°E)"; // fake GPS
}

using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

AIAgent agent = new AGUIChatClient(new(httpClient, serverUrl))
    .AsAIAgent(
        name: "agui-client",
        tools: [AIFunctionFactory.Create(GetUserLocation, name: "get_user_location")]);

AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine($"Client pid {Environment.ProcessId} -> {serverUrl}");

while (true)
{
    Console.Write("\nUser (empty line to exit): ");
    var message = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(message)) break;

    try
    {
        await foreach (var update in agent.RunStreamingAsync(message, session))
        {
            foreach (var content in update.Contents)
            {
                switch (content)
                {
                    case TextContent text:
                        Console.Write(text.Text);
                        break;
                    case FunctionCallContent call:
                        Console.WriteLine($"\n[tool call]   {call.Name}");
                        break;
                    case FunctionResultContent result:
                        Console.WriteLine($"[tool result] {result.Result}");
                        break;
                    case ErrorContent error:
                        Console.WriteLine($"\n[error] {error.Message}");
                        break;
                }
            }
        }
        Console.WriteLine();
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"\nCannot reach the server: {ex.Message}\nIs it running at {serverUrl}?");
    }
}
