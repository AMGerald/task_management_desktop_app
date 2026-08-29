using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TaskManagement.Desktop.Application.Abstractions;

namespace TaskManagement.Desktop.Infrastructure.Api;

internal static class ApiResponseHandling
{
    public static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }

    public static async Task ThrowApiExceptionAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        string message = "Error desconocido.";

        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetailsResponse>(JsonOptions, cancellationToken);
            if (!string.IsNullOrWhiteSpace(problem?.Title))
                message = problem.Title;
        }
        catch (JsonException)
        {
            // El cuerpo no era el ProblemDetails esperado; se usa el mensaje genérico.
        }

        throw new ApiException(message, (int)response.StatusCode);
    }

    private sealed record ProblemDetailsResponse([property: JsonPropertyName("title")] string? Title);
}
