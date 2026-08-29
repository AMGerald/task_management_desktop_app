namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record UpdateProjectRequest(string Title, string Description, ProjectType Type);
