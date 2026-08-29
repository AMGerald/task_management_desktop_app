namespace TaskManagement.Desktop.Contracts.Tasks;

public sealed record TaskListItem(
    int Id,
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    TaskItemStatus Status,
    bool IsLapsed,
    string UserAssignedName,
    int AttachmentsCount);
