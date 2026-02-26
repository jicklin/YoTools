using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class JsonToolViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _inputText = string.Empty;
    
    [ObservableProperty]
    private string _outputText = string.Empty;
    
    [ObservableProperty]
    private string _errorMessage = string.Empty;
    
    [ObservableProperty]
    private bool _hasError;
    
    [ObservableProperty]
    private int _indentSize = 2;
    
    partial void OnInputTextChanged(string value)
    {
        // 实时验证
        ValidateJson();
    }
    
    [RelayCommand]
    private void Format()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            OutputText = string.Empty;
            ErrorMessage = string.Empty;
            HasError = false;
            return;
        }
        
        try
        {
            var jsonDoc = JsonDocument.Parse(InputText);
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            OutputText = JsonSerializer.Serialize(jsonDoc.RootElement, options);
            ErrorMessage = "✓ JSON 格式化成功";
            HasError = false;
        }
        catch (JsonException ex)
        {
            ErrorMessage = $"✗ JSON 解析错误: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private void Compress()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            OutputText = string.Empty;
            return;
        }
        
        try
        {
            var jsonDoc = JsonDocument.Parse(InputText);
            OutputText = JsonSerializer.Serialize(jsonDoc.RootElement);
            ErrorMessage = "✓ JSON 压缩成功";
            HasError = false;
        }
        catch (JsonException ex)
        {
            ErrorMessage = $"✗ JSON 解析错误: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private void Validate()
    {
        ValidateJson();
    }
    
    private void ValidateJson()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            ErrorMessage = string.Empty;
            HasError = false;
            return;
        }
        
        try
        {
            JsonDocument.Parse(InputText);
            ErrorMessage = "✓ JSON 格式正确";
            HasError = false;
        }
        catch (JsonException ex)
        {
            ErrorMessage = $"✗ 第 {ex.LineNumber} 行: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private void Clear()
    {
        InputText = string.Empty;
        OutputText = string.Empty;
        ErrorMessage = string.Empty;
        HasError = false;
    }
    
    [RelayCommand]
    private void CopyOutput()
    {
        if (!string.IsNullOrEmpty(OutputText))
        {
            // TODO: 通过服务注入实现剪贴板功能
            ErrorMessage = "✓ 复制功能需要在运行时使用";
        }
    }
    
    [RelayCommand]
    private void UseOutput()
    {
        if (!string.IsNullOrEmpty(OutputText))
        {
            InputText = OutputText;
        }
    }
}
