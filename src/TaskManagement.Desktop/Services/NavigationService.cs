using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Desktop.Application.Abstractions;

namespace TaskManagement.Desktop.Services;

public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private Frame? _frame;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    internal void SetFrame(Frame frame)
    {
        _frame = frame;
    }

    public void NavigateTo<TViewModel>() where TViewModel : class
    {
        Navigate<TViewModel>(parameter: null);
    }

    public void NavigateTo<TViewModel>(object parameter) where TViewModel : class
    {
        Navigate<TViewModel>(parameter);
    }

    private void Navigate<TViewModel>(object? parameter) where TViewModel : class
    {
        if (_frame is null)
            throw new InvalidOperationException("NavigationService no tiene un Frame asignado todavía.");

        var viewModel = _serviceProvider.GetRequiredService<TViewModel>();

        if (parameter is not null && viewModel is INavigationAware navigationAware)
            navigationAware.OnNavigatedTo(parameter);

        var viewTypeName = typeof(TViewModel).FullName!
            .Replace("ViewModels", "Views")
            .Replace("ViewModel", "View");

        var viewType = typeof(TViewModel).Assembly.GetType(viewTypeName)
            ?? throw new InvalidOperationException($"No se encontró la vista '{viewTypeName}' para '{typeof(TViewModel).Name}'.");

        var view = (FrameworkElement)ActivatorUtilities.CreateInstance(_serviceProvider, viewType);
        view.DataContext = viewModel;

        _frame.Navigate(view);
    }
}
