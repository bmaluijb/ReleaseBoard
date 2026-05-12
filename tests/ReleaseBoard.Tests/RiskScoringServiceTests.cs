using ReleaseBoard.Application.Services;
using ReleaseBoard.Domain.Entities;
using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Tests;

public sealed class RiskScoringServiceTests
{
    [Fact]
    public void Assess_ReturnsLowRisk_WhenSignalsAreHealthy()
    {
        var release = new ReleaseCandidate
        {
            Name = "Healthy rollout",
            Stage = ReleaseStage.Staging,
            TargetDateUtc = DateTime.UtcNow.AddDays(10),
            Approvals = [new Approval { State = ApprovalState.Approved, Area = "Change", Reviewer = "Alex" }],
            Environments = [new DeploymentEnvironment { Tier = EnvironmentTier.Production, Status = DeploymentStatus.Succeeded, HealthScore = 97 }],
            WorkItems = [new WorkItem { State = WorkItemState.Done, Title = "Complete validation" }]
        };

        var assessment = new RiskScoringService().Assess(release);

        Assert.Equal(RiskLevel.Low, assessment.Level);
        Assert.True(assessment.Score < 30);
    }

    [Fact]
    public void Assess_ReturnsHighRisk_WhenApprovalsIncidentsAndHealthAreBad()
    {
        var release = new ReleaseCandidate
        {
            Name = "Risky rollout",
            Stage = ReleaseStage.Production,
            TargetDateUtc = DateTime.UtcNow.AddDays(1),
            Approvals = [new Approval { State = ApprovalState.Pending, Area = "Security", Reviewer = "Alex" }],
            Incidents = [new Incident { Severity = 3, Status = "Active", Title = "Latency above SLO" }],
            Environments = [new DeploymentEnvironment { Tier = EnvironmentTier.Production, Status = DeploymentStatus.Running, HealthScore = 82 }],
            WorkItems = [new WorkItem { State = WorkItemState.InProgress, Title = "Finish mitigation" }]
        };

        var assessment = new RiskScoringService().Assess(release);

        Assert.True(assessment.Level is RiskLevel.High or RiskLevel.Critical);
        Assert.Contains(assessment.Drivers, driver => driver.Contains("open incident", StringComparison.OrdinalIgnoreCase));
    }
}