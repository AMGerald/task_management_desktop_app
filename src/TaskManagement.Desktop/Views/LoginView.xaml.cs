using System.Windows;
using System.Windows.Controls;
using TaskManagement.Desktop.ViewModels;

namespace TaskManagement.Desktop.Views;

public partial class LoginView : UserControl
{
    private bool _isPasswordVisible;

    public LoginView()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        var password = _isPasswordVisible ? PasswordTextBox.Text : PasswordBox.Password;

        if (DataContext is LoginViewModel viewModel)
            viewModel.LoginCommand.Execute(password);
    }

    private void TogglePasswordButton_Click(object sender, RoutedEventArgs e)
    {
        _isPasswordVisible = !_isPasswordVisible;

        if (_isPasswordVisible)
        {
            PasswordTextBox.Text = PasswordBox.Password;
            PasswordTextBox.Visibility = Visibility.Visible;
            PasswordBox.Visibility = Visibility.Collapsed;
            TogglePasswordButton.Content = "Ocultar";
        }
        else
        {
            PasswordBox.Password = PasswordTextBox.Text;
            PasswordBox.Visibility = Visibility.Visible;
            PasswordTextBox.Visibility = Visibility.Collapsed;
            TogglePasswordButton.Content = "Mostrar";
        }
    }
}
