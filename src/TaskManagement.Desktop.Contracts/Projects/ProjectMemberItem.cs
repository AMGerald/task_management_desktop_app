namespace TaskManagement.Desktop.Contracts.Projects;

public sealed record ProjectMemberItem(int Id, string Username, string Name, string LastName, string Email, bool IsOwner);
