using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Calorie_count.Models;
using Calorie_count.Services;

namespace Calorie_count.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ObservableCollection<DayLogGroup> GroupedLogs { get; } = new();
    public ObservableCollection<FoodPreset> FoodPresets { get; } = new();

    [ObservableProperty] private bool _hasNoLogs = true;
    [ObservableProperty] private int _todayCalories;
    [ObservableProperty] private double _todayProtein;
    [ObservableProperty] private int _calorieGoal;
    [ObservableProperty] private double _proteinGoal;
    [ObservableProperty] private double _calorieProgress;
    [ObservableProperty] private double _proteinProgress;

    // Modal visibility
    [ObservableProperty] private bool _isAddModalVisible;
    [ObservableProperty] private bool _isSettingsModalVisible;

    // Add Entry form fields
    [ObservableProperty] private string _foodName = string.Empty;
    [ObservableProperty] private string _caloriesText = string.Empty;
    [ObservableProperty] private string _proteinText = string.Empty;
    [ObservableProperty] private DateTime? _entryDate = DateTime.Today;
    [ObservableProperty] private string _formError = string.Empty;

    // Preset selection & amount multiplier
    [ObservableProperty] private FoodPreset? _selectedPreset;
    [ObservableProperty] private bool _hasSelectedPreset;
    [ObservableProperty] private bool _hasPresets;
    [ObservableProperty] private string _amountText = "1";

    // Settings form fields
    [ObservableProperty] private string _calorieGoalText = string.Empty;
    [ObservableProperty] private string _proteinGoalText = string.Empty;
    [ObservableProperty] private string _presetName = string.Empty;
    [ObservableProperty] private string _presetCaloriesText = string.Empty;
    [ObservableProperty] private string _presetProteinText = string.Empty;
    [ObservableProperty] private string _presetUnit = string.Empty;
    [ObservableProperty] private string _presetError = string.Empty;

    public MainViewModel(DatabaseService db)
    {
        _db = db;
        CalorieGoal = Preferences.Default.Get("CalorieGoal", 2500);
        ProteinGoal = Preferences.Default.Get("ProteinGoal", 90.0);
    }

    partial void OnAmountTextChanged(string value)
    {
        RecalculateFromPreset();
    }

    private void RecalculateFromPreset()
    {
        if (SelectedPreset is null) return;

        if (double.TryParse(AmountText, out double amount) && amount >= 0)
        {
            int calcCalories = (int)Math.Round(SelectedPreset.CaloriesPerUnit * amount);
            double calcProtein = Math.Round(SelectedPreset.ProteinPerUnit * amount, 1);

            CaloriesText = calcCalories.ToString();
            ProteinText = calcProtein.ToString();
        }
        else
        {
            CaloriesText = "0";
            ProteinText = "0";
        }
    }

    [RelayCommand]
    public async Task LoadEntriesAsync()
    {
        var allEntries = await _db.GetAllEntriesAsync();

        var sorted = allEntries
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .ToList();

        var todayEntries = sorted.Where(e => e.Date.Date == DateTime.Today).ToList();
        TodayCalories = todayEntries.Sum(e => e.Calories);
        TodayProtein = Math.Round(todayEntries.Sum(e => e.ProteinGrams), 1);
        UpdateProgress();

        GroupedLogs.Clear();
        var groups = sorted
            .GroupBy(e => e.Date.Date)
            .OrderByDescending(g => g.Key)
            .Select(g => new DayLogGroup(g.Key, g));

        foreach (var group in groups)
            GroupedLogs.Add(group);
        HasNoLogs = GroupedLogs.Count == 0;

        await LoadPresetsAsync();
    }

    private async Task LoadPresetsAsync()
    {
        var presets = await _db.GetPresetsAsync();
        FoodPresets.Clear();
        foreach (var item in presets)
            FoodPresets.Add(item);

        HasPresets = FoodPresets.Count > 0;
    }

    private void UpdateProgress()
    {
        CalorieProgress = CalorieGoal > 0 ? Math.Clamp((double)TodayCalories / CalorieGoal, 0, 1) : 0;
        ProteinProgress = ProteinGoal > 0 ? Math.Clamp(TodayProtein / ProteinGoal, 0, 1) : 0;
    }

    [RelayCommand]
    private void OpenAddModal()
    {
        SelectedPreset = null;
        HasSelectedPreset = false;
        AmountText = "1";
        FoodName = string.Empty;
        CaloriesText = string.Empty;
        ProteinText = string.Empty;
        EntryDate = DateTime.Today;
        FormError = string.Empty;
        IsAddModalVisible = true;
    }

    [RelayCommand]
    private void CloseAddModal() => IsAddModalVisible = false;

    [RelayCommand]
    private void SelectPreset(FoodPreset? preset)
    {
        if (preset is null) return;

        SelectedPreset = preset;
        HasSelectedPreset = true;
        FoodName = preset.Name;
        AmountText = "1";
        FormError = string.Empty;
        RecalculateFromPreset();
    }

    [RelayCommand]
    private void ClearSelectedPreset()
    {
        SelectedPreset = null;
        HasSelectedPreset = false;
        AmountText = "1";
        FoodName = string.Empty;
        CaloriesText = string.Empty;
        ProteinText = string.Empty;
    }

    [RelayCommand]
    private async Task SaveEntryAsync()
    {
        if (string.IsNullOrWhiteSpace(FoodName))
        {
            FormError = "Please enter or pick a food.";
            return;
        }

        string entryName = FoodName.Trim();
        if (SelectedPreset is not null)
        {
            if (!double.TryParse(AmountText, out double amt) || amt <= 0)
            {
                FormError = "Enter a valid amount.";
                return;
            }
            entryName = $"{entryName} ({amt:0.##} {SelectedPreset.Unit})";
        }

        if (!int.TryParse(CaloriesText, out int cals) || cals < 0)
        {
            FormError = "Enter a valid number for calories.";
            return;
        }

        if (!double.TryParse(ProteinText, out double protein) || protein < 0)
        {
            FormError = "Enter a valid number for protein (g).";
            return;
        }

        var selectedDay = (EntryDate ?? DateTime.Today).Date;
        var timestamp = selectedDay == DateTime.Today
            ? DateTime.Now
            : selectedDay.Add(DateTime.Now.TimeOfDay);

        await _db.AddEntryAsync(new FoodEntry
        {
            Name = entryName,
            Calories = cals,
            ProteinGrams = protein,
            Date = timestamp
        });

        IsAddModalVisible = false;
        await LoadEntriesAsync();
    }

    [RelayCommand]
    private async Task DeleteEntryAsync(FoodEntry? entry)
    {
        if (entry is null) return;
        await _db.DeleteEntryAsync(entry);
        await LoadEntriesAsync();
    }

    [RelayCommand]
    private void OpenSettingsModal()
    {
        CalorieGoalText = CalorieGoal.ToString();
        ProteinGoalText = ProteinGoal.ToString();
        FormError = string.Empty;
        PresetError = string.Empty;
        IsSettingsModalVisible = true;
    }

    [RelayCommand]
    private void CloseSettingsModal() => IsSettingsModalVisible = false;

    [RelayCommand]
    private void SaveSettings()
    {
        if (!int.TryParse(CalorieGoalText, out int calGoal) || calGoal <= 0 ||
            !double.TryParse(ProteinGoalText, out double protGoal) || protGoal <= 0)
        {
            FormError = "Enter valid positive daily targets.";
            return;
        }

        CalorieGoal = calGoal;
        ProteinGoal = protGoal;
        Preferences.Default.Set("CalorieGoal", CalorieGoal);
        Preferences.Default.Set("ProteinGoal", ProteinGoal);
        UpdateProgress();
        FormError = string.Empty;
    }

    [RelayCommand]
    private async Task AddPresetAsync()
    {
        if (string.IsNullOrWhiteSpace(PresetName))
        {
            PresetError = "Enter a food name.";
            return;
        }

        if (!double.TryParse(PresetCaloriesText, out double cal) || cal < 0)
        {
            PresetError = "Enter valid calories per unit.";
            return;
        }

        if (!double.TryParse(PresetProteinText, out double prot) || prot < 0)
        {
            PresetError = "Enter valid protein (g) per unit.";
            return;
        }

        await _db.AddPresetAsync(new FoodPreset
        {
            Name = PresetName.Trim(),
            CaloriesPerUnit = cal,
            ProteinPerUnit = prot,
            Unit = string.IsNullOrWhiteSpace(PresetUnit) ? "unit" : PresetUnit.Trim()
        });

        PresetName = string.Empty;
        PresetCaloriesText = string.Empty;
        PresetProteinText = string.Empty;
        PresetUnit = string.Empty;
        PresetError = string.Empty;

        await LoadPresetsAsync();
    }

    [RelayCommand]
    private async Task DeletePresetAsync(FoodPreset? preset)
    {
        if (preset is null) return;
        await _db.DeletePresetAsync(preset);
        await LoadPresetsAsync();
    }
}