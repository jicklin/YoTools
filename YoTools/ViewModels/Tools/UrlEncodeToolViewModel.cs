using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class UrlEncodeToolViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _inputText = string.Empty;

    [ObservableProperty]
    private string _outputText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _encodeAll = false;

    [RelayCommand]
    private void Encode()
    {
        if (string.IsNullOrEmpty(InputText))
        {
            OutputText = string.Empty;
            StatusMessage = string.Empty;
            return;
        }

        try
        {
            OutputText = EncodeAll
                ? EncodeAllChars(InputText)
                : Uri.EscapeDataString(InputText);
            StatusMessage = "✓ 编码成功";
            HasError = false;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 编码失败: {ex.Message}";
            HasError = true;
        }
    }

    [RelayCommand]
    private void Decode()
    {
        if (string.IsNullOrEmpty(InputText))
        {
            OutputText = string.Empty;
            StatusMessage = string.Empty;
            return;
        }

        try
        {
            OutputText = Uri.UnescapeDataString(InputText);
            StatusMessage = "✓ 解码成功";
            HasError = false;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 解码失败: {ex.Message}";
            HasError = true;
        }
    }

    [RelayCommand]
    private void EncodeComponent()
    {
        if (string.IsNullOrEmpty(InputText)) return;
        try
        {
            // 对完整 URL 只编码参数值部分
            OutputText = WebUtility.UrlEncode(InputText) ?? string.Empty;
            StatusMessage = "✓ 组件编码成功";
            HasError = false;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 编码失败: {ex.Message}";
            HasError = true;
        }
    }

    [RelayCommand]
    private async Task CopyOutput()
    {
        if (string.IsNullOrEmpty(OutputText)) return;
        try
        {
            var clipboard = GetClipboard();
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(OutputText);
                StatusMessage = "✓ 已复制到剪贴板";
                HasError = false;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 复制失败: {ex.Message}";
            HasError = true;
        }
    }

    [RelayCommand]
    private void Swap()
    {
        (InputText, OutputText) = (OutputText, InputText);
    }

    [RelayCommand]
    private void Clear()
    {
        InputText = string.Empty;
        OutputText = string.Empty;
        StatusMessage = string.Empty;
        HasError = false;
    }

    /// <summary>
    /// 对所有字符进行百分号编码（包括 ASCII 字母和数字）
    /// </summary>
    private static string EncodeAllChars(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var sb = new StringBuilder(bytes.Length * 3);
        foreach (var b in bytes)
            sb.Append($"%{b:X2}");
        return sb.ToString();
    }

    private static IClipboard? GetClipboard()
    {
        if (Application.Current?.ApplicationLifetime is
            Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow?.Clipboard;
        }
        return null;
    }
}
