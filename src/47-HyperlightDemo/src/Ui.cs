using System.Text.Json;

namespace HyperlightAgentDemo;

internal static class Ui
{
    public static void Banner(string text)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine(new string('=', 78));
        Console.WriteLine("  " + text);
        Console.WriteLine(new string('=', 78));
        Console.ResetColor();
    }

    public static void Section(string text)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine();
        Console.WriteLine("▶ " + text);
        Console.ResetColor();
    }

    public static void Dim(string text)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static void Code(string code)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        foreach (var line in code.Trim().Split('\n'))
        {
            Console.WriteLine("   │ " + line.TrimEnd('\r'));
        }
        Console.ResetColor();
    }

    /// <summary>Pretty-prints the JSON { stdout, stderr, exit_code, success } result of execute_code.</summary>
    public static void Result(string json, long? elapsedMs = null)
    {
        string stdout = "", stderr = "";
        bool success = true;
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.String)
            {
                Result(root.GetString() ?? "", elapsedMs);
                return;
            }
            stdout = root.TryGetProperty("stdout", out var o) ? o.GetString() ?? "" : "";
            stderr = root.TryGetProperty("stderr", out var e) ? e.GetString() ?? "" : "";
            success = !root.TryGetProperty("success", out var s) || s.GetBoolean();
        }
        catch (JsonException)
        {
            stdout = json;
        }

        Console.ForegroundColor = success ? ConsoleColor.White : ConsoleColor.Red;
        foreach (var line in stdout.TrimEnd().Split('\n').Where(l => l.Length > 0))
        {
            Console.WriteLine("   → " + line);
        }
        if (!string.IsNullOrWhiteSpace(stderr))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("   ✖ " + stderr.Trim().Replace("\n", "\n     "));
        }
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"   success={success}" + (elapsedMs is null ? "" : $"  ({elapsedMs} ms)"));
        Console.ResetColor();
    }
}
