using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Application.Services;
using TaskManagement.Desktop.Infrastructure;
using TaskManagement.Desktop.Services;
using TaskManagement.Desktop.ViewModels;

namespace TaskManagement.Desktop;

public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .UseSerilog((context, services, loggerConfiguration) =>
                loggerConfiguration.ReadFrom.Configuration(context.Configuration))
            .ConfigureAppConfiguration((_, config) =>
            {
                config.SetBasePath(AppContext.BaseDirectory);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);
            })
            .ConfigureServices((context, services) =>
            {
                TaskManagement.Desktop.Application.DependencyInjection.AddApplication(services);
                services.AddInfrastructure(context.Configuration);

                services.AddSingleton<NavigationService>();
                services.AddSingleton<INavigationService>(sp => sp.GetRequiredService<NavigationService>());
                services.AddSingleton<ThemeService>();

                services.AddTransient<LoginViewModel>();
                services.AddTransient<ProjectsListViewModel>();
                services.AddTransient<ProjectDetailViewModel>();
                services.AddTransient<ProjectFormViewModel>();
                services.AddTransient<InvitationsViewModel>();
                services.AddTransient<TaskFormViewModel>();
                services.AddTransient<NotificationsViewModel>();

                services.AddSingleton<MainWindow>();
            })
            .Build();

        _host.Start();

        await _host.Services.GetRequiredService<SessionManager>().RestoreSessionAsync();

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.StopAsync().GetAwaiter().GetResult();
        _host?.Dispose();
        base.OnExit(e);
    }
}
