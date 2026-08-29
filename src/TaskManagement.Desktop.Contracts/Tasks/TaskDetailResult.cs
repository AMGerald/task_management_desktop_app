namespace TaskManagement.Desktop.Contracts.Tasks;

public sealed record TaskDetailResult(
    int Id,
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    TaskItemStatus Status,
    bool IsLapsed,
    int UserAssignedId,
    string UserAssignedName,
    List<TaskAttachmentItem> Attachments);
