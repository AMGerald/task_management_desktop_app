namespace TaskManagement.Desktop.Contracts.Tasks;

public sealed record UpdateTaskRequest(
    string Name,
    string Description,
    DateTime? StartDate,
    DateTime? EndDate,
    int? UserAssignedId);
