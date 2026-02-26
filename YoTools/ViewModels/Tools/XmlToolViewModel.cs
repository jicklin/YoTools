using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Input.Platform;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

/// <summary>
/// XML 语法高亮行中的一个片段（标签、属性名、属性值、文本等）
/// </summary>
public class XmlToken
{
    public string Text { get; set; } = string.Empty;
    public XmlTokenType Type { get; set; }
    
    public IBrush Foreground => Type switch
    {
        XmlTokenType.Tag => new SolidColorBrush(Color.Parse("#CC7832")),         // 橙色 - 标签
        XmlTokenType.AttributeName => new SolidColorBrush(Color.Parse("#BABABA")),  // 白色 - 属性名
        XmlTokenType.AttributeValue => new SolidColorBrush(Color.Parse("#6A8759")), // 绿色 - 属性值
        XmlTokenType.Text => new SolidColorBrush(Color.Parse("#A9B7C6")),           // 灰蓝 - 文本内容
        XmlTokenType.Comment => new SolidColorBrush(Color.Parse("#808080")),        // 灰色 - 注释
        XmlTokenType.CData => new SolidColorBrush(Color.Parse("#6897BB")),          // 蓝色 - CDATA
        XmlTokenType.Declaration => new SolidColorBrush(Color.Parse("#BBB529")),    // 黄色 - 声明
        XmlTokenType.Punctuation => new SolidColorBrush(Color.Parse("#A9B7C6")),    // 灰蓝 - 标点
        XmlTokenType.Namespace => new SolidColorBrush(Color.Parse("#9876AA")),      // 紫色 - 命名空间
        _ => new SolidColorBrush(Color.Parse("#A9B7C6"))
    };
    
    /// <summary>
    /// 是否允许单独复制（属性名和属性值可单独复制）
    /// </summary>
    public bool IsCopyable => Type is XmlTokenType.AttributeName 
        or XmlTokenType.AttributeValue 
        or XmlTokenType.Text 
        or XmlTokenType.Tag;
}

public enum XmlTokenType
{
    Tag,
    AttributeName,
    AttributeValue,
    Text,
    Comment,
    CData,
    Declaration,
    Punctuation,
    Namespace
}

/// <summary>
/// 表示一行语法高亮的 XML 内容
/// </summary>
public class XmlHighlightLine
{
    public ObservableCollection<XmlToken> Tokens { get; set; } = new();
    public int LineNumber { get; set; }
}

