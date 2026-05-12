using ReleaseBoard.Application.Abstractions;
using ReleaseBoard.Application.Models;
using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Application.Services;

public sealed class ReleaseQueryService(IReleaseRepository repository, IRiskScoringService riskScoringService) : IReleaseQueryService
{
    public async Task<IReadOnlyList<ReleaseBoardColumnDto>> GetBoardAsync(string? searchText = null, RiskLevel? riskLevel = null, CancellationToken cancellationToken = default)
    {
        var releases = await repository.ListCandidatesAsync(cancellationToken);
        var filtered = releases.Select(candidate => new { Candidate = candidate, Risk = riskScoringService.Assess(candidate) });

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            filtered = filtered.Where(item =>
                item.Candidate.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                item.Candidate.Version.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                item.Candidate.Owner.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                (item.Candidate.ReleaseTrain?.TeamName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (riskLevel is not null)
        {
            filtered = filtered.Where(item => item.Risk.Level == riskLevel);
        }

        var cards = filtered
            .Select(item => ReleaseMapping.ToCard(item.Candidate, item.Risk))
            .OrderBy(card => card.TargetDateUtc)
            .ToList();

        return Enum.GetValues<ReleaseStage>()
            .Select(stage => new ReleaseBoardColumnDto(stage, cards.Where(card => card.Stage == stage).ToList()))
            .ToList();
    }

    public async Task<ReleaseDetailDto?> GetDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        var candidate = await repository.GetCandidateAsync(id, cancellationToken);
        if (candidate is null)
        {
            return null;
        }

        var risk = riskScoringService.Assess(candidate);
        var environments = candidate.Environments
            .OrderBy(environment => environment.Tier)
            .Select(ReleaseMapping.ToEnvironmentSummary)
            .ToList();
        var approvals = candidate.Approvals
            .OrderBy(approval => approval.DueDateUtc)
            .Select(approval => ReleaseMapping.ToApprovalQueueItem(candidate, approval, risk))
            .ToList();
        var timeline = candidate.TimelineEvents
            .OrderByDescending(item => item.OccurredAtUtc)
            .Select(item => new TimelineEventDto(candidate.Name, item.Title, item.Category, item.Description, item.OccurredAtUtc))
            .ToList();

        return new ReleaseDetailDto(
            candidate.Id,
            candidate.Name,
            candidate.Version,
            candidate.Owner,
            candidate.Summary,
            candidate.ReleaseTrain?.Name ?? "Unassigned",
            candidate.ReleaseTrain?.TeamName ?? "Unknown team",
            candidate.Stage,
            candidate.TargetDateUtc,
            risk,
            candidate.WorkItems.Select(workItem => new WorkItemDto(workItem.ExternalId, workItem.Title, workItem.Type, workItem.State, workItem.AssignedTo)).ToList(),
            environments,
            approvals,
            candidate.Incidents.OrderByDescending(incident => incident.Severity).Select(incident => $"SEV{incident.Severity}: {incident.Title} - {incident.Status}").ToList(),
            timeline);
    }

    public async Task<IReadOnlyList<EnvironmentSummaryDto>> GetEnvironmentsAsync(CancellationToken cancellationToken = default)
    {
        var releases = await repository.ListCandidatesAsync(cancellationToken);

        return releases
            .SelectMany(candidate => candidate.Environments)
            .OrderBy(environment => environment.Tier)
            .ThenBy(environment => environment.Name)
            .Select(ReleaseMapping.ToEnvironmentSummary)
            .ToList();
    }

    public async Task<IReadOnlyList<ApprovalQueueItemDto>> GetApprovalQueueAsync(CancellationToken cancellationToken = default)
    {
        var releases = await repository.ListCandidatesAsync(cancellationToken);

        return releases
            .SelectMany(candidate => candidate.Approvals.Select(approval => ReleaseMapping.ToApprovalQueueItem(candidate, approval, riskScoringService.Assess(candidate))))
            .OrderBy(item => item.State)
            .ThenBy(item => item.DueDateUtc)
            .ToList();
    }
}