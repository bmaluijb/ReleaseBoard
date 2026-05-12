using ReleaseBoard.Application.Models;
using ReleaseBoard.Domain.Entities;
using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Application.Services;

internal static class ReleaseMapping
{
    public static ReleaseCardDto ToCard(ReleaseCandidate candidate, RiskAssessment risk)
    {
        var production = candidate.Environments.FirstOrDefault(environment => environment.Tier == EnvironmentTier.Production);

        return new ReleaseCardDto(
            candidate.Id,
            candidate.Name,
            candidate.Version,
            candidate.Owner,
            candidate.ReleaseTrain?.Name ?? "Unassigned",
            candidate.Stage,
            candidate.TargetDateUtc,
            risk,
            candidate.WorkItems.Count(workItem => workItem.State == WorkItemState.Done),
            candidate.WorkItems.Count,
            candidate.Approvals.Count(approval => approval.State == ApprovalState.Pending),
            candidate.Incidents.Count(incident => !incident.Status.Equals("Resolved", StringComparison.OrdinalIgnoreCase)),
            production?.Status ?? DeploymentStatus.NotStarted);
    }

    public static EnvironmentSummaryDto ToEnvironmentSummary(DeploymentEnvironment environment)
    {
        var releaseName = environment.ReleaseCandidate?.Name ?? "Unknown release";

        return new EnvironmentSummaryDto(
            environment.ReleaseCandidateId,
            releaseName,
            environment.Name,
            environment.Tier,
            environment.Status,
            environment.Region,
            environment.CurrentVersion,
            environment.HealthScore,
            environment.LastDeploymentUtc);
    }

    public static ApprovalQueueItemDto ToApprovalQueueItem(ReleaseCandidate candidate, Approval approval, RiskAssessment risk)
    {
        return new ApprovalQueueItemDto(
            candidate.Id,
            candidate.Name,
            approval.Area,
            approval.Reviewer,
            approval.State,
            approval.DueDateUtc,
            risk);
    }
}