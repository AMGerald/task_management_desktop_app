namespace TaskManagement.Desktop.Contracts.Tasks;

public sealed record AttachmentResult(int Id, string Path, string Type, string OriginalFileName, int TaskId, int UserId);
