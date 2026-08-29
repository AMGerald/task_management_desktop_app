using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Application.Services;

namespace TaskManagement.Desktop.ViewModels;

public sealed partial class LoginViewModel : ObservableObject
{
    private readonly SessionManager _sessionManager;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isBusy;

    public LoginViewModel(SessionManager sessionManager, INavigationService navigationService)
    {
        _sessionManager = sessionManager;
        _navigationService = navigationService;
    }

    [RelayCommand]
    private async Task LoginAsync(string password)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await _sessionManager.LoginAsync(Email, password);
            _navigationService.NavigateTo<ProjectsListViewModel>();
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception)
        {
            ErrorMessage = "No se pudo conectar con el servidor.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
