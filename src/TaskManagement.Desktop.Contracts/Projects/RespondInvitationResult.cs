namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record RespondInvitationResult(int Id, int ProjectId, InvitationStatus Status);
