namespace TaskManagement.Desktop.Contracts.Tasks;

public sealed record AttachmentFileContent(byte[] Content, string ContentType, string FileName);
