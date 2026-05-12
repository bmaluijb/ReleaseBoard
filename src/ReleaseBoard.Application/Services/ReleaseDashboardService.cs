using ReleaseBoard.Application.Abstractions;
using ReleaseBoard.Application.Models;
using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Application.Services;

public sealed class ReleaseDashboardService(IReleaseRepository repository, IRiskScoringService riskScoringService) : IReleaseDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var releases = await repository.ListCandidatesAsync(cancellationToken);
        var assessed = releases.Select(candidate => new { Candidate = candidate, Risk = riskScoringService.Assess(candidate) }).ToList();
        var cards = assessed.Select(item => ReleaseMapping.ToCard(item.Candidate, item.Risk)).ToList();
        var environments = releases.SelectMany(candidate => candidate.Environments).ToList();
        var pendingApprovals = releases.SelectMany(candidate => candidate.Approvals).Count(approval => approval.State == ApprovalState.Pending);
        var deploymentsToday = environments.Count(environment => environment.LastDeploymentUtc?.Date == DateTime.UtcNow.Date);
        var averageHealth = environments.Count == 0 ? 0 : (int)Math.Round(environments.Average(environment => environment.HealthScore));
        var highRiskReleases = assessed.Count(item => item.Risk.Level is RiskLevel.High or RiskLevel.Critical);

        var kpis = new List<KpiDto>
        {
            new("Active releases", releases.Count(candidate => candidate.Stage != ReleaseStage.Completed).ToString(), "Across all trains", "neutral"),
            new("High risk", highRiskReleases.ToString(), "Need release manager attention", highRiskReleases > 0 ? "danger" : "success"),
            new("Pending approvals", pendingApprovals.ToString(), "Security, change, and business signoffs", pendingApprovals > 3 ? "warning" : "neutral"),
            new("Deployments today", deploymentsToday.ToString(), "Environment activity in UTC", "success"),
            new("Avg. environment health", $"{averageHealth}%", "All tracked environments", averageHealth < 85 ? "warning" : "success")
        };

        var recentEvents = releases
            .SelectMany(candidate => candidate.TimelineEvents.Select(item => new TimelineEventDto(candidate.Name, item.Title, item.Category, item.Description, item.OccurredAtUtc)))
            .OrderByDescending(item => item.OccurredAtUtc)
            .Take(6)
            .ToList();

        var environmentsAtRisk = environments
            .Where(environment => environment.HealthScore < 90 || environment.Status is DeploymentStatus.Failed or DeploymentStatus.Blocked)
            .OrderBy(environment => environment.HealthScore)
            .Take(6)
            .Select(ReleaseMapping.ToEnvironmentSummary)
            .ToList();

        return new DashboardSummaryDto(
            kpis,
            cards.Where(card => card.Stage != ReleaseStage.Completed).OrderBy(card => card.TargetDateUtc).Take(5).ToList(),
            recentEvents,
            environmentsAtRisk);
    }
}