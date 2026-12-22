// Lesson 0003 — Tool approval (human-in-the-loop)
// Official: https://learn.microsoft.com/en-us/agent-framework/agents/tools/tool-approval?pivots=programming-language-csharp
//
// Note: Learn docs may still say FunctionApprovalRequestContent.
// Microsoft.Extensions.AI 10.x uses ToolApprovalRequestContent / ToolApprovalResponseContent.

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

[Description("Get the weather for a given location.")]
static string GetWeather(
    [Description("The location to get the weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";

// 1) Normal tool  2) Wrap so runtime pauses for human approval before invoke
AIFunction weatherFunction = AIFunctionFactory.Create(GetWeather);
AIFunction approvalRequiredWeather = new ApprovalRequiredAIFunction(weatherFunction);

AIAgent agent = new AIProjectClient(new Uri(endpoint), credential)
    .AsAIAgent(
        model: deploymentName,
        instructions: "You are a helpful assistant. Use tools when they help answer the question.",
        tools: [approvalRequiredWeather]);

// Session is required: approval is multi-turn (request → your decision → continue)
AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine("User: What is the weather like in Amsterdam?");
Console.WriteLine();

AgentResponse response = await agent.RunAsync(
    "What is the weather like in Amsterdam?",
    session);

// Keep running until there are no more pending approvals (docs pattern)
while (true)
{
    var approvalRequests = response.Messages
        .SelectMany(m => m.Contents)
        .OfType<ToolApprovalRequestContent>()
        .ToList();

    DumpMessages(response);

    if (approvalRequests.Count == 0)
    {
        Console.WriteLine("=== Final answer ===");
        Console.WriteLine(response.Text);
        break;
    }

    Console.WriteLine("=== Approval required (human-in-the-loop) ===");
    var approvalContents = new List<AIContent>();

    foreach (var request in approvalRequests)
    {
        var toolCall = request.ToolCall;
        Console.WriteLine($"RequestId : {request.RequestId}");
        Console.WriteLine($"CallId    : {toolCall.CallId}");

        if (toolCall is FunctionCallContent functionCall)
        {
            Console.WriteLine($"Tool      : {functionCall.Name}");
            Console.WriteLine($"Args      : {JsonSerializer.Serialize(functionCall.Arguments)}");
        }
        else
        {
            Console.WriteLine($"ToolCall  : {toolCall.GetType().Name}");
        }

        Console.Write("Approve this tool call? [y/N]: ");
        var answer = (Console.ReadLine() ?? "").Trim();
        var approved = answer.Equals("y", StringComparison.OrdinalIgnoreCase)
                    || answer.Equals("yes", StringComparison.OrdinalIgnoreCase);

        // true = run the tool; false = reject (agent continues without that result)
        approvalContents.Add(request.CreateResponse(approved));
        Console.WriteLine(approved ? "→ approved" : "→ rejected");
        Console.WriteLine();
    }

    // Send approval(s) back on the SAME session
    var approvalMessage = new ChatMessage(ChatRole.User, approvalContents);
    response = await agent.RunAsync(approvalMessage, session);
}

static void DumpMessages(AgentResponse response)
{
    Console.WriteLine("=== Response contents ===");
    foreach (var message in response.Messages)
    {
        foreach (var content in message.Contents)
        {
            switch (content)
            {
                case ToolApprovalRequestContent approval:
                    var desc = approval.ToolCall is FunctionCallContent fc
                        ? $"{fc.Name} args={JsonSerializer.Serialize(fc.Arguments)}"
                        : approval.ToolCall.GetType().Name;
                    Console.WriteLine($"APPROVAL REQUEST  {desc}");
                    break;

                case FunctionCallContent call:
                    Console.WriteLine(
                        $"FUNCTION CALL     tool={call.Name} " +
                        $"args={JsonSerializer.Serialize(call.Arguments)}");
                    break;

                case FunctionResultContent result:
                    Console.WriteLine($"FUNCTION RESULT   result={result.Result}");
                    break;

                case TextContent text when !string.IsNullOrWhiteSpace(text.Text):
                    Console.WriteLine($"TEXT              role={message.Role}  {text.Text}");
                    break;

                default:
                    Console.WriteLine($"OTHER             {content.GetType().Name}");
                    break;
            }
        }
    }

    Console.WriteLine();
}
