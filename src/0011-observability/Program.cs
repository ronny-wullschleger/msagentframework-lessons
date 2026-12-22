// Lesson 0011 — Observability with OpenTelemetry
// Official: https://learn.microsoft.com/en-us/agent-framework/agents/observability
// Sample:   https://github.com/microsoft/agent-framework/tree/main/dotnet/samples/02-agents/AgentOpenTelemetry
//
// What this proves:
//   1) MAF emits GenAI semantic-convention spans (invoke_agent / chat / execute_tool)
//   2) Console exporter → live telemetry in your terminal (no Azure required)
//   3) Optional OTLP → Aspire Dashboard / Jaeger at OTEL_EXPORTER_OTLP_ENDPOINT
//
// Two instrumentation layers (can duplicate sensitive attrs if both enabled):
//   - IChatClient.UseOpenTelemetry(...)  → model call spans
//   - AIAgent.UseOpenTelemetry(...)      → agent invoke + tool spans

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

const string SourceName = "Lesson0011.Observability";
const string ServiceName = "maf-lesson-0011";

// ── 1) OpenTelemetry providers (console always; OTLP when endpoint set) ────
var otlpEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT");
var enableOtlp = !string.IsNullOrWhiteSpace(otlpEndpoint)
    && !string.Equals(Environment.GetEnvironmentVariable("OTEL_DISABLE_OTLP"), "1", StringComparison.OrdinalIgnoreCase);

var resourceBuilder = ResourceBuilder.CreateDefault()
    .AddService(serviceName: ServiceName, serviceVersion: "1.0.0");

var tracerBuilder = Sdk.CreateTracerProviderBuilder()
    .SetResourceBuilder(resourceBuilder)
    // Must match sourceName passed to UseOpenTelemetry
    .AddSource(SourceName)
    // Default MAF/MEAI source if you omit sourceName on UseOpenTelemetry
    .AddSource("Experimental.Microsoft.Agents.AI")
    .AddHttpClientInstrumentation()
    .AddConsoleExporter();

if (enableOtlp)
    tracerBuilder.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint!));

using var tracerProvider = tracerBuilder.Build();

var meterBuilder = Sdk.CreateMeterProviderBuilder()
    .SetResourceBuilder(resourceBuilder)
    .AddMeter(SourceName)
    .AddConsoleExporter();

if (enableOtlp)
    meterBuilder.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint!));

using var meterProvider = meterBuilder.Build();

using var activitySource = new ActivitySource(SourceName);
using var meter = new Meter(SourceName);
var interactionCounter = meter.CreateCounter<int>(
    "lesson.agent_interactions",
    description: "Agent interactions in this lesson run");
var responseHistogram = meter.CreateHistogram<double>(
    "lesson.agent_response_seconds",
    unit: "s",
    description: "Wall-clock agent response time");

// Structured logs → OpenTelemetry (console logger for app messages)
using var loggerFactory = LoggerFactory.Create(b =>
{
    b.SetMinimumLevel(LogLevel.Information);
    b.AddConsole();
    b.AddOpenTelemetry(o =>
    {
        o.SetResourceBuilder(resourceBuilder);
        o.IncludeFormattedMessage = true;
        o.IncludeScopes = true;
        // Logs to console via OTel processor is optional; app uses AddConsole above.
    });
});
var log = loggerFactory.CreateLogger("Lesson0011");

// ── 2) Foundry / Azure OpenAI agent with OTel on client + agent ────────────
var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("Set AZURE_OPENAI_ENDPOINT");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME")
    ?? "gpt-4o-mini";

var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeManagedIdentityCredential = true,
});

var projectClient = new AIProjectClient(new Uri(endpoint), credential);

