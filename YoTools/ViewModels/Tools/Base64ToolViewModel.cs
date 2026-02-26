using System;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class Base64ToolViewModel : ViewModelBase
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
    private string _selectedEncoding = "UTF-8";
    
    public string[] AvailableEncodings { get; } = { "UTF-8", "ASCII", "GBK", "GB2312" };
    
    private Encoding GetEncoding()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return SelectedEncoding switch
        {
            "ASCII" => Encoding.ASCII,
            "GBK" => Encoding.GetEncoding("GBK"),
            "GB2312" => Encoding.GetEncoding("GB2312"),
            _ => Encoding.UTF8
        };
    }
    
    [RelayCommand]
    private void Encode()
    {
        if (string.IsNullOrEmpty(InputText))
        {
            OutputText = string.Empty;
            StatusMessage = string.Empty;
            HasError = false;
            return;
        }
        
        try
        {
            var encoding = GetEncoding();
            var bytes = encoding.GetBytes(InputText);
            OutputText = Convert.ToBase64String(bytes);
            StatusMessage = $"✓ 编码成功，输出 {OutputText.Length} 个字符";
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
            HasError = false;
            return;
        }
        
        try
        {
            // 清理输入中的空白字符
            var cleanInput = InputText.Trim().Replace("\n", "").Replace("\r", "").Replace(" ", "");
            var bytes = Convert.FromBase64String(cleanInput);
            var encoding = GetEncoding();
            OutputText = encoding.GetString(bytes);
            StatusMessage = $"✓ 解码成功，输出 {OutputText.Length} 个字符";
            HasError = false;
        }
        catch (FormatException)
        {
            StatusMessage = "✗ 解码失败: 输入不是有效的 Base64 字符串";
            HasError = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 解码失败: {ex.Message}";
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
    
    [RelayCommand]
    private void Swap()
    {
        (InputText, OutputText) = (OutputText, InputText);
    }
    
    [RelayCommand]
    private void CopyOutput()
    {
        if (!string.IsNullOrEmpty(OutputText))
        {
            // TODO: 通过服务注入实现剪贴板功能
            StatusMessage = "✓ 复制功能需要在运行时使用";
        }
    }
}
