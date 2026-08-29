using System.Text.Json.Serialization;

namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record RespondInvitationRequest(
    [property: JsonPropertyName("invitation_id")] int InvitationId,
    [property: JsonPropertyName("response")] bool Response);
