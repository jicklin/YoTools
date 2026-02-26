using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public enum CronFieldType
{
    Every,
    Range,
    Interval,
    Specific,
    NotSpecified // For optional fields if needed, or specific logic
}

public partial class CheckableItem : ObservableObject
{
    [ObservableProperty]
    private string _label = string.Empty;

    [ObservableProperty]
    private int _value;

    [ObservableProperty]
    private bool _isChecked;
}

public partial class CronFieldViewModel : ObservableObject
{
    private readonly Action _onCronChanged;
    
    [ObservableProperty]
    private string _name = string.Empty;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsTypeEvery))]
    [NotifyPropertyChangedFor(nameof(IsTypeRange))]
    [NotifyPropertyChangedFor(nameof(IsTypeInterval))]
    [NotifyPropertyChangedFor(nameof(IsTypeSpecific))]
    private CronFieldType _type = CronFieldType.Every;

    [ObservableProperty]
    private string _value = "*";

    // Specific Items Layout
    public int SpecificColumns { get; }
    
    public bool IsTypeEvery
    {
        get => Type == CronFieldType.Every;
        set { if (value) Type = CronFieldType.Every; }
    }
    
    public bool IsTypeRange
    {
        get => Type == CronFieldType.Range;
        set { if (value) Type = CronFieldType.Range; }
    }
    
    public bool IsTypeInterval
    {
        get => Type == CronFieldType.Interval;
        set { if (value) Type = CronFieldType.Interval; }
    }
    
    public bool IsTypeSpecific
    {
        get => Type == CronFieldType.Specific;
        set { if (value) Type = CronFieldType.Specific; }
    }
    
    // Range
    [ObservableProperty]
    private int _rangeStart;
    
    [ObservableProperty]
    private int _rangeEnd;
    
    // Interval
    [ObservableProperty]
    private int _intervalStart;
    
    [ObservableProperty]
    private int _intervalStep;
    
    // Specific
    public ObservableCollection<CheckableItem> SpecificItems { get; } = new();

    // Min/Max for validation
    public int MinValue { get; }
    public int MaxValue { get; }

    public CronFieldViewModel(string name, int min, int max, Action onCronChanged, Func<int, string>? labelFormatter = null, int specificColumns = 10)
    {
        _name = name;
        MinValue = min;
        MaxValue = max;
        _onCronChanged = onCronChanged;
        SpecificColumns = specificColumns;
        
        // Defaults
        RangeStart = min;
        RangeEnd = min + 1;
        IntervalStart = min;
        IntervalStep = 1;
        
        // Populate Specific Items
        for (int i = min; i <= max; i++)
        {
            var label = labelFormatter?.Invoke(i) ?? i.ToString();
            var item = new CheckableItem { Value = i, Label = label, IsChecked = false };
            item.PropertyChanged += (s, e) => 
            {
                if (e.PropertyName == nameof(CheckableItem.IsChecked) && Type == CronFieldType.Specific)
                {
                    UpdateValue();
                }
            };
            SpecificItems.Add(item);
        }
    }

    partial void OnTypeChanged(CronFieldType value) => UpdateValue();
    partial void OnRangeStartChanged(int value) => UpdateValue();
    partial void OnRangeEndChanged(int value) => UpdateValue();
    partial void OnIntervalStartChanged(int value) => UpdateValue();
    partial void OnIntervalStepChanged(int value) => UpdateValue();

    private void UpdateValue()
    {
        var newValue = GenerateInternal();
        if (Value != newValue)
        {
            Value = newValue;
            _onCronChanged?.Invoke();
        }
    }

    public string Generate()
    {
        // Ensure accurate value
        var v = GenerateInternal();
        if (Value != v) Value = v;
        return Value;
    }

    private string GenerateInternal()
    {
        return Type switch
        {
            CronFieldType.Every => "*",
            CronFieldType.Range => $"{RangeStart}-{RangeEnd}",
            CronFieldType.Interval => $"{IntervalStart}/{IntervalStep}",
            CronFieldType.Specific => GenerateSpecific(),
            _ => "*"
        };
    }

    private string GenerateSpecific()
    {
        var selected = SpecificItems.Where(x => x.IsChecked).Select(x => x.Value).ToList();
        if (selected.Count == 0) return "*"; // Default to * if nothing selected
        return string.Join(",", selected);
    }
}
