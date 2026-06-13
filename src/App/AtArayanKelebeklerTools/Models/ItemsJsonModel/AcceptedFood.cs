using System.Text.Json.Serialization;

namespace AtArayanKelebeklerTools.Models.ItemsJsonModel;

public class AcceptedFood
{
    [JsonPropertyName("@foodcategory")]
    public string FoodCategory { get; set; }
}