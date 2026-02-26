using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class TextCompareToolViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _leftText = string.Empty;
    
    [ObservableProperty]
    private string _rightText = string.Empty;
    
    [ObservableProperty]
    private ObservableCollection<DiffLine> _diffResult = new();
    
    [ObservableProperty]
    private string _statusMessage = string.Empty;
    
    [ObservableProperty]
    private int _addedCount;
    
    [ObservableProperty]
    private int _removedCount;
    
    [ObservableProperty]
    private int _unchangedCount;
    
    [RelayCommand]
    private void Compare()
    {
        DiffResult.Clear();
        AddedCount = 0;
        RemovedCount = 0;
        UnchangedCount = 0;
        
        var leftLines = LeftText.Split('\n').Select(l => l.TrimEnd('\r')).ToArray();
        var rightLines = RightText.Split('\n').Select(l => l.TrimEnd('\r')).ToArray();
        
        // 简单的逐行比较算法（LCS可以后续优化）
        var result = ComputeDiff(leftLines, rightLines);
        
        foreach (var line in result)
        {
            DiffResult.Add(line);
            switch (line.Type)
            {
                case DiffType.Added:
                    AddedCount++;
                    break;
                case DiffType.Removed:
                    RemovedCount++;
                    break;
                case DiffType.Unchanged:
                    UnchangedCount++;
                    break;
            }
        }
        
        StatusMessage = $"比较完成: +{AddedCount} -{RemovedCount} ={UnchangedCount}";
    }
    
    private List<DiffLine> ComputeDiff(string[] left, string[] right)
    {
        var result = new List<DiffLine>();
        
        // 使用简单的最长公共子序列(LCS)算法
        int[,] lcs = new int[left.Length + 1, right.Length + 1];
        
        for (int i = 1; i <= left.Length; i++)
        {
            for (int j = 1; j <= right.Length; j++)
            {
                if (left[i - 1] == right[j - 1])
                    lcs[i, j] = lcs[i - 1, j - 1] + 1;
                else
                    lcs[i, j] = Math.Max(lcs[i - 1, j], lcs[i, j - 1]);
            }
        }
        
        // 回溯构建diff
        int li = left.Length, ri = right.Length;
        var tempResult = new List<DiffLine>();
        
        while (li > 0 || ri > 0)
        {
            if (li > 0 && ri > 0 && left[li - 1] == right[ri - 1])
            {
                tempResult.Add(new DiffLine(DiffType.Unchanged, left[li - 1], li, ri));
                li--;
                ri--;
            }
            else if (ri > 0 && (li == 0 || lcs[li, ri - 1] >= lcs[li - 1, ri]))
            {
                tempResult.Add(new DiffLine(DiffType.Added, right[ri - 1], null, ri));
                ri--;
            }
            else if (li > 0)
            {
                tempResult.Add(new DiffLine(DiffType.Removed, left[li - 1], li, null));
                li--;
            }
        }
        
        tempResult.Reverse();
        return tempResult;
    }
    
    [RelayCommand]
    private void Clear()
    {
        LeftText = string.Empty;
        RightText = string.Empty;
        DiffResult.Clear();
        StatusMessage = string.Empty;
        AddedCount = 0;
        RemovedCount = 0;
        UnchangedCount = 0;
    }
    
    [RelayCommand]
    private void SwapTexts()
    {
        (LeftText, RightText) = (RightText, LeftText);
    }
}

public enum DiffType
{
    Unchanged,
    Added,
    Removed
}

public class DiffLine
{
    public DiffType Type { get; }
    public string Content { get; }
    public int? LeftLineNumber { get; }
    public int? RightLineNumber { get; }
    
    public string Prefix => Type switch
    {
        DiffType.Added => "+",
        DiffType.Removed => "-",
        _ => " "
    };
    
    public string LineNumberDisplay => Type switch
    {
        DiffType.Added => $"   | {RightLineNumber,3}",
        DiffType.Removed => $"{LeftLineNumber,3} |    ",
        _ => $"{LeftLineNumber,3} | {RightLineNumber,3}"
    };
    
    public DiffLine(DiffType type, string content, int? leftLineNumber, int? rightLineNumber)
    {
        Type = type;
        Content = content;
        LeftLineNumber = leftLineNumber;
        RightLineNumber = rightLineNumber;
    }
}
