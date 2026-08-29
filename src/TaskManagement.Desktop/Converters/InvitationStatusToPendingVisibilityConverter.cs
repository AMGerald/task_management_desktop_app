using System.Globalization;
using System.Windows;
using System.Windows.Data;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.Converters;

public sealed class InvitationStatusToPendingVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        => value is InvitationStatus.Pendiente ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
