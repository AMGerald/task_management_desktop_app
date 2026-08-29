using System.Windows;
using System.Windows.Controls;
using TaskManagement.Desktop.ViewModels;

namespace TaskManagement.Desktop.Views;

public partial class ProjectDetailView : UserControl
{
    public ProjectDetailView()
    {
        InitializeComponent();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "¿Seguro que quieres eliminar este proyecto? Esta acción no se puede deshacer.",
            "Eliminar proyecto",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        if (DataContext is ProjectDetailViewModel viewModel)
            viewModel.DeleteCommand.Execute(null);
    }
}
