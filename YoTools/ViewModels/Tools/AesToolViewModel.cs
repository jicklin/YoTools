using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class AesToolViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _inputText = string.Empty;

    [ObservableProperty]
    private string _outputText = string.Empty;

    [ObservableProperty]
    private string _key = string.Empty;

    [ObservableProperty]
    private string _iv = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _selectedMode = "CBC";

    [ObservableProperty]
    private string _selectedPadding = "PKCS7";

    [ObservableProperty]
    private string _selectedKeySize = "128";

    [ObservableProperty]
    private string _selectedOutputEncoding = "Base64";

    public string[] AvailableModes { get; } = { "CBC", "ECB" };
    public string[] AvailablePaddings { get; } = { "PKCS7", "Zero", "None" };
    public string[] AvailableKeySizes { get; } = { "128", "192", "256" };
    public string[] AvailableOutputEncodings { get; } = { "Base64", "Hex" };

    [RelayCommand]
    private void Encrypt()
    {
        if (!ValidateInput()) return;

        try
        {
            var keyBytes = GetKeyBytes();
            var ivBytes = GetIvBytes();
            var inputBytes = Encoding.UTF8.GetBytes(InputText);

            using var aes = Aes.Create();
            aes.Key = keyBytes;
            aes.Mode = GetCipherMode();
            aes.Padding = GetPaddingMode();

            if (aes.Mode != CipherMode.ECB)
                aes.IV = ivBytes;

            using var encryptor = aes.CreateEncryptor();
            var encrypted = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

            OutputText = SelectedOutputEncoding == "Base64"
                ? System.Convert.ToBase64String(encrypted)
                : BitConverter.ToString(encrypted).Replace("-", "").ToLower();

            StatusMessage = "✓ 加密成功";
            HasError = false;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 加密失败: {ex.Message}";
            HasError = true;
        }
    }

    [RelayCommand]
    private void Decrypt()
    {
        if (!ValidateInput()) return;

        try
        {
            var keyBytes = GetKeyBytes();
            var ivBytes = GetIvBytes();
            var inputBytes = SelectedOutputEncoding == "Base64"
                ? System.Convert.FromBase64String(InputText)
                : HexToBytes(InputText);

            using var aes = Aes.Create();
            aes.Key = keyBytes;
            aes.Mode = GetCipherMode();
            aes.Padding = GetPaddingMode();

            if (aes.Mode != CipherMode.ECB)
                aes.IV = ivBytes;

            using var decryptor = aes.CreateDecryptor();
            var decrypted = decryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

            OutputText = Encoding.UTF8.GetString(decrypted);
            StatusMessage = "✓ 解密成功";
            HasError = false;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 解密失败: {ex.Message}";
            HasError = true;
        }
    }

    [RelayCommand]
    private void GenerateKey()
    {
        var keySize = int.Parse(SelectedKeySize);
        var keyBytes = new byte[keySize / 8];
        RandomNumberGenerator.Fill(keyBytes);
        Key = BitConverter.ToString(keyBytes).Replace("-", "").ToLower();

        if (SelectedMode != "ECB")
        {
            var ivBytes = new byte[16];
            RandomNumberGenerator.Fill(ivBytes);
            Iv = BitConverter.ToString(ivBytes).Replace("-", "").ToLower();
        }

        StatusMessage = $"✓ 已生成 {keySize} 位密钥" + (SelectedMode != "ECB" ? " 和 IV" : "");
        HasError = false;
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
    private void Clear()
    {
        InputText = string.Empty;
        OutputText = string.Empty;
        StatusMessage = string.Empty;
        HasError = false;
    }

    #region 辅助方法

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            StatusMessage = "✗ 请输入内容";
            HasError = true;
            return false;
        }

        if (string.IsNullOrWhiteSpace(Key))
        {
            StatusMessage = "✗ 请输入或生成密钥";
            HasError = true;
            return false;
        }

        var expectedKeyLen = int.Parse(SelectedKeySize) / 8 * 2; // hex chars
        if (Key.Length != expectedKeyLen)
        {
            StatusMessage = $"✗ 密钥长度应为 {expectedKeyLen} 个十六进制字符（{SelectedKeySize} 位）";
            HasError = true;
            return false;
        }

        if (SelectedMode != "ECB" && string.IsNullOrWhiteSpace(Iv))
        {
            StatusMessage = "✗ CBC 模式需要 IV 向量";
            HasError = true;
            return false;
        }

        if (SelectedMode != "ECB" && Iv.Length != 32)
        {
            StatusMessage = "✗ IV 长度应为 32 个十六进制字符（128 位）";
            HasError = true;
            return false;
        }

        HasError = false;
        return true;
    }

    private byte[] GetKeyBytes() => HexToBytes(Key);

    private byte[] GetIvBytes() => string.IsNullOrWhiteSpace(Iv) ? new byte[16] : HexToBytes(Iv);

    private CipherMode GetCipherMode() => SelectedMode switch
    {
        "ECB" => CipherMode.ECB,
        _ => CipherMode.CBC,
    };

    private PaddingMode GetPaddingMode() => SelectedPadding switch
    {
        "Zero" => PaddingMode.Zeros,
        "None" => PaddingMode.None,
        _ => PaddingMode.PKCS7,
    };

    private static byte[] HexToBytes(string hex)
    {
        hex = hex.Replace(" ", "").Replace("-", "");
        var bytes = new byte[hex.Length / 2];
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = System.Convert.ToByte(hex.Substring(i * 2, 2), 16);
        return bytes;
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

    #endregion
}
