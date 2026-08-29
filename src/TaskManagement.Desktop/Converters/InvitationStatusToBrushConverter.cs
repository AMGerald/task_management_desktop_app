using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.Converters;

public sealed class InvitationStatusToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        => value switch
        {
            InvitationStatus.Pendiente => new SolidColorBrush(Color.FromRgb(0xFB, 0x8C, 0x00)),
            InvitationStatus.Aceptada => new SolidColorBrush(Color.FromRgb(0x43, 0xA0, 0x47)),
            InvitationStatus.Rechazada => new SolidColorBrush(Color.FromRgb(0xE5, 0x39, 0x35)),
            _ => Brushes.Black
        };

    public object ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
