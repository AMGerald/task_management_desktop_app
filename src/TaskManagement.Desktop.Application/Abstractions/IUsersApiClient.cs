using TaskManagement.Desktop.Contracts.Common;
using TaskManagement.Desktop.Contracts.Users;

namespace TaskManagement.Desktop.Application.Abstractions;

public interface IUsersApiClient
{
    Task<PagedResult<UserListItem>> SearchUsersAsync(string search, int page = 1, int limit = 10, CancellationToken cancellationToken = default);
}
