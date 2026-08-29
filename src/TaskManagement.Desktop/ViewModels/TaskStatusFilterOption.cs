using TaskManagement.Desktop.Contracts.Tasks;

namespace TaskManagement.Desktop.ViewModels;

public sealed record TaskStatusFilterOption(string Label, TaskItemStatus? Status);
