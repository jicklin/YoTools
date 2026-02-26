using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class PasswordGeneratorToolViewModel : ViewModelBase
{
    private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
    private const string DigitChars = "0123456789";
    private const string SpecialChars = "!@#$%^&*()-_=+[]{}|;:',.<>?/`~";

    [ObservableProperty]
    private bool _includeUppercase = true;

    [ObservableProperty]
    private bool _includeLowercase = true;

    [ObservableProperty]
    private bool _includeDigits = true;

    [ObservableProperty]
    private bool _includeSpecial = true;

    [ObservableProperty]
    private int _passwordLength = 16;

    [ObservableProperty]
    private string _generatedPassword = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _passwordStrength = string.Empty;

    [ObservableProperty]
    private double _strengthPercent;

    [ObservableProperty]
    private int _passwordCount = 1;

    [ObservableProperty]
    private string _generatedPasswords = string.Empty;

    public PasswordGeneratorToolViewModel()
    {
        Generate();
    }

    partial void OnIncludeUppercaseChanged(bool value) => Generate();
    partial void OnIncludeLowercaseChanged(bool value) => Generate();
    partial void OnIncludeDigitsChanged(bool value) => Generate();
    partial void OnIncludeSpecialChanged(bool value) => Generate();
    partial void OnPasswordLengthChanged(int value) => Generate();

    private string BuildCharPool()
    {
        var pool = new StringBuilder();
        if (IncludeUppercase) pool.Append(UppercaseChars);
        if (IncludeLowercase) pool.Append(LowercaseChars);
        if (IncludeDigits) pool.Append(DigitChars);
        if (IncludeSpecial) pool.Append(SpecialChars);
        return pool.ToString();
    }

    private string GenerateOnePassword(string charPool)
    {
        var password = new char[PasswordLength];
        var bytes = new byte[PasswordLength];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);

        for (int i = 0; i < PasswordLength; i++)
        {
            password[i] = charPool[bytes[i] % charPool.Length];
        }

        return new string(password);
    }

    private void EvaluateStrength(string password)
    {
        int score = 0;

        // 长度评分
        if (password.Length >= 8) score += 1;
        if (password.Length >= 12) score += 1;
        if (password.Length >= 16) score += 1;
        if (password.Length >= 24) score += 1;

        // 字符类型评分
        int typesUsed = 0;
        if (IncludeUppercase) typesUsed++;
        if (IncludeLowercase) typesUsed++;
        if (IncludeDigits) typesUsed++;
        if (IncludeSpecial) typesUsed++;
        score += typesUsed;

        // 映射到强度等级
        if (score <= 2)
        {
            PasswordStrength = "🔴 弱";
            StrengthPercent = 25;
        }
        else if (score <= 4)
        {
            PasswordStrength = "🟡 中等";
            StrengthPercent = 50;
        }
        else if (score <= 6)
        {
            PasswordStrength = "🟢 强";
            StrengthPercent = 75;
        }
        else
        {
            PasswordStrength = "🟢 非常强";
            StrengthPercent = 100;
        }
    }

    [RelayCommand]
    private void Generate()
    {
        try
        {
            var charPool = BuildCharPool();
            if (string.IsNullOrEmpty(charPool))
            {
                GeneratedPassword = string.Empty;
                GeneratedPasswords = string.Empty;
                StatusMessage = "⚠ 请至少选择一种字符类型";
                HasError = true;
                PasswordStrength = string.Empty;
                StrengthPercent = 0;
                return;
            }

            GeneratedPassword = GenerateOnePassword(charPool);
            EvaluateStrength(GeneratedPassword);

            // 批量生成
            if (PasswordCount > 1)
            {
                var sb = new StringBuilder();
                sb.AppendLine(GeneratedPassword);
                for (int i = 1; i < PasswordCount; i++)
                {
                    sb.AppendLine(GenerateOnePassword(charPool));
                }
                GeneratedPasswords = sb.ToString().TrimEnd();
            }
            else
            {
                GeneratedPasswords = GeneratedPassword;
            }

            StatusMessage = $"✓ 已生成 {PasswordCount} 个密码（{PasswordLength} 位，字符池 {charPool.Length} 字符）";
            HasError = false;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 生成失败: {ex.Message}";
            HasError = true;
        }
    }

    [RelayCommand]
    private async Task CopyPassword()
    {
        if (string.IsNullOrEmpty(GeneratedPassword))
        {
            StatusMessage = "⚠ 没有可复制的密码";
            return;
        }

        try
        {
            var clipboard = GetClipboard();
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(GeneratedPassword);
                StatusMessage = "✓ 密码已复制到剪贴板";
                HasError = false;
            }
            else
            {
                StatusMessage = "✗ 无法访问剪贴板";
                HasError = true;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 复制失败: {ex.Message}";
            HasError = true;
        }
    }

    [RelayCommand]
    private async Task CopyAll()
    {
        if (string.IsNullOrEmpty(GeneratedPasswords))
        {
            StatusMessage = "⚠ 没有可复制的密码";
            return;
        }

        try
        {
            var clipboard = GetClipboard();
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(GeneratedPasswords);
                StatusMessage = $"✓ 已复制全部 {PasswordCount} 个密码到剪贴板";
                HasError = false;
            }
            else
            {
                StatusMessage = "✗ 无法访问剪贴板";
                HasError = true;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 复制失败: {ex.Message}";
            HasError = true;
        }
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
