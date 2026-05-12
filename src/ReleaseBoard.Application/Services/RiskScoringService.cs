using ReleaseBoard.Application.Models;
using ReleaseBoard.Domain.Entities;
using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Application.Services;

public sealed class RiskScoringService : IRiskScoringService
{
    public RiskAssessment Assess(ReleaseCandidate candidate)
    {
        var score = 0;
        var drivers = new List<string>();

        var pendingApprovals = candidate.Approvals.Count(approval => approval.State == ApprovalState.Pending);
        var rejectedApprovals = candidate.Approvals.Count(approval => approval.State == ApprovalState.Rejected);
        var openIncidents = candidate.Incidents.Where(incident => !incident.Status.Equals("Resolved", StringComparison.OrdinalIgnoreCase)).ToList();
        var failedEnvironments = candidate.Environments.Count(environment => environment.Status == DeploymentStatus.Failed || environment.Status == DeploymentStatus.Blocked);
        var lowHealthEnvironments = candidate.Environments.Where(environment => environment.HealthScore < 85).ToList();
        var incompleteWorkItems = candidate.WorkItems.Count(workItem => workItem.State != WorkItemState.Done);

        if (pendingApprovals > 0)
        {
            score += Math.Min(30, pendingApprovals * 10);
            drivers.Add($"{pendingApprovals} approval{Pluralize(pendingApprovals)} pending");
        }

        if (rejectedApprovals > 0)
        {
            score += 35;
            drivers.Add("rejected approval requires escalation");
        }

        if (openIncidents.Count > 0)
        {
            score += Math.Min(35, openIncidents.Sum(incident => incident.Severity * 7));
            drivers.Add($"{openIncidents.Count} open incident{Pluralize(openIncidents.Count)}");
        }

        if (failedEnvironments > 0)
        {
            score += Math.Min(30, failedEnvironments * 15);
            drivers.Add($"{failedEnvironments} environment{Pluralize(failedEnvironments)} blocked or failed");
        }

        if (lowHealthEnvironments.Count > 0)
        {
            score += Math.Min(20, lowHealthEnvironments.Count * 8);
            drivers.Add("environment health below target");
        }

        if (candidate.WorkItems.Count > 0 && incompleteWorkItems > 0)
        {
            var unfinishedRatio = (double)incompleteWorkItems / candidate.WorkItems.Count;
            score += (int)Math.Round(unfinishedRatio * 25);
            drivers.Add($"{incompleteWorkItems} work item{Pluralize(incompleteWorkItems)} incomplete");
        }

        if (candidate.TargetDateUtc <= DateTime.UtcNow.AddDays(3) && candidate.Stage is not ReleaseStage.Completed)
        {
            score += 10;
            drivers.Add("target date is inside the next 3 days");
        }

        score = Math.Clamp(score, 0, 100);
        var level = score switch
        {
            >= 80 => RiskLevel.Critical,
            >= 55 => RiskLevel.High,
            >= 30 => RiskLevel.Medium,
            _ => RiskLevel.Low
        };

        if (drivers.Count == 0)
        {
            drivers.Add("release signals are within tolerance");
        }

        return new RiskAssessment(score, level, drivers);
    }

    private static string Pluralize(int count) => count == 1 ? string.Empty : "s";
}