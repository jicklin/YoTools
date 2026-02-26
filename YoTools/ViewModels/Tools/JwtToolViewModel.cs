using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class JwtToolViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _jwtInput = string.Empty;
    
    [ObservableProperty]
    private string _headerJson = string.Empty;
    
    [ObservableProperty]
    private string _payloadJson = string.Empty;
    
    [ObservableProperty]
    private string _signature = string.Empty;
    
    [ObservableProperty]
    private string _statusMessage = string.Empty;
    
    [ObservableProperty]
    private bool _hasError;
    
    [ObservableProperty]
    private DateTime? _issuedAt;
    
    [ObservableProperty]
    private DateTime? _expiresAt;
    
    [ObservableProperty]
    private bool _isExpired;
    
    [ObservableProperty]
    private string _algorithm = string.Empty;
    
    [ObservableProperty]
    private string _issuer = string.Empty;
    
    [ObservableProperty]
    private string _subject = string.Empty;
    
    partial void OnJwtInputChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            Decode();
        }
    }
    
    [RelayCommand]
    private void Decode()
    {
        if (string.IsNullOrWhiteSpace(JwtInput))
        {
            ClearResults();
            return;
        }
        
        try
        {
            var token = JwtInput.Trim();
            var parts = token.Split('.');
            
            if (parts.Length != 3)
            {
                StatusMessage = "✗ 无效的 JWT 格式：JWT 必须包含三个部分（Header.Payload.Signature）";
                HasError = true;
                return;
            }
            
            // 解码 Header
            var headerBytes = DecodeBase64Url(parts[0]);
            var headerText = Encoding.UTF8.GetString(headerBytes);
            HeaderJson = FormatJson(headerText);
            
            // 解码 Payload
            var payloadBytes = DecodeBase64Url(parts[1]);
            var payloadText = Encoding.UTF8.GetString(payloadBytes);
            PayloadJson = FormatJson(payloadText);
            
            // Signature（Base64Url编码）
            Signature = parts[2];
            
            // 解析常用字段
            ParseClaims(payloadText, headerText);
            
            StatusMessage = IsExpired 
                ? "✗ JWT 已过期" 
                : "✓ JWT 解码成功";
            HasError = IsExpired;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 解码失败: {ex.Message}";
            HasError = true;
        }
    }
    
    private void ParseClaims(string payloadText, string headerText)
    {
        try
        {
            // 解析Header
            using var headerDoc = JsonDocument.Parse(headerText);
            if (headerDoc.RootElement.TryGetProperty("alg", out var algElement))
            {
                Algorithm = algElement.GetString() ?? "";
            }
            
            // 解析Payload
            using var payloadDoc = JsonDocument.Parse(payloadText);
            var root = payloadDoc.RootElement;
            
            // iat - Issued At
            if (root.TryGetProperty("iat", out var iatElement) && iatElement.TryGetInt64(out var iat))
            {
                IssuedAt = DateTimeOffset.FromUnixTimeSeconds(iat).LocalDateTime;
            }
            
            // exp - Expiration
            if (root.TryGetProperty("exp", out var expElement) && expElement.TryGetInt64(out var exp))
            {
                ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(exp).LocalDateTime;
                IsExpired = ExpiresAt < DateTime.Now;
            }
            else
            {
                IsExpired = false;
            }
            
            // iss - Issuer
            if (root.TryGetProperty("iss", out var issElement))
            {
                Issuer = issElement.GetString() ?? "";
            }
            
            // sub - Subject
            if (root.TryGetProperty("sub", out var subElement))
            {
                Subject = subElement.GetString() ?? "";
            }
        }
        catch
        {
            // 解析claims失败不影响主要功能
        }
    }
    
    private byte[] DecodeBase64Url(string input)
    {
        // 移除可能的空白字符
        input = input.Trim();
        
        // 替换URL安全字符
        var base64 = input.Replace('-', '+').Replace('_', '/');
        
        // 添加填充
        var padding = (4 - base64.Length % 4) % 4;
        base64 += new string('=', padding);
        
        return Convert.FromBase64String(base64);
    }
    
    private string FormatJson(string json)
    {
        try
        {
            var doc = JsonDocument.Parse(json);
            return JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }
        catch
        {
            return json;
        }
    }
    
    private void ClearResults()
    {
        HeaderJson = string.Empty;
        PayloadJson = string.Empty;
        Signature = string.Empty;
        StatusMessage = string.Empty;
        HasError = false;
        IssuedAt = null;
        ExpiresAt = null;
        IsExpired = false;
        Algorithm = string.Empty;
        Issuer = string.Empty;
        Subject = string.Empty;
    }
    
    [RelayCommand]
    private void Clear()
    {
        JwtInput = string.Empty;
        ClearResults();
    }
    
    [RelayCommand]
    private void CopyHeader()
    {
        if (!string.IsNullOrEmpty(HeaderJson))
        {
            StatusMessage = "✓ 复制功能需要在运行时使用";
        }
    }
    
    [RelayCommand]
    private void CopyPayload()
    {
        if (!string.IsNullOrEmpty(PayloadJson))
        {
            StatusMessage = "✓ 复制功能需要在运行时使用";
        }
    }
}
