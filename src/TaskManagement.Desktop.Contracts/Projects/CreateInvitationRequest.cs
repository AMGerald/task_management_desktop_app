using System.Text.Json.Serialization;

namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record CreateInvitationRequest(
    [property: JsonPropertyName("project_id")] int ProjectId,
    [property: JsonPropertyName("email_user_invitated")] string EmailUserInvitated);
