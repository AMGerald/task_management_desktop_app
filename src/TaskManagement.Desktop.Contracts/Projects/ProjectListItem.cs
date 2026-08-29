namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record ProjectListItem(int Id, string Title, string Description, ProjectType Type, int CreatedById);
