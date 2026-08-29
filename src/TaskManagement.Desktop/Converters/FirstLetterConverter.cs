using System.Globalization;
using System.Windows.Data;

namespace TaskManagement.Desktop.Converters;

public sealed class FirstLetterConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        => value is string { Length: > 0 } text ? char.ToUpper(text[0], culture).ToString() : "?";

    public object ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
