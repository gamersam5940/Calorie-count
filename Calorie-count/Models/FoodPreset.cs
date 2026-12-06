using SQLite;

namespace Calorie_count.Models;

public class FoodPreset
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public double CaloriesPerUnit { get; set; }
    public double ProteinPerUnit { get; set; }
    public string Unit { get; set; } = "unit";

    [Ignore]
    public string SummaryText => $"{CaloriesPerUnit:0.##} kcal • {ProteinPerUnit:0.##}g P / {Unit}";
}