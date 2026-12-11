using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hyperlight;
using Microsoft.Extensions.AI;

namespace HyperlightAgentDemo;

/// <summary>
/// Part 2 - a real agent. HyperlightCodeActProvider gives the agent an
/// execute_code tool; the model writes JavaScript, Hyperlight runs it in a
/// micro-VM, and the guest calls back into our .NET tools with call_tool().
/// </summary>
public static class AgentDemo
{
    public static async Task RunAsync(string dataDirectory, bool interactive)
    {
        var (chatClient, providerName) = ChatClientFactory.Create();
        Ui.Dim($"Model provider: {providerName}");

        // 1. Configure the sandbox.
        var codeActOptions = HyperlightCodeActProviderOptions.CreateForJavaScript();
        codeActOptions.HostInputDirectory = dataDirectory;  // sales.csv appears at /input/sales.csv
        codeActOptions.ExecutionTimeout = TimeSpan.FromSeconds(10);
        codeActOptions.Tools =
        [
            AIFunctionFactory.Create(HostTools.GetExchangeRate, "get_exchange_rate"),
            AIFunctionFactory.Create(HostTools.GetRegionDiscount, "get_region_discount"),
        ];

        // 2. Create the CodeAct context provider. It injects execute_code + guidance on every run.
        using var codeAct = new HyperlightCodeActProvider(codeActOptions);

        // 3. Build a normal Agent Framework agent and attach the provider.
        AIAgent agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "DataAnalyst",
            ChatOptions = new ChatOptions
            {
                Temperature = 0,
                Instructions =
                    """
                    You are a data analyst. Always answer by writing JavaScript and running it with the
                    execute_code tool - never do arithmetic in your head and never invent data.
                    The sales data is in /input/sales.csv (columns: region,product,units,price; prices in USD).

                    Sandbox rules:
                    - read_file(path) returns the file as ONE STRING. Split it into lines yourself.
                    - Host tools are NOT JavaScript functions. Call them only as
                      call_tool("tool_name", { arg: value }) - it returns the value directly (no await needed).
                    - Print results with console.log. Use plain string concatenation, no multi-line strings.
                    - Wrap all of your code in try { ... } catch (e) { console.log("ERROR: " + e.message); }
                      so you can see what went wrong and fix it.

                    Example:
                    try {
                      const rows = read_file("/input/sales.csv").trim().split("\n").slice(1).map(l => l.split(","));
                      const rate = call_tool("get_exchange_rate", { from: "USD", to: "EUR" });
                      console.log("rows: " + rows.length + ", rate: " + rate);
                    } catch (e) { console.log("ERROR: " + e.message); }

                    Keep your final answer short and include a small table.
                    """,
            },
            AIContextProviders = [codeAct],
        });

        var session = await agent.CreateSessionAsync();

        string[] prompts =
        [
            "What is the total revenue per region? Apply each region's discount from get_region_discount, " +
            "then give the grand total in both USD and EUR.",
        ];

        foreach (var prompt in prompts)
        {
            await AskAsync(agent, session, prompt);
        }

        if (!interactive) return;

        Ui.Section("Your turn - ask the agent anything (empty line to quit)");
        while (true)
        {
            Console.Write("\nYou > ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) break;
            await AskAsync(agent, session, input);
        }
    }

    private static async Task AskAsync(AIAgent agent, AgentSession session, string prompt)
    {
        Ui.Section("User: " + prompt);

        var response = await agent.RunAsync(prompt, session);

        // Show what happened behind the scenes: the code the model wrote and what the sandbox returned.
        foreach (var content in response.Messages.SelectMany(m => m.Contents))
        {
            switch (content)
            {
                case FunctionCallContent call when call.Name == "execute_code":
                    Ui.Section("Model wrote code → execute_code");
                    Ui.Code(call.Arguments?.TryGetValue("code", out var code) == true ? code?.ToString() ?? "" : "");
                    break;
                case FunctionCallContent call:
                    Ui.Dim($"   tool call: {call.Name}");
                    break;
                case FunctionResultContent result:
                    Ui.Dim("   sandbox result:");
                    Ui.Result(result.Result?.ToString() ?? "");
                    break;
            }
        }

        Ui.Section("Agent answer");
        Console.WriteLine(response.Text);
    }
}
