using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace AtArayanKelebeklerTools.AvalonMapper;

public class AvalonMap
{
    [JsonPropertyName("name")]     public string Name      { get; set; } = "";
    [JsonPropertyName("tier")]     public int    Tier      { get; set; }
    [JsonPropertyName("image")]    public string Image     { get; set; } = "";
    [JsonPropertyName("chests")]   public string Chests    { get; set; } = "";
    [JsonPropertyName("dungeons")] public string Dungeons  { get; set; } = "";
    [JsonPropertyName("resources")]public string Resources { get; set; } = "";

    public string DisplayName => $"[T{Tier}] {Name}";

    public int GoldCount  => ParseCount("GOLD");
    public int BlueCount  => ParseCount("BLUE");
    public int GreenCount => ParseCount("GREEN");

    private int ParseCount(string color)
    {
        if (string.IsNullOrEmpty(Chests)) return 0;
        int total = 0;
        foreach (Match m in Regex.Matches(Chests, @"(\d+)x\s+" + color, RegexOptions.IgnoreCase))
            total += int.Parse(m.Groups[1].Value);
        return total;
    }
}
