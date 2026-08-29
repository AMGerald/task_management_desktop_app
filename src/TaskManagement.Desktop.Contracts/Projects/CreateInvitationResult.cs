namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record CreateInvitationResult(
    int Id,
    int ProjectId,
    string ProjectTitle,
    int UserInvitatedId,
    string UserInvitatedEmail,
    InvitationStatus Status,
    DateTime CreatedAt);
