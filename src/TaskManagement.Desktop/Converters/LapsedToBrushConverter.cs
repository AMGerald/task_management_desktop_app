using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TaskManagement.Desktop.Converters;

public sealed class LapsedToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? Brushes.Red : Brushes.Black;

    public object ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
