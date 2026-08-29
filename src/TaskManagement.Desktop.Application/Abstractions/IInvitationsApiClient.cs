using TaskManagement.Desktop.Contracts.Common;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.Application.Abstractions;

public interface IInvitationsApiClient
{
    Task<PagedResult<InvitationReceivedItem>> GetInvitationsReceivedAsync(int page = 1, int limit = 50, CancellationToken cancellationToken = default);
    Task<CreateInvitationResult> CreateInvitationAsync(CreateInvitationRequest request, CancellationToken cancellationToken = default);
    Task<RespondInvitationResult> RespondInvitationAsync(RespondInvitationRequest request, CancellationToken cancellationToken = default);
}