public partial class XmlToolViewModel : ViewModelBase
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
    private int _indentSize = 2;
    
    [ObservableProperty]
    private ObservableCollection<XmlHighlightLine> _highlightedLines = new();
    
    partial void OnIndentSizeChanged(int value)
    {
        if (!string.IsNullOrWhiteSpace(InputText))
            Format();
    }
    
    [RelayCommand]
    private void Format()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            OutputText = string.Empty;
            HighlightedLines.Clear();
            StatusMessage = string.Empty;
            HasError = false;
            return;
        }
        
        try
        {
            var doc = XDocument.Parse(InputText, LoadOptions.PreserveWhitespace);
            
            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = new string(' ', IndentSize),
                NewLineChars = "\n",
                OmitXmlDeclaration = !InputText.TrimStart().StartsWith("<?xml", StringComparison.OrdinalIgnoreCase)
            };
            
            var sb = new StringBuilder();
            using (var writer = XmlWriter.Create(sb, settings))
            {
                doc.WriteTo(writer);
            }
            
            OutputText = sb.ToString();
            BuildHighlightedLines(OutputText);
            StatusMessage = $"✓ XML 格式化成功（{OutputText.Length} 字符，{HighlightedLines.Count} 行）";
            HasError = false;
        }
        catch (XmlException ex)
        {
            StatusMessage = $"✗ XML 解析错误 (行 {ex.LineNumber}, 列 {ex.LinePosition}): {ex.Message}";
            HasError = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 格式化失败: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private void Compress()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            OutputText = string.Empty;
            HighlightedLines.Clear();
            return;
        }
        
        try
        {
            var doc = XDocument.Parse(InputText);
            var settings = new XmlWriterSettings
            {
                Indent = false,
                OmitXmlDeclaration = !InputText.TrimStart().StartsWith("<?xml", StringComparison.OrdinalIgnoreCase)
            };
            
            var sb = new StringBuilder();
            using (var writer = XmlWriter.Create(sb, settings))
            {
                doc.WriteTo(writer);
            }
            
            OutputText = sb.ToString();
            BuildHighlightedLines(OutputText);
            StatusMessage = $"✓ XML 压缩成功（{OutputText.Length} 字符）";
            HasError = false;
        }
        catch (XmlException ex)
        {
            StatusMessage = $"✗ XML 解析错误: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            StatusMessage = string.Empty;
            HasError = false;
            return;
        }
        
        try
        {
            XDocument.Parse(InputText);
            StatusMessage = "✓ XML 格式正确";
            HasError = false;
        }
        catch (XmlException ex)
        {
            StatusMessage = $"✗ 第 {ex.LineNumber} 行, 第 {ex.LinePosition} 列: {ex.Message}";
            HasError = true;
        }
    }
    
    [RelayCommand]
    private void Clear()
    {
        InputText = string.Empty;
        OutputText = string.Empty;
        HighlightedLines.Clear();
        StatusMessage = string.Empty;
        HasError = false;
    }
    
    [RelayCommand]
    private async Task CopyOutput()
    {
        if (string.IsNullOrEmpty(OutputText))
        {
            StatusMessage = "⚠ 没有可复制的内容";
            return;
        }
        
        try
        {
            var clipboard = GetClipboard();
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(OutputText);
                StatusMessage = "✓ 已复制格式化结果到剪贴板";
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
    private async Task CopyToken(XmlToken? token)
    {
        if (token == null || string.IsNullOrEmpty(token.Text))
            return;
        
        try
        {
            var clipboard = GetClipboard();
            if (clipboard != null)
            {
                // 对属性值，去掉引号复制纯值
                var textToCopy = token.Type == XmlTokenType.AttributeValue
                    ? token.Text.Trim('"', '\'')
                    : token.Text;
                
                await clipboard.SetTextAsync(textToCopy);
                StatusMessage = $"✓ 已复制: {(textToCopy.Length > 50 ? textToCopy[..50] + "..." : textToCopy)}";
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
    private void UseOutput()
    {
        if (!string.IsNullOrEmpty(OutputText))
        {
            InputText = OutputText;
        }
    }
    
    /// <summary>
    /// 将格式化后的 XML 文本解析为语法高亮行
    /// </summary>
    private void BuildHighlightedLines(string xml)
    {
        HighlightedLines.Clear();
        
        var lines = xml.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            var line = new XmlHighlightLine { LineNumber = i + 1 };
            TokenizeLine(lines[i], line.Tokens);
            HighlightedLines.Add(line);
        }
    }
    
    /// <summary>
    /// 将一行 XML 文本解析为 token 序列
    /// </summary>
    private void TokenizeLine(string text, ObservableCollection<XmlToken> tokens)
    {
        int pos = 0;
        while (pos < text.Length)
        {
            if (text[pos] == '<')
            {
                // 注释
                if (pos + 3 < text.Length && text.Substring(pos, 4) == "<!--")
                {
                    var end = text.IndexOf("-->", pos, StringComparison.Ordinal);
                    if (end >= 0)
                    {
                        tokens.Add(new XmlToken { Text = text.Substring(pos, end - pos + 3), Type = XmlTokenType.Comment });
                        pos = end + 3;
                    }
                    else
                    {
                        tokens.Add(new XmlToken { Text = text[pos..], Type = XmlTokenType.Comment });
                        pos = text.Length;
                    }
                    continue;
                }
                
                // CDATA
                if (pos + 8 < text.Length && text.Substring(pos, 9) == "<![CDATA[")
                {
                    var end = text.IndexOf("]]>", pos, StringComparison.Ordinal);
                    if (end >= 0)
                    {
                        tokens.Add(new XmlToken { Text = text.Substring(pos, end - pos + 3), Type = XmlTokenType.CData });
                        pos = end + 3;
                    }
                    else
                    {
                        tokens.Add(new XmlToken { Text = text[pos..], Type = XmlTokenType.CData });
                        pos = text.Length;
                    }
                    continue;
                }
                
                // XML 声明 <?xml ... ?>
                if (pos + 1 < text.Length && text[pos + 1] == '?')
                {
                    var end = text.IndexOf("?>", pos, StringComparison.Ordinal);
                    if (end >= 0)
                    {
                        tokens.Add(new XmlToken { Text = text.Substring(pos, end - pos + 2), Type = XmlTokenType.Declaration });
                        pos = end + 2;
                    }
                    else
                    {
                        tokens.Add(new XmlToken { Text = text[pos..], Type = XmlTokenType.Declaration });
                        pos = text.Length;
                    }
                    continue;
                }
                
                // 普通标签
                ParseTag(text, ref pos, tokens);
            }
            else
            {
                // 文本内容
                var nextTag = text.IndexOf('<', pos);
                if (nextTag < 0) nextTag = text.Length;
                
                var content = text[pos..nextTag];
                if (!string.IsNullOrEmpty(content))
                {
                    tokens.Add(new XmlToken { Text = content, Type = XmlTokenType.Text });
                }
                pos = nextTag;
            }
        }
    }
    
    /// <summary>
    /// 解析一个 XML 标签为 token 序列
    /// </summary>
    private void ParseTag(string text, ref int pos, ObservableCollection<XmlToken> tokens)
    {
        // < 或 </
        if (pos + 1 < text.Length && text[pos + 1] == '/')
        {
            tokens.Add(new XmlToken { Text = "</", Type = XmlTokenType.Punctuation });
            pos += 2;
        }
        else
        {
            tokens.Add(new XmlToken { Text = "<", Type = XmlTokenType.Punctuation });
            pos += 1;
        }
        
        // 跳过空白
        SkipWhitespace(text, ref pos, tokens);
        
        // 标签名
        var tagStart = pos;
        while (pos < text.Length && !char.IsWhiteSpace(text[pos]) && text[pos] != '>' && text[pos] != '/')
        {
            pos++;
        }
        
        if (pos > tagStart)
        {
            var tagName = text[tagStart..pos];
            
            // 检查是否包含命名空间前缀
            var colonIndex = tagName.IndexOf(':');
            if (colonIndex > 0)
            {
                tokens.Add(new XmlToken { Text = tagName[..(colonIndex + 1)], Type = XmlTokenType.Namespace });
                tokens.Add(new XmlToken { Text = tagName[(colonIndex + 1)..], Type = XmlTokenType.Tag });
            }
            else
            {
                tokens.Add(new XmlToken { Text = tagName, Type = XmlTokenType.Tag });
            }
        }
        
        // 解析属性
        while (pos < text.Length && text[pos] != '>' && !(text[pos] == '/' && pos + 1 < text.Length && text[pos + 1] == '>'))
        {
            SkipWhitespace(text, ref pos, tokens);
            
            if (pos >= text.Length || text[pos] == '>' || (text[pos] == '/' && pos + 1 < text.Length && text[pos + 1] == '>'))
                break;
            
            // 属性名
            var attrStart = pos;
            while (pos < text.Length && text[pos] != '=' && !char.IsWhiteSpace(text[pos]) && text[pos] != '>' && text[pos] != '/')
            {
                pos++;
            }
            
            if (pos > attrStart)
            {
                var attrName = text[attrStart..pos];
                var attrColonIndex = attrName.IndexOf(':');
                if (attrColonIndex > 0)
                {
                    tokens.Add(new XmlToken { Text = attrName[..(attrColonIndex + 1)], Type = XmlTokenType.Namespace });
                    tokens.Add(new XmlToken { Text = attrName[(attrColonIndex + 1)..], Type = XmlTokenType.AttributeName });
                }
                else
                {
                    tokens.Add(new XmlToken { Text = attrName, Type = XmlTokenType.AttributeName });
                }
            }
            
            SkipWhitespace(text, ref pos, tokens);
            
            // =
            if (pos < text.Length && text[pos] == '=')
            {
                tokens.Add(new XmlToken { Text = "=", Type = XmlTokenType.Punctuation });
                pos++;
            }
            
            SkipWhitespace(text, ref pos, tokens);
            
            // 属性值（带引号）
            if (pos < text.Length && (text[pos] == '"' || text[pos] == '\''))
            {
                var quote = text[pos];
                var valEnd = text.IndexOf(quote, pos + 1);
                if (valEnd >= 0)
                {
                    tokens.Add(new XmlToken { Text = text[pos..(valEnd + 1)], Type = XmlTokenType.AttributeValue });
                    pos = valEnd + 1;
                }
                else
                {
                    tokens.Add(new XmlToken { Text = text[pos..], Type = XmlTokenType.AttributeValue });
                    pos = text.Length;
                }
            }
        }
        
        // /> 或 >
        if (pos < text.Length)
        {
            if (text[pos] == '/' && pos + 1 < text.Length && text[pos + 1] == '>')
            {
                tokens.Add(new XmlToken { Text = "/>", Type = XmlTokenType.Punctuation });
                pos += 2;
            }
            else if (text[pos] == '>')
            {
                tokens.Add(new XmlToken { Text = ">", Type = XmlTokenType.Punctuation });
                pos += 1;
            }
        }
    }
    
    private void SkipWhitespace(string text, ref int pos, ObservableCollection<XmlToken> tokens)
    {
        var start = pos;
        while (pos < text.Length && char.IsWhiteSpace(text[pos]))
            pos++;
        if (pos > start)
        {
            tokens.Add(new XmlToken { Text = text[start..pos], Type = XmlTokenType.Punctuation });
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
