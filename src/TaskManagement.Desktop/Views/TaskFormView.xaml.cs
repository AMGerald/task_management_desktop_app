using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using TaskManagement.Desktop.Contracts.Tasks;
using TaskManagement.Desktop.ViewModels;

namespace TaskManagement.Desktop.Views;

public partial class TaskFormView : UserControl
{
    public TaskFormView()
    {
        InitializeComponent();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "¿Seguro que quieres eliminar esta tarea? Esta acción no se puede deshacer.",
            "Eliminar tarea",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        if (DataContext is TaskFormViewModel viewModel)
            viewModel.DeleteCommand.Execute(null);
    }

    private void SeleccionarArchivosButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not TaskFormViewModel viewModel)
            return;

        var dialog = new OpenFileDialog { Multiselect = true };
        if (dialog.ShowDialog() != true)
            return;

        foreach (var filePath in dialog.FileNames)
            viewModel.UploadAttachmentCommand.Execute(filePath);
    }

    private async void DownloadAttachmentButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not TaskFormViewModel viewModel)
            return;

        if (sender is not FrameworkElement { DataContext: TaskAttachmentItem attachment })
            return;

        var dialog = new SaveFileDialog { FileName = attachment.OriginalFileName };
        if (dialog.ShowDialog() != true)
            return;

        await viewModel.DownloadAttachmentAsync(attachment, dialog.FileName);
    }
}
