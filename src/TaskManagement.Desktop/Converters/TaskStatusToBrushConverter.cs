using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using TaskManagement.Desktop.Contracts.Tasks;

namespace TaskManagement.Desktop.Converters;

public sealed class TaskStatusToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        => value switch
        {
            TaskItemStatus.Pendiente => new SolidColorBrush(Color.FromRgb(0x9E, 0x9E, 0x9E)),
            TaskItemStatus.EnProgreso => new SolidColorBrush(Color.FromRgb(0x1E, 0x88, 0xE5)),
            TaskItemStatus.Completado => new SolidColorBrush(Color.FromRgb(0x43, 0xA0, 0x47)),
            _ => Brushes.Black
        };

    public object ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
