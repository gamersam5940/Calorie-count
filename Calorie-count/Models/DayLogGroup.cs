namespace Calorie_count.Models;

public class DayLogGroup
{
    public DateTime Date { get; }
    public string DateHeader { get; }
    public int TotalCalories { get; }
    public double TotalProtein { get; }
    public List<FoodEntry> Entries { get; }

    public DayLogGroup(DateTime date, IEnumerable<FoodEntry> entries)
    {
        Date = date.Date;
        Entries = entries.ToList();
        TotalCalories = Entries.Sum(e => e.Calories);
        TotalProtein = Math.Round(Entries.Sum(e => e.ProteinGrams), 1);

        if (Date == DateTime.Today)
            DateHeader = $"Today • {Date:dd MMM}";
        else if (Date == DateTime.Today.AddDays(-1))
            DateHeader = $"Yesterday • {Date:dd MMM}";
        else
            DateHeader = Date.ToString("ddd, dd MMM yyyy");
    }
}