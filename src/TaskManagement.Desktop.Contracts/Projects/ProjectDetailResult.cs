namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record ProjectDetailResult(int Id, string Title, string Description, ProjectType Type, int CreatedById);
