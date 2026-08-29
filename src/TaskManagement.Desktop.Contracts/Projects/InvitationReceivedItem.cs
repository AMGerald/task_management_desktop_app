namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record InvitationReceivedItem(
    int Id,
    int ProjectId,
    string ProjectTitle,
    int UserCreatedId,
    string UserCreatedUsername,
    InvitationStatus Status,
    DateTime CreatedAt);
