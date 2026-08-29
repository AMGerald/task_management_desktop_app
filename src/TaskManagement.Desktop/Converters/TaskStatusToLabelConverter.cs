using System.Globalization;
using System.Windows.Data;
using TaskManagement.Desktop.Contracts.Tasks;

namespace TaskManagement.Desktop.Converters;

public sealed class TaskStatusToLabelConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        => value switch
        {
            TaskItemStatus.Pendiente => "Pendiente",
            TaskItemStatus.EnProgreso => "En progreso",
            TaskItemStatus.Completado => "Completado",
            _ => string.Empty
        };

    public object ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
