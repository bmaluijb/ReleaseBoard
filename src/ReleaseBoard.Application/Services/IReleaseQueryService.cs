using ReleaseBoard.Application.Models;
using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Application.Services;

public interface IReleaseQueryService
{
    Task<IReadOnlyList<ReleaseBoardColumnDto>> GetBoardAsync(string? searchText = null, RiskLevel? riskLevel = null, CancellationToken cancellationToken = default);
    Task<ReleaseDetailDto?> GetDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EnvironmentSummaryDto>> GetEnvironmentsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApprovalQueueItemDto>> GetApprovalQueueAsync(CancellationToken cancellationToken = default);
}