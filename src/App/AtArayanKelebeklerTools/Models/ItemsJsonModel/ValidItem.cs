using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class ValidItem
{
    [JsonPropertyName("@id")]
    public string Id { get; set; }
}