using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace YoTools.ViewModels.Tools;

/// <summary>
/// Diff类型到颜色的转换器
/// </summary>
public class DiffTypeToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DiffType type)
        {
            return type switch
            {
                DiffType.Added => new SolidColorBrush(Color.Parse("#499C54")),
                DiffType.Removed => new SolidColorBrush(Color.Parse("#F44747")),
                _ => new SolidColorBrush(Color.Parse("#808080"))
            };
        }
        return new SolidColorBrush(Color.Parse("#808080"));
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
