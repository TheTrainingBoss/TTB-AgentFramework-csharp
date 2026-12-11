using System.ComponentModel;

namespace HyperlightAgentDemo;

/// <summary>
/// Ordinary .NET methods that run on the HOST, outside the sandbox.
/// Guest code reaches them only through call_tool("name", {...}).
/// </summary>
public static class HostTools
{
    private static readonly Dictionary<string, decimal> RatesFromUsd = new(StringComparer.OrdinalIgnoreCase)
    {
        ["USD"] = 1.00m,
        ["EUR"] = 0.92m,
        ["GBP"] = 0.79m,
        ["JPY"] = 151.30m,
    };

    [Description("Gets the exchange rate to convert an amount from one currency to another (e.g. USD to EUR).")]
    public static decimal GetExchangeRate(
        [Description("ISO currency code to convert from, e.g. USD")] string from,
        [Description("ISO currency code to convert to, e.g. EUR")] string to)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"   [host tool] get_exchange_rate({from} -> {to}) called from inside the sandbox");
        Console.ResetColor();

        if (!RatesFromUsd.TryGetValue(from, out var f) || !RatesFromUsd.TryGetValue(to, out var t))
        {
            throw new ArgumentException($"Unknown currency pair {from}/{to}.");
        }

        return Math.Round(t / f, 4);
    }

    [Description("Returns the discount percentage (0-100) that applies to a sales region this quarter.")]
    public static int GetRegionDiscount([Description("Region name, e.g. West")] string region)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"   [host tool] get_region_discount({region}) called from inside the sandbox");
        Console.ResetColor();

        return region.ToLowerInvariant() switch
        {
            "west" => 10,
            "east" => 5,
            _ => 0,
        };
    }
}
