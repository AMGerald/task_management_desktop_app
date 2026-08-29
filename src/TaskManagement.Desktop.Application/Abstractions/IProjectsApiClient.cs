using TaskManagement.Desktop.Contracts.Common;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.Application.Abstractions;

public interface IProjectsApiClient
{
    Task<PagedResult<ProjectListItem>> GetProjectsAsync(int page = 1, int limit = 50, bool owner = true, CancellationToken cancellationToken = default);
    Task<ProjectDetailResult> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProjectDetailResult> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);
    Task<ProjectDetailResult> UpdateProjectAsync(int id, UpdateProjectRequest request, CancellationToken cancellationToken = default);
    Task DeleteProjectAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ProjectMemberItem>> GetProjectMembersAsync(int projectId, CancellationToken cancellationToken = default);
}
