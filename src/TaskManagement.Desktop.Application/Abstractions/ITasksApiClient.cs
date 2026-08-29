using TaskManagement.Desktop.Contracts.Common;
using TaskManagement.Desktop.Contracts.Tasks;

namespace TaskManagement.Desktop.Application.Abstractions;

public interface ITasksApiClient
{
    Task<PagedResult<TaskListItem>> GetTasksByProjectAsync(int projectId, int page = 1, int limit = 50, TaskItemStatus? status = null, CancellationToken cancellationToken = default);
    Task<TaskDetailResult> GetTaskByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CreateTaskResult> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);
    Task<UpdateTaskResult> UpdateTaskAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default);
    Task UpdateTaskStatusAsync(int id, UpdateTaskStatusRequest request, CancellationToken cancellationToken = default);
    Task DeleteTaskAsync(int id, CancellationToken cancellationToken = default);
}
