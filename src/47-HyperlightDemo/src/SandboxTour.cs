using System.Diagnostics;
using Microsoft.Agents.AI.Hyperlight;
using Microsoft.Extensions.AI;

namespace HyperlightAgentDemo;

/// <summary>
/// Part 1 - no LLM required. Calls the execute_code tool directly so you can
/// see exactly what the Hyperlight sandbox allows and blocks.
/// </summary>
public static class SandboxTour
{
    public static async Task RunAsync(string dataDirectory)
    {
        var options = HyperlightCodeActProviderOptions.CreateForJavaScript();
        options.ExecutionTimeout = TimeSpan.FromSeconds(5);
        options.HostInputDirectory = dataDirectory; // read-only at /input
        options.Tools = [AIFunctionFactory.Create(HostTools.GetExchangeRate, "get_exchange_rate")];
        options.AllowedDomains = [new AllowedDomain("https://api.github.com", ["GET"])];

        using var executeCode = new HyperlightExecuteCodeFunction(options);

        Ui.Section("What the model is told about the tool");
        Ui.Dim(executeCode.Description);

        await Step(executeCode, "1. Run code in a micro-VM (first call boots the sandbox)",
            """
            let total = 0;
            for (let i = 1; i <= 100; i++) total += i;
            console.log(`Sum of 1..100 = ${total}`);
            """);

        await Step(executeCode, "2. Same sandbox again - restored from a snapshot, so it is fast",
            """console.log("Hello again from Hyperlight!");""");

        await Step(executeCode, "3. Call a .NET host tool from guest code",
            """
            const rate = call_tool("get_exchange_rate", { from: "USD", to: "EUR" });
            console.log(`100 USD = ${(100 * rate).toFixed(2)} EUR`);
            """);

        await Step(executeCode, "4. Read a mounted host file (read-only /input)",
            """
            const csv = read_file("/input/sales.csv");
            console.log(csv.trim().split("\n").length - 1, "data rows found");
            """);

        await Step(executeCode, "5. Try to write into /input (blocked) and /output (allowed)",
            """
            try { write_file("/input/hack.txt", "x"); } catch (e) { console.log("Blocked:", String(e)); }
            write_file("/output/report.txt", "scratch space works");
            console.log("Wrote /output/report.txt");
            """);

        await Step(executeCode, "6. Network: allow-listed host vs. everything else",
            """
            fetch("https://api.github.com/zen", { headers: { "User-Agent": "hyperlight-demo" } })
              .then(r => console.log("api.github.com ->", r.status));
            fetch("https://thetrainingboss.com")
              .then(r => console.log("thetrainingboss.com    ->", r.status, "(not on the allow-list)"));
            """);

        await Step(executeCode, "7. No state leaks between runs - set a global...",
            """globalThis.secret = 42; console.log("secret set to", globalThis.secret);""");

        await Step(executeCode, "   ...and it is gone on the next run",
            """console.log("secret is now", typeof globalThis.secret);""");

        await Step(executeCode, "8. Runaway code is stopped by the execution timeout",
            """while (true) { }""");

        await Step(executeCode, "9. The sandbox recovers immediately afterwards",
            """console.log("Still healthy after the timeout.");""");
    }

    private static async Task Step(HyperlightExecuteCodeFunction fn, string title, string code)
    {
        Ui.Section(title);
        Ui.Code(code);
        var sw = Stopwatch.StartNew();
        var result = await fn.InvokeAsync(new AIFunctionArguments { ["code"] = code });
        sw.Stop();
        Ui.Result(result?.ToString() ?? "", sw.ElapsedMilliseconds);
    }
}
