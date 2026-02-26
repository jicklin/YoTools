using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Input;

namespace YoTools.ViewModels.Tools;

/// <summary>
/// XML 工具使用的值转换器
/// </summary>
public static class XmlToolConverters
{
    public static readonly IValueConverter CopyableToCursor = new CopyableToCursorConverter();
    
    private class CopyableToCursorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is true ? new Cursor(StandardCursorType.Hand) : new Cursor(StandardCursorType.Ibeam);
        }
        
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
