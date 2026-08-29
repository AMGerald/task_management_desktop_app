namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record CreateProjectRequest(string Title, string Description, ProjectType Type);
