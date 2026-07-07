using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// Stdio transport talks JSON-RPC over stdout — logs MUST go to stderr or they corrupt the protocol.
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly()      // finds every [McpServerToolType] class in this assembly
    .WithResourcesFromAssembly()  // ... and [McpServerResourceType]
    .WithPromptsFromAssembly();   // ... and [McpServerPromptType]

await builder.Build().RunAsync();
