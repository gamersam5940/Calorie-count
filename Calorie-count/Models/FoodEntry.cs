using SQLite;

namespace Calorie_count.Models;

public class FoodEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public int Calories { get; set; }
    public double ProteinGrams { get; set; }
    public string MealType { get; set; } = "Meal"; // Breakfast, Lunch, Dinner, Snack
    public DateTime Date { get; set; } = DateTime.Now;
}