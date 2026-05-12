using ReleaseBoard.Application.Models;

namespace ReleaseBoard.Application.Services;

public interface IReleaseDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}