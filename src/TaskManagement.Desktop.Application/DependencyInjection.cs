using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Desktop.Application.Services;

namespace TaskManagement.Desktop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<SessionManager>();

        return services;
    }
}
