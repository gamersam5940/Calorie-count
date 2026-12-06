using SQLite;
using Calorie_count.Models;

namespace Calorie_count.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    public async Task<List<FoodEntry>> GetAllEntriesAsync()
    {
        await InitAsync();
        return await _db!.Table<FoodEntry>()
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<List<FoodPreset>> GetPresetsAsync()
    {
        await InitAsync();
        return await _db!.Table<FoodPreset>()
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<int> AddPresetAsync(FoodPreset preset)
    {
        await InitAsync();
        return await _db!.InsertAsync(preset);
    }

    public async Task<int> DeletePresetAsync(FoodPreset preset)
    {
        await InitAsync();
        return await _db!.DeleteAsync(preset);
    }

    private async Task InitAsync()
    {
        if (_db is not null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "calories.db3");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<FoodEntry>();
        await _db.CreateTableAsync<FoodPreset>();
        await SeedDefaultPresetsAsync();
    }

    private async Task SeedDefaultPresetsAsync()
    {
        const string seededKey = "DefaultIndianFoodsSeeded_v1";
        if (Preferences.Default.Get(seededKey, false))
            return;

        var existing = await _db!.Table<FoodPreset>().ToListAsync();
        var existingNames = existing
            .Select(p => p.Name.Trim().ToLowerInvariant())
            .ToHashSet();

        var defaults = new List<FoodPreset>
    {
        new() { Name = "Boiled Egg", CaloriesPerUnit = 78, ProteinPerUnit = 6.3, Unit = "pc" },
        new() { Name = "Banana (Medium)", CaloriesPerUnit = 105, ProteinPerUnit = 1.3, Unit = "pc" },
        new() { Name = "Wheat Roti", CaloriesPerUnit = 100, ProteinPerUnit = 3, Unit = "pc" },
        new() { Name = "Cooked Rice", CaloriesPerUnit = 1.3, ProteinPerUnit = 0.03, Unit = "g" },
        new() { Name = "Paneer", CaloriesPerUnit = 2.65, ProteinPerUnit = 0.18, Unit = "g" },
        new() { Name = "Cooked Dal", CaloriesPerUnit = 1.15, ProteinPerUnit = 0.07, Unit = "g" },
        new() { Name = "Chicken Breast", CaloriesPerUnit = 1.65, ProteinPerUnit = 0.31, Unit = "g" },
        new() { Name = "Soya Chunks (Dry)", CaloriesPerUnit = 3.45, ProteinPerUnit = 0.52, Unit = "g" },
        new() { Name = "Curd / Dahi", CaloriesPerUnit = 0.6, ProteinPerUnit = 0.04, Unit = "g" },
        new() { Name = "Oats (Dry)", CaloriesPerUnit = 3.89, ProteinPerUnit = 0.13, Unit = "g" }
    };

        var toInsert = defaults
            .Where(d => !existingNames.Contains(d.Name.ToLowerInvariant()))
            .ToList();

        if (toInsert.Count > 0)
            await _db.InsertAllAsync(toInsert);

        Preferences.Default.Set(seededKey, true);
    }

    public async Task<List<FoodEntry>> GetEntriesByDateAsync(DateTime date)
    {
        await InitAsync();
        var start = date.Date;
        var end = start.AddDays(1);

        return await _db!.Table<FoodEntry>()
            .Where(e => e.Date >= start && e.Date < end)
            .OrderByDescending(e => e.Id)
            .ToListAsync();
    }

    public async Task<int> AddEntryAsync(FoodEntry entry)
    {
        await InitAsync();
        return await _db!.InsertAsync(entry);
    }

    public async Task<int> DeleteEntryAsync(FoodEntry entry)
    {
        await InitAsync();
        return await _db!.DeleteAsync(entry);
    }
}