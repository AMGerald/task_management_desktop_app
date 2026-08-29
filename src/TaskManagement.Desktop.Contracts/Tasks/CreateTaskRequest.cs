namespace TaskManagement.Desktop.Contracts.Tasks;

public sealed record CreateTaskRequest(
    int ProjectId,
    string Name,
    string Description,
    DateTime? StartDate,
    DateTime EndDate,
    int UserAssignedId);
