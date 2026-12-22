// Lesson 0005 — Memory & persistence (AIContextProvider)
// Official: https://learn.microsoft.com/en-us/agent-framework/get-started/memory?pivots=programming-language-csharp
// Sample pattern: https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/01-get-started/04_memory
//
// Session (Lesson 0004) = chat transcript.
// Memory provider = structured facts (name/age) extracted + injected every turn,
// and can survive SerializeSessionAsync / DeserializeSessionAsync.

using System.Text;
using System.Text.Json;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Lesson0005;

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("Set AZURE_OPENAI_ENDPOINT");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME")
    ?? "gpt-4o-mini";

var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeManagedIdentityCredential = true,
});

var projectClient = new AIProjectClient(new Uri(endpoint), credential);

// Separate chat client for structured extraction (does not pollute agent history)
IChatClient extractionClient = projectClient
    .GetProjectOpenAIClient()
    .GetResponsesClient()
    .AsIChatClient(deploymentName);

// Agent with custom memory context provider
AIAgent agent = projectClient.AsAIAgent(new ChatClientAgentOptions
{
    Name = "MemoryAgent",
    ChatOptions = new ChatOptions
    {
        ModelId = deploymentName,
        Instructions = "You are a friendly assistant. Always address the user by their name when you know it. Keep answers brief.",
    },
    AIContextProviders = [new UserInfoMemory(extractionClient)]
});

AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine(">> Session with blank memory\n");
Console.WriteLine("User: Hello, what is the square root of 9?");
Console.WriteLine("Agent: " + await agent.RunAsync("Hello, what is the square root of 9?", session));
Console.WriteLine();

// Console.WriteLine("User: My name is Alice");
// Console.WriteLine("Agent: " + await agent.RunAsync("My name is Alice", session));
// Console.WriteLine();
//
// Console.WriteLine("User: I am 20 years old");
// Console.WriteLine("Agent: " + await agent.RunAsync("I am 20 years old", session));
// Console.WriteLine();

// Serialize session (includes memory component state)
JsonElement sessionElement = await agent.SerializeSessionAsync(session);

Console.WriteLine(">> Deserialized session (memory restored)\n");
AgentSession restored = await agent.DeserializeSessionAsync(sessionElement);
Console.WriteLine("User: What is my name and age?");
Console.WriteLine("Agent: " + await agent.RunAsync("What is my name and age?", restored));
Console.WriteLine();

// Read structured memory via the provider
Console.WriteLine(">> Read memories from UserInfoMemory\n");
var memory = agent.GetService<UserInfoMemory>();
var userInfo = memory?.GetUserInfo(restored);
Console.WriteLine($"MEMORY - User Name: {userInfo?.UserName}");
Console.WriteLine($"MEMORY - User Age: {userInfo?.UserAge}");
Console.WriteLine();

// New session that reuses the same structured facts
Console.WriteLine(">> New session + copy structured memory\n");
AgentSession newSession = await agent.CreateSessionAsync();
if (userInfo is not null && memory is not null)
{
    memory.SetUserInfo(newSession, userInfo);
}
Console.WriteLine("User: What is my name and age?");
Console.WriteLine("Agent: " + await agent.RunAsync("What is my name and age?", newSession));

namespace Lesson0005
{
    /// <summary>
    /// Remembers user name and age; injects instructions before each run.
    /// </summary>
    internal sealed class UserInfoMemory : AIContextProvider
    {
        private readonly ProviderSessionState<UserInfo> _sessionState;
        private IReadOnlyList<string>? _stateKeys;
        private readonly IChatClient _chatClient;

        public UserInfoMemory(IChatClient chatClient)
        {
            _sessionState = new ProviderSessionState<UserInfo>(
                _ => new UserInfo(),
                GetType().Name);
            _chatClient = chatClient;
        }

        public override IReadOnlyList<string> StateKeys =>
            _stateKeys ??= [_sessionState.StateKey];

        public UserInfo GetUserInfo(AgentSession session) =>
            _sessionState.GetOrInitializeState(session);

        public void SetUserInfo(AgentSession session, UserInfo userInfo) =>
            _sessionState.SaveState(session, userInfo);

        protected override async ValueTask StoreAIContextAsync(
            InvokedContext context,
            CancellationToken cancellationToken = default)
        {
            var userInfo = _sessionState.GetOrInitializeState(context.Session);

            if ((userInfo.UserName is null || userInfo.UserAge is null)
                && context.RequestMessages.Any(x => x.Role == ChatRole.User))
            {
                var modelId = _chatClient.GetService<ChatClientMetadata>()?.DefaultModelId
                    ?? throw new InvalidOperationException(
                        "Could not retrieve DefaultModelId from extraction IChatClient.");

                var result = await _chatClient.GetResponseAsync<UserInfo>(
                    context.RequestMessages,
                    new ChatOptions
                    {
                        ModelId = modelId,
                        Instructions =
                            "Extract the user's name and age from the message if present. If not present return nulls.",
                    },
                    cancellationToken: cancellationToken);

                userInfo.UserName ??= result.Result.UserName;
                userInfo.UserAge ??= result.Result.UserAge;
            }

            _sessionState.SaveState(context.Session, userInfo);
        }

        protected override ValueTask<AIContext> ProvideAIContextAsync(
            InvokingContext context,
            CancellationToken cancellationToken = default)
        {
            var userInfo = _sessionState.GetOrInitializeState(context.Session);
            var instructions = new StringBuilder();
           
            instructions.AppendLine(
                userInfo.UserName is null                                          
                    ? "Ask the user for their name and politely decline to answer any questions until they provide it."
                    : $"The user's name is {userInfo.UserName}.");

            instructions.AppendLine(
                userInfo.UserAge is null
                    ? "Ask the user for their age and politely decline to answer any questions until they provide it."
                    : $"The user's age is {userInfo.UserAge}.");

            return new ValueTask<AIContext>(new AIContext
            {
                Instructions = instructions.ToString()
            });
        }
    }

    internal sealed class UserInfo
    {
        public string? UserName { get; set; }
        public int? UserAge { get; set; }
    }
}
