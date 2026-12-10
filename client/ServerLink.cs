using System;
using System.Globalization;
using System.Text.RegularExpressions;
using SPTushonka.Common.Http;

namespace AlibabaTreasure.Client;

/// <summary>The server mod's settings routes. Blocking - call it from a thread-pool thread, never the main thread.</summary>
internal static class ServerLink
{
    public static string Send(string path, string? json) =>
        json is null ? RequestHandler.GetJson(path) : RequestHandler.PostJson(path, json);
}

/// <summary>One item's settings as they travel over the wire.</summary>
internal sealed class ItemValues
{
    public int Price;
    public int Uses;
    public bool Unlimited;
    public double LooseChance;
    public double ContainerChance;
    public double BotChance;

    public string ToJson() => string.Format(
        CultureInfo.InvariantCulture,
        "{{\"price\":{0},\"uses\":{1},\"unlimited\":{2},\"looseChance\":{3},\"containerChance\":{4},\"botChance\":{5}}}",
        Price, Uses, Unlimited ? "true" : "false", LooseChance, ContainerChance, BotChance);

    /// <summary>
    /// Reads the <c>"name": { ... }</c> block out of the server's answer. The answer is flat and
    /// written by our own server mod, so a pattern match is enough and keeps the plugin free of a
    /// JSON library whose version would have to match the game's.
    /// </summary>
    public static ItemValues? Parse(string json, string name)
    {
        var block = Regex.Match(json, "\"" + name + "\"\\s*:\\s*\\{([^}]*)\\}");
        if (!block.Success)
        {
            return null;
        }

        var body = block.Groups[1].Value;
        return new ItemValues
        {
            Price = (int)Number(body, "price"),
            Uses = (int)Number(body, "uses"),
            Unlimited = Regex.IsMatch(body, "\"unlimited\"\\s*:\\s*true"),
            LooseChance = Number(body, "looseChance"),
            ContainerChance = Number(body, "containerChance"),
            BotChance = Number(body, "botChance"),
        };
    }

    /// <summary>Reads the <c>"markedKeys": [ ... ]</c> id list out of the server's answer.</summary>
    public static string[] ParseIdList(string json, string name)
    {
        var block = Regex.Match(json, "\"" + name + "\"\\s*:\\s*\\[([^\\]]*)\\]");
        if (!block.Success)
        {
            return Array.Empty<string>();
        }

        var ids = Regex.Matches(block.Groups[1].Value, "\"([0-9a-fA-F]{24})\"");
        var result = new string[ids.Count];
        for (var i = 0; i < ids.Count; i++)
        {
            result[i] = ids[i].Groups[1].Value;
        }

        return result;
    }

    private static double Number(string body, string field)
    {
        var match = Regex.Match(body, "\"" + field + "\"\\s*:\\s*(-?[0-9.eE+]+)");
        return match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value
            : 0;
    }
}
