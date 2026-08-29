using System.Windows;
using TaskManagement.Desktop.Application.Services;
using TaskManagement.Desktop.Services;
using TaskManagement.Desktop.ViewModels;

namespace TaskManagement.Desktop;

public partial class MainWindow : Window
{
    private readonly NavigationService _navigationService;
    private readonly SessionManager _sessionManager;
    private readonly ThemeService _themeService;

    public MainWindow(NavigationService navigationService, SessionManager sessionManager, ThemeService themeService)
    {
        InitializeComponent();

        _navigationService = navigationService;
        _sessionManager = sessionManager;
        _themeService = themeService;

        DataContext = sessionManager;

        navigationService.SetFrame(MainFrame);

        if (sessionManager.IsAuthenticated)
            navigationService.NavigateTo<ProjectsListViewModel>();
        else
            navigationService.NavigateTo<LoginViewModel>();

        StateChanged += MainWindow_StateChanged;
    }

    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        RootGrid.Margin = WindowState == WindowState.Maximized
            ? new Thickness(SystemParameters.WindowResizeBorderThickness.Left)
            : new Thickness(0);

        MaximizeRestoreButton.Content = WindowState == WindowState.Maximized ? "❐" : "□";
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeRestoreButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ProyectosButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo<ProjectsListViewModel>();
    }

    private void InvitacionesButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo<InvitationsViewModel>();
    }

    private void NotificacionesButton_Click(object sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo<NotificationsViewModel>();
    }

    private async void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        await _sessionManager.LogoutAsync();
        _navigationService.NavigateTo<LoginViewModel>();
    }

    private void ThemeToggleButton_Click(object sender, RoutedEventArgs e)
    {
        _themeService.Toggle();
    }
}
