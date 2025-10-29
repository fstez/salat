using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Salat.Models;

public class FoodComponent
{
    [Key]
    public int Id { get; set; }

    [Range(0, double.MaxValue)]
    public double QuantityGrams { get; set; }

    public int FoodItemId { get; set; }
    public FoodItem? FoodItem { get; set; }

    public int FoodId { get; set; }
    [JsonIgnore]
    public Food? Food { get; set; }

    public double ProteinGrams() => QuantityGrams * (FoodItem?.ProteinPct ?? 0) / 100.0;
    public double FatGrams() => QuantityGrams * (FoodItem?.FatPct ?? 0) / 100.0;
    public double CarbsGrams() => QuantityGrams * (FoodItem?.CarbsPct ?? 0) / 100.0;
}
