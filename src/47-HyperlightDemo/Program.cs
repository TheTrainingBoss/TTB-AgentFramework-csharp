using HyperlightAgentDemo;

// Usage:
//   dotnet run                -> part 1 (sandbox tour) + part 2 (agent)
//   dotnet run -- sandbox     -> part 1 only, no LLM needed
//   dotnet run -- agent       -> part 2 only
//   dotnet run -- chat        -> part 2, then an interactive chat loop

var mode = args.FirstOrDefault()?.ToLowerInvariant() ?? "all";
var dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");

if (mode is "all" or "sandbox")
{
    Ui.Banner("Part 1 · The Hyperlight sandbox on its own (no LLM)");
    await SandboxTour.RunAsync(dataDirectory);
}

if (mode is "all" or "agent" or "chat")
{
    Ui.Banner("Part 2 · An Agent Framework agent that writes and runs its own code");
    await AgentDemo.RunAsync(dataDirectory, interactive: mode == "chat");
}
