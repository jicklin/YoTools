using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;
using ZXing.SkiaSharp.Rendering;

namespace YoTools.ViewModels.Tools;

public partial class QrCodeToolViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _inputText = string.Empty;
    
    [ObservableProperty]
    private string _decodedText = string.Empty;
    
    [ObservableProperty]
    private string _statusMessage = string.Empty;
    
    [ObservableProperty]
    private bool _hasError;
    
    [ObservableProperty]
    private Bitmap? _qrCodeImage;
    
    [ObservableProperty]
    private int _qrCodeSize = 300;
    
    [ObservableProperty]
    private string _selectedErrorCorrection = "M";
    
    public string[] AvailableErrorCorrections { get; } = { "L", "M", "Q", "H" };
    
    partial void OnInputTextChanged(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            GenerateQrCode();
        }
    }
    
    [RelayCommand]
    private void GenerateQrCode()
    {
        if (string.IsNullOrEmpty(InputText))
        {
            QrCodeImage = null;
            StatusMessage = string.Empty;
            return;
        }
        
        try
        {
            var writer = new BarcodeWriter<SKBitmap>
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new EncodingOptions
                {
                    Width = QrCodeSize,
                    Height = QrCodeSize,
                    Margin = 2
                },
                Renderer = new SKBitmapRenderer()
            };
            
            using var skBitmap = writer.Write(InputText);
            using var image = SKImage.FromBitmap(skBitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = new MemoryStream(data.ToArray());
            
            QrCodeImage = new Bitmap(stream);
            StatusMessage = $"✓ 二维码生成成功 ({InputText.Length} 字符)";
            HasError = false;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 生成失败: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private async Task SaveQrCode()
    {
        if (QrCodeImage == null)
        {
            StatusMessage = "请先生成二维码";
            return;
        }
        
        try
        {
            var topLevel = Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
                ? desktop.MainWindow
                : null;
            
            if (topLevel != null)
            {
                var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = "保存二维码",
                    DefaultExtension = "png",
                    SuggestedFileName = "qrcode.png",
                    FileTypeChoices = new[]
                    {
                        new FilePickerFileType("PNG Image") { Patterns = new[] { "*.png" } }
                    }
                });
                
                if (file != null)
                {
                    await using var stream = await file.OpenWriteAsync();
                    QrCodeImage.Save(stream);
                    StatusMessage = "✓ 二维码已保存";
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 保存失败: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private async Task LoadAndDecodeImage()
    {
        try
        {
            var topLevel = Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
                ? desktop.MainWindow
                : null;
            
            if (topLevel != null)
            {
                var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "选择二维码图片",
                    AllowMultiple = false,
                    FileTypeFilter = new[]
                    {
                        new FilePickerFileType("Images") { Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.bmp" } }
                    }
                });
                
                if (files.Count > 0)
                {
                    await using var stream = await files[0].OpenReadAsync();
                    using var memoryStream = new MemoryStream();
                    await stream.CopyToAsync(memoryStream);
                    memoryStream.Position = 0;
                    
                    using var skBitmap = SKBitmap.Decode(memoryStream);
                    
                    var luminanceSource = new SKBitmapLuminanceSource(skBitmap);
                    var binaryBitmap = new ZXing.BinaryBitmap(new ZXing.Common.HybridBinarizer(luminanceSource));
                    var reader = new ZXing.MultiFormatReader();
                    
                    var result = reader.decode(binaryBitmap);
                    
                    if (result != null)
                    {
                        DecodedText = result.Text;
                        StatusMessage = $"✓ 识别成功: {result.BarcodeFormat}";
                        HasError = false;
                    }
                    else
                    {
                        StatusMessage = "✗ 未能识别二维码";
                        HasError = true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 识别失败: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private void Clear()
    {
        InputText = string.Empty;
        DecodedText = string.Empty;
        QrCodeImage = null;
        StatusMessage = string.Empty;
        HasError = false;
    }
    
    [RelayCommand]
    private void CopyDecoded()
    {
        if (!string.IsNullOrEmpty(DecodedText))
        {
            StatusMessage = "✓ 复制功能需要在运行时使用";
        }
    }
    
    [RelayCommand]
    private void UseDecodedAsInput()
    {
        if (!string.IsNullOrEmpty(DecodedText))
        {
            InputText = DecodedText;
        }
    }
}
