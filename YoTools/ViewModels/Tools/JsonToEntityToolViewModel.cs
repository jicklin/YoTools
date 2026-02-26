using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class JsonToEntityToolViewModel : ViewModelBase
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
    private string _rootClassName = "RootEntity";

    [ObservableProperty]
    private string _selectedLanguage = "C#";

    public string[] AvailableLanguages { get; } = { "C#", "Java", "Kotlin", "TypeScript" };

    partial void OnSelectedLanguageChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(InputText))
            Convert();
    }

    [RelayCommand]
    private void Convert()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            OutputText = string.Empty;
            StatusMessage = string.Empty;
            HasError = false;
            return;
        }

        try
        {
            var doc = JsonDocument.Parse(InputText);
            var classes = new Dictionary<string, List<PropertyInfo>>();

            ParseElement(doc.RootElement, RootClassName, classes);

            OutputText = SelectedLanguage switch
            {
                "C#" => GenerateCSharp(classes),
                "Java" => GenerateJava(classes),
                "Kotlin" => GenerateKotlin(classes),
                "TypeScript" => GenerateTypeScript(classes),
                _ => GenerateCSharp(classes)
            };

            StatusMessage = $"✓ 生成成功，共 {classes.Count} 个类";
            HasError = false;
        }
        catch (JsonException ex)
        {
            StatusMessage = $"✗ JSON 解析错误: {ex.Message}";
            HasError = true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 生成失败: {ex.Message}";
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
    private void Clear()
    {
        InputText = string.Empty;
        OutputText = string.Empty;
        StatusMessage = string.Empty;
        HasError = false;
    }

    #region JSON 解析

    private class PropertyInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsArray { get; set; }
        public bool IsNullable { get; set; }
    }

    private void ParseElement(JsonElement element, string className, Dictionary<string, List<PropertyInfo>> classes)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var properties = new List<PropertyInfo>();

            foreach (var prop in element.EnumerateObject())
            {
                var propInfo = new PropertyInfo { Name = prop.Name };

                switch (prop.Value.ValueKind)
                {
                    case JsonValueKind.String:
                        propInfo.Type = "string";
                        break;
                    case JsonValueKind.Number:
                        propInfo.Type = prop.Value.TryGetInt64(out _) ? "long" : "double";
                        break;
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        propInfo.Type = "bool";
                        break;
                    case JsonValueKind.Null:
                        propInfo.Type = "string";
                        propInfo.IsNullable = true;
                        break;
                    case JsonValueKind.Object:
                        var childClass = ToPascalCase(prop.Name);
                        propInfo.Type = childClass;
                        ParseElement(prop.Value, childClass, classes);
                        break;
                    case JsonValueKind.Array:
                        propInfo.IsArray = true;
                        propInfo.Type = InferArrayType(prop.Value, ToPascalCase(prop.Name) + "Item", classes);
                        break;
                }

                properties.Add(propInfo);
            }

            classes[className] = properties;
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            // Root is array - parse first element
            var properties = new List<PropertyInfo>();
            foreach (var item in element.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object)
                {
                    ParseElement(item, className, classes);
                    return;
                }
                break;
            }
            classes[className] = properties;
        }
    }

    private string InferArrayType(JsonElement array, string itemClassName, Dictionary<string, List<PropertyInfo>> classes)
    {
        foreach (var item in array.EnumerateArray())
        {
            return item.ValueKind switch
            {
                JsonValueKind.String => "string",
                JsonValueKind.Number => item.TryGetInt64(out _) ? "long" : "double",
                JsonValueKind.True or JsonValueKind.False => "bool",
                JsonValueKind.Object => ParseObjectAndReturn(item, itemClassName, classes),
                _ => "object"
            };
        }
        return "object";
    }

    private string ParseObjectAndReturn(JsonElement element, string className, Dictionary<string, List<PropertyInfo>> classes)
    {
        ParseElement(element, className, classes);
        return className;
    }

    #endregion

    #region 代码生成

    private string GenerateCSharp(Dictionary<string, List<PropertyInfo>> classes)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using System.Text.Json.Serialization;");
        sb.AppendLine();

        foreach (var (className, properties) in classes)
        {
            sb.AppendLine($"public class {className}");
            sb.AppendLine("{");
            foreach (var prop in properties)
            {
                var csType = MapCSharpType(prop);
                var propName = ToPascalCase(prop.Name);
                sb.AppendLine($"    [JsonPropertyName(\"{prop.Name}\")]");
                sb.AppendLine($"    public {csType} {propName} {{ get; set; }}");
                sb.AppendLine();
            }
            sb.AppendLine("}");
            sb.AppendLine();
        }
        return sb.ToString().TrimEnd();
    }

    private string GenerateJava(Dictionary<string, List<PropertyInfo>> classes)
    {
        var sb = new StringBuilder();
        foreach (var (className, properties) in classes)
        {
            sb.AppendLine($"public class {className} {{");
            sb.AppendLine();
            // fields
            foreach (var prop in properties)
            {
                var javaType = MapJavaType(prop);
                var fieldName = ToCamelCase(prop.Name);
                sb.AppendLine($"    @JsonProperty(\"{prop.Name}\")");
                sb.AppendLine($"    private {javaType} {fieldName};");
                sb.AppendLine();
            }
            // getters & setters
            foreach (var prop in properties)
            {
                var javaType = MapJavaType(prop);
                var fieldName = ToCamelCase(prop.Name);
                var pascalName = ToPascalCase(prop.Name);
                sb.AppendLine($"    public {javaType} get{pascalName}() {{ return {fieldName}; }}");
                sb.AppendLine($"    public void set{pascalName}({javaType} {fieldName}) {{ this.{fieldName} = {fieldName}; }}");
                sb.AppendLine();
            }
            sb.AppendLine("}");
            sb.AppendLine();
        }
        return sb.ToString().TrimEnd();
    }

    private string GenerateKotlin(Dictionary<string, List<PropertyInfo>> classes)
    {
        var sb = new StringBuilder();
        foreach (var (className, properties) in classes)
        {
            sb.Append($"data class {className}(");
            sb.AppendLine();
            for (int i = 0; i < properties.Count; i++)
            {
                var prop = properties[i];
                var ktType = MapKotlinType(prop);
                var fieldName = ToCamelCase(prop.Name);
                var comma = i < properties.Count - 1 ? "," : "";
                sb.AppendLine($"    @JsonProperty(\"{prop.Name}\")");
                sb.AppendLine($"    val {fieldName}: {ktType}{comma}");
            }
            sb.AppendLine(")");
            sb.AppendLine();
        }
        return sb.ToString().TrimEnd();
    }

    private string GenerateTypeScript(Dictionary<string, List<PropertyInfo>> classes)
    {
        var sb = new StringBuilder();
        foreach (var (className, properties) in classes)
        {
            sb.AppendLine($"export interface {className} {{");
            foreach (var prop in properties)
            {
                var tsType = MapTypeScriptType(prop);
                var nullable = prop.IsNullable ? "?" : "";
                sb.AppendLine($"    {prop.Name}{nullable}: {tsType};");
            }
            sb.AppendLine("}");
            sb.AppendLine();
        }
        return sb.ToString().TrimEnd();
    }

    #endregion

    #region 类型映射

    private string MapCSharpType(PropertyInfo prop)
    {
        var baseType = prop.Type switch
        {
            "string" => "string",
            "long" => "long",
            "double" => "double",
            "bool" => "bool",
            "object" => "object",
            _ => prop.Type
        };
        if (prop.IsArray) return $"List<{baseType}>";
        if (prop.IsNullable && baseType is "long" or "double" or "bool") return $"{baseType}?";
        if (prop.IsNullable) return $"{baseType}?";
        return baseType;
    }

    private string MapJavaType(PropertyInfo prop)
    {
        var baseType = prop.Type switch
        {
            "string" => "String",
            "long" => "Long",
            "double" => "Double",
            "bool" => "Boolean",
            "object" => "Object",
            _ => prop.Type
        };
        return prop.IsArray ? $"List<{baseType}>" : baseType;
    }

    private string MapKotlinType(PropertyInfo prop)
    {
        var baseType = prop.Type switch
        {
            "string" => "String",
            "long" => "Long",
            "double" => "Double",
            "bool" => "Boolean",
            "object" => "Any",
            _ => prop.Type
        };
        var nullable = prop.IsNullable ? "?" : "";
        return prop.IsArray ? $"List<{baseType}>{nullable}" : $"{baseType}{nullable}";
    }

    private string MapTypeScriptType(PropertyInfo prop)
    {
        var baseType = prop.Type switch
        {
            "string" => "string",
            "long" or "double" => "number",
            "bool" => "boolean",
            "object" => "any",
            _ => prop.Type
        };
        return prop.IsArray ? $"{baseType}[]" : baseType;
    }

    #endregion

    #region 命名转换

    private static string ToPascalCase(string name)
    {
        if (string.IsNullOrEmpty(name)) return name;
        var parts = name.Split('_', '-', ' ');
        return string.Join("", parts.Select(p =>
            p.Length > 0 ? char.ToUpper(p[0]) + p[1..] : p));
    }

    private static string ToCamelCase(string name)
    {
        var pascal = ToPascalCase(name);
        if (pascal.Length == 0) return pascal;
        return char.ToLower(pascal[0]) + pascal[1..];
    }

    #endregion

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
