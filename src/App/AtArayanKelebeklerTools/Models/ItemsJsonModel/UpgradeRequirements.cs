using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class UpgradeRequirements
{
    [JsonPropertyName("upgraderesource")]
    public UpgradeResource UpgradeResource { get; set; }
}