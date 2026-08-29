using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Infrastructure.Api;
using TaskManagement.Desktop.Infrastructure.Security;

namespace TaskManagement.Desktop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var baseUrl = configuration["ApiBaseUrl"]
            ?? throw new InvalidOperationException("ApiBaseUrl no configurado.");

        services.AddHttpClient<IAuthApiClient, AuthApiClient>((_, client) =>
        {
            client.BaseAddress = new Uri(baseUrl);
        });

        services.AddTransient<AuthHeaderHandler>();

        services.AddHttpClient<IProjectsApiClient, ProjectsApiClient>((_, client) =>
        {
            client.BaseAddress = new Uri(baseUrl);
        }).AddHttpMessageHandler<AuthHeaderHandler>();

        services.AddHttpClient<ITasksApiClient, TasksApiClient>((_, client) =>
        {
            client.BaseAddress = new Uri(baseUrl);
        }).AddHttpMessageHandler<AuthHeaderHandler>();

        services.AddHttpClient<IInvitationsApiClient, InvitationsApiClient>((_, client) =>
        {
            client.BaseAddress = new Uri(baseUrl);
        }).AddHttpMessageHandler<AuthHeaderHandler>();

        services.AddHttpClient<INotificationsApiClient, NotificationsApiClient>((_, client) =>
        {
            client.BaseAddress = new Uri(baseUrl);
        }).AddHttpMessageHandler<AuthHeaderHandler>();

        services.AddHttpClient<IAttachmentsApiClient, AttachmentsApiClient>((_, client) =>
        {
            client.BaseAddress = new Uri(baseUrl);
        }).AddHttpMessageHandler<AuthHeaderHandler>();

        services.AddHttpClient<IUsersApiClient, UsersApiClient>((_, client) =>
        {
            client.BaseAddress = new Uri(baseUrl);
        }).AddHttpMessageHandler<AuthHeaderHandler>();

        services.AddSingleton<ITokenStorage, DpapiTokenStorage>();

        return services;
    }
}
