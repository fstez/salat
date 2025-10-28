using System.ComponentModel.DataAnnotations;

namespace Salat.Models;

public class Food
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public List<FoodComponent> Components { get; set; } = new();

    public double TotalWeightGrams() => Components.Sum(c => c.QuantityGrams);
    public double TotalProteinGrams() => Components.Sum(c => c.ProteinGrams());
    public double TotalFatGrams() => Components.Sum(c => c.FatGrams());
    public double TotalCarbsGrams() => Components.Sum(c => c.CarbsGrams());

    public (double factor, IEnumerable<(string item, double grams)> list) ScaleTo(double targetGrams)
    {
        var current = TotalWeightGrams();
        var factor = current <= 0 ? 0 : targetGrams / current;
        var list = Components.Select(c => (c.FoodItem?.Name ?? $"#{c.FoodItemId}", Math.Round(c.QuantityGrams * factor, 3)));
        return (factor, list);
    }
}