[Description("Get the weather for a given location.")]
static string GetWeather([Description("The city or place to get weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";

// Sensitive data = prompts, responses, tool args/results on spans.
// Keep true only for local demos — never in production.
const bool enableSensitiveData = true;

AIAgent agent = projectClient.AsAIAgent(
        model: deploymentName,
        name: "WeatherObserver",
        instructions:
            "You are a concise weather assistant. " +
            "When the user asks about weather, call GetWeather. " +
            "Answers under 40 words.",
        tools: [AIFunctionFactory.Create(GetWeather)],
        clientFactory: chatClient => chatClient
            .AsBuilder()
            // Function loop must be on the client pipeline so tool spans nest under chat
            .UseFunctionInvocation()
            .UseOpenTelemetry(
                sourceName: SourceName,
                configure: cfg => cfg.EnableSensitiveData = enableSensitiveData)
            .Build())
    .AsBuilder()
    .UseOpenTelemetry(
        sourceName: SourceName,
        configure: cfg => cfg.EnableSensitiveData = enableSensitiveData)
    .Build();

// ── 3) Run scenarios under a parent trace so console output is correlatable ─
Console.WriteLine("=== Lesson 0011: Observability (OpenTelemetry) ===");
Console.WriteLine($"Service: {ServiceName}");
Console.WriteLine($"OTel source: {SourceName}");
Console.WriteLine($"Sensitive data on spans: {enableSensitiveData}");
Console.WriteLine(enableOtlp
    ? $"OTLP export: ON → {otlpEndpoint} (Aspire/Jaeger if listening)"
    : "OTLP export: OFF (console only). Set OTEL_EXPORTER_OTLP_ENDPOINT to enable.");
Console.WriteLine("Watch for Activity spans below after each agent run.\n");

using (var sessionActivity = activitySource.StartActivity("Lesson run", ActivityKind.Internal))
{
    sessionActivity?
        .SetTag("lesson.id", "0011")
        .SetTag("agent.name", agent.Name)
        .SetTag("gen_ai.agent.name", agent.Name);

    var traceId = sessionActivity?.TraceId.ToString() ?? "(no activity — is the listener registered?)";
    Console.WriteLine($"Parent TraceId: {traceId}\n");
    log.LogInformation("Lesson run started. TraceId={TraceId}", traceId);

    AgentSession session = await agent.CreateSessionAsync();

    await RunTurnAsync(
        agent,
        session,
        activitySource,
        interactionCounter,
        responseHistogram,
        log,
        turn: 1,
        user: "What is the weather in Zurich?");

    await RunTurnAsync(
        agent,
        session,
        activitySource,
        interactionCounter,
        responseHistogram,
        log,
        turn: 2,
        user: "And in Bern?");

    sessionActivity?.SetTag("lesson.turns", 2);
}

// Force flush so console exporters print everything before process exit
tracerProvider.ForceFlush(5000);
meterProvider.ForceFlush(5000);

Console.WriteLine("\n=== What to prove ===");
Console.WriteLine("1. Console showed Activity spans (invoke_agent / chat / tool / HTTP).");
Console.WriteLine("2. Same TraceId links parent 'Lesson run' to child agent spans.");
Console.WriteLine("3. Tool path: GetWeather should appear as an execute_tool (or function) span.");
Console.WriteLine("4. (Stretch) docker Aspire Dashboard on :18888 with OTLP :4317 — open Traces.");
Console.WriteLine("Done.");

static async Task RunTurnAsync(
    AIAgent agent,
    AgentSession session,
    ActivitySource activitySource,
    Counter<int> interactionCounter,
    Histogram<double> responseHistogram,
    ILogger log,
    int turn,
    string user)
{
    using var turnActivity = activitySource.StartActivity($"Turn {turn}", ActivityKind.Internal);
    turnActivity?
        .SetTag("turn", turn)
        .SetTag("user.input", user);

    Console.WriteLine($"--- Turn {turn} ---");
    Console.WriteLine($"User: {user}");

    var sw = Stopwatch.StartNew();
    try
    {
        var response = await agent.RunAsync(user, session);
        sw.Stop();

        Console.WriteLine($"Agent: {response.Text}");
        Console.WriteLine($"(wall {sw.Elapsed.TotalSeconds:F2}s, span TraceId={turnActivity?.TraceId})\n");

        interactionCounter.Add(1, new KeyValuePair<string, object?>("status", "success"));
        responseHistogram.Record(sw.Elapsed.TotalSeconds, new KeyValuePair<string, object?>("status", "success"));
        turnActivity?.SetTag("response.success", true);
        log.LogInformation("Turn {Turn} ok in {Seconds:F2}s", turn, sw.Elapsed.TotalSeconds);
    }
    catch (Exception ex)
    {
        sw.Stop();
        interactionCounter.Add(1, new KeyValuePair<string, object?>("status", "error"));
        responseHistogram.Record(sw.Elapsed.TotalSeconds, new KeyValuePair<string, object?>("status", "error"));
        turnActivity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        turnActivity?.SetTag("response.success", false);
        log.LogError(ex, "Turn {Turn} failed", turn);
        throw;
    }
}
