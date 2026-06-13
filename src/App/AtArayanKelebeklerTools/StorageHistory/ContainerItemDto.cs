using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.StorageHistory;

public class ContainerItemDto
{
    [JsonPropertyName("I")]
    public int ItemIndex { get; set; }
    [JsonPropertyName("Q")]
    public int Quantity { get; set; }
}