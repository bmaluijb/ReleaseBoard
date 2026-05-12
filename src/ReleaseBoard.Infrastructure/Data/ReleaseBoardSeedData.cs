using ReleaseBoard.Domain.Entities;
using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Infrastructure.Data;

public static class ReleaseBoardSeedData
{
    public static IReadOnlyList<ReleaseTrain> CreateReleaseTrains(DateTime nowUtc)
    {
        var today = nowUtc.Date;

        return
        [
            new ReleaseTrain
            {
                Name = "Orion Payments Train",
                TeamName = "Platform Engineering",
                ProgramIncrement = "PI-26.2",
                ReleaseWindowStartUtc = today.AddDays(-7),
                ReleaseWindowEndUtc = today.AddDays(28),
                Candidates =
                [
                    Candidate(
                        today,
                        "Checkout Resilience",
                        "2026.5.18",
                        "Maya Chen",
                        "Circuit breakers, fallback pricing, and safer payment retry orchestration.",
                        ReleaseStage.Staging,
                        today.AddDays(4),
                        approvals: [("Security", "Avery Stone", ApprovalState.Approved, -2), ("Change Advisory", "Jordan Lee", ApprovalState.Pending, 1), ("Business", "Nora Patel", ApprovalState.Pending, 2)],
                        incidents: [("EU-West synthetic checkout failures", 2, "Mitigating", "Traffic shifted while queue pressure is tuned")],
                        environments: [("dev-eu", EnvironmentTier.Development, DeploymentStatus.Succeeded, "West Europe", "2026.5.18-rc4", 96, -1), ("test-eu", EnvironmentTier.Test, DeploymentStatus.Succeeded, "West Europe", "2026.5.18-rc4", 92, 0), ("stage-eu", EnvironmentTier.Staging, DeploymentStatus.Running, "West Europe", "2026.5.18-rc4", 88, 0), ("prod-eu", EnvironmentTier.Production, DeploymentStatus.Queued, "West Europe", "2026.5.11", 94, -5)],
                        workItems: [("RB-1288", "Add retry budget dashboard", WorkItemType.Feature, WorkItemState.Done, "Luis"), ("RB-1301", "Patch payment webhook race", WorkItemType.Bug, WorkItemState.Done, "Fatima"), ("RB-1314", "Document rollback decision tree", WorkItemType.TechnicalDebt, WorkItemState.InProgress, "Maya")],
                        timeline: [("Release branched", "Planning", "Release branch created from main", -6), ("Load test completed", "Validation", "Checkout maintained 99.95% synthetic success", -1), ("Staging deployment started", "Deployment", "Progressive deployment began in West Europe", 0)]),
                    Candidate(
                        today,
                        "Identity Hardening",
                        "2026.6.03",
                        "Noah Williams",
                        "Conditional access policy cleanup and token lifetime alignment.",
                        ReleaseStage.Build,
                        today.AddDays(14),
                        approvals: [("Security", "Avery Stone", ApprovalState.Pending, 7), ("Privacy", "Elena Garcia", ApprovalState.Pending, 9)],
                        incidents: [],
                        environments: [("dev-global", EnvironmentTier.Development, DeploymentStatus.Succeeded, "Global", "2026.6.03-alpha2", 97, -1), ("test-global", EnvironmentTier.Test, DeploymentStatus.NotStarted, "Global", "2026.5.20", 91, -8), ("stage-global", EnvironmentTier.Staging, DeploymentStatus.NotStarted, "Global", "2026.5.20", 90, -8), ("prod-global", EnvironmentTier.Production, DeploymentStatus.NotStarted, "Global", "2026.5.01", 96, -21)],
                        workItems: [("RB-1199", "Rotate legacy signing keys", WorkItemType.Security, WorkItemState.InProgress, "Priya"), ("RB-1208", "Add conditional access telemetry", WorkItemType.Feature, WorkItemState.InProgress, "Noah"), ("RB-1210", "Retire obsolete policy exceptions", WorkItemType.TechnicalDebt, WorkItemState.Todo, "Ari")],
                        timeline: [("Threat model reviewed", "Security", "Security review identified two follow-up actions", -3), ("Feature flags created", "Build", "Gradual rollout flags are ready", -1)])
                ]
            },
            new ReleaseTrain
            {
                Name = "Atlas Commerce Train",
                TeamName = "Digital Experience",
                ProgramIncrement = "PI-26.2",
                ReleaseWindowStartUtc = today.AddDays(-10),
                ReleaseWindowEndUtc = today.AddDays(21),
                Candidates =
                [
                    Candidate(
                        today,
                        "Mobile Cart Refresh",
                        "2026.5.20",
                        "Samira Khan",
                        "Cart performance work, saved baskets, and updated promotion hints.",
                        ReleaseStage.Validation,
                        today.AddDays(7),
                        approvals: [("Business", "Nora Patel", ApprovalState.Approved, -1), ("Accessibility", "Robin Vale", ApprovalState.Pending, 2)],
                        incidents: [],
                        environments: [("dev-mobile", EnvironmentTier.Development, DeploymentStatus.Succeeded, "North Europe", "2026.5.20-rc2", 99, -2), ("test-mobile", EnvironmentTier.Test, DeploymentStatus.Succeeded, "North Europe", "2026.5.20-rc2", 95, -1), ("stage-mobile", EnvironmentTier.Staging, DeploymentStatus.Queued, "North Europe", "2026.5.12", 91, -6), ("prod-mobile", EnvironmentTier.Production, DeploymentStatus.NotStarted, "North Europe", "2026.5.01", 98, -18)],
                        workItems: [("RB-1401", "Improve cart cache invalidation", WorkItemType.Feature, WorkItemState.Done, "Samira"), ("RB-1412", "Fix promotion pill contrast", WorkItemType.Bug, WorkItemState.InProgress, "Lee"), ("RB-1420", "Add saved basket telemetry", WorkItemType.Feature, WorkItemState.Done, "Owen")],
                        timeline: [("Beta cohort enabled", "Experiment", "10% mobile beta group enabled", -2), ("Accessibility issue found", "Validation", "Promotion pill contrast failed audit", -1)]),
                    Candidate(
                        today,
                        "Catalog Search Hotfix",
                        "2026.5.12",
                        "Iris de Vries",
                        "Search index timeout fix for seasonal catalog campaigns.",
                        ReleaseStage.Production,
                        today.AddDays(1),
                        approvals: [("Change Advisory", "Jordan Lee", ApprovalState.Approved, -1), ("Business", "Nora Patel", ApprovalState.Approved, -1)],
                        incidents: [("Search latency above SLO", 3, "Active", "Shard fanout reduced while index patch is deployed")],
                        environments: [("dev-search", EnvironmentTier.Development, DeploymentStatus.Succeeded, "East US", "2026.5.12-hotfix2", 93, -1), ("test-search", EnvironmentTier.Test, DeploymentStatus.Succeeded, "East US", "2026.5.12-hotfix2", 91, 0), ("stage-search", EnvironmentTier.Staging, DeploymentStatus.Succeeded, "East US", "2026.5.12-hotfix2", 89, 0), ("prod-search", EnvironmentTier.Production, DeploymentStatus.Running, "East US", "2026.5.06", 82, 0)],
                        workItems: [("RB-1433", "Reduce query fanout", WorkItemType.Bug, WorkItemState.Done, "Iris"), ("RB-1435", "Add degraded-mode banner", WorkItemType.Feature, WorkItemState.Done, "Kai")],
                        timeline: [("Incident declared", "Incident", "Catalog campaign traffic breached latency SLO", -1), ("Hotfix validated", "Validation", "Load test confirms 38% p95 latency reduction", 0)])
                ]
            },
            new ReleaseTrain
            {
                Name = "Nimbus Operations Train",
                TeamName = "Site Reliability",
                ProgramIncrement = "PI-26.2",
                ReleaseWindowStartUtc = today.AddDays(-14),
                ReleaseWindowEndUtc = today.AddDays(14),
                Candidates =
                [
                    Candidate(
                        today,
                        "Observability Baseline",
                        "2026.5.09",
                        "Theo Martin",
                        "Unified alerts, service catalog ownership, and dashboard cleanup.",
                        ReleaseStage.Completed,
                        today.AddDays(-2),
                        approvals: [("Change Advisory", "Jordan Lee", ApprovalState.Approved, -4), ("Operations", "Theo Martin", ApprovalState.Approved, -4)],
                        incidents: [],
                        environments: [("dev-ops", EnvironmentTier.Development, DeploymentStatus.Succeeded, "Global", "2026.5.09", 98, -8), ("test-ops", EnvironmentTier.Test, DeploymentStatus.Succeeded, "Global", "2026.5.09", 98, -6), ("stage-ops", EnvironmentTier.Staging, DeploymentStatus.Succeeded, "Global", "2026.5.09", 97, -4), ("prod-ops", EnvironmentTier.Production, DeploymentStatus.Succeeded, "Global", "2026.5.09", 99, -2)],
                        workItems: [("RB-1110", "Normalize alert severities", WorkItemType.TechnicalDebt, WorkItemState.Done, "Theo"), ("RB-1134", "Refresh service ownership map", WorkItemType.Feature, WorkItemState.Done, "Mina")],
                        timeline: [("Production rollout complete", "Deployment", "All regions completed without rollback", -2), ("Post-release review", "Review", "No follow-up incidents after 48 hours", 0)]),
                    Candidate(
                        today,
                        "Deployment Ring Automation",
                        "2026.5.24",
                        "Grace Miller",
                        "Automated ring promotion with health gates and rollback bookmarks.",
                        ReleaseStage.Plan,
                        today.AddDays(13),
                        approvals: [("Architecture", "Lee Morgan", ApprovalState.Pending, 6)],
                        incidents: [],
                        environments: [("dev-rings", EnvironmentTier.Development, DeploymentStatus.NotStarted, "Global", "2026.4.30", 92, -12), ("test-rings", EnvironmentTier.Test, DeploymentStatus.NotStarted, "Global", "2026.4.30", 89, -12), ("stage-rings", EnvironmentTier.Staging, DeploymentStatus.NotStarted, "Global", "2026.4.30", 86, -12), ("prod-rings", EnvironmentTier.Production, DeploymentStatus.NotStarted, "Global", "2026.4.30", 93, -12)],
                        workItems: [("RB-1501", "Define health gate contract", WorkItemType.Feature, WorkItemState.InProgress, "Grace"), ("RB-1507", "Create rollback bookmark schema", WorkItemType.TechnicalDebt, WorkItemState.Todo, "Mina"), ("RB-1510", "Add failed gate simulation", WorkItemType.Feature, WorkItemState.Todo, "Theo")],
                        timeline: [("Kickoff complete", "Planning", "Release scope aligned with SRE leads", -1)])
                ]
            }
        ];
    }

    private static ReleaseCandidate Candidate(
        DateTime today,
        string name,
        string version,
        string owner,
        string summary,
        ReleaseStage stage,
        DateTime targetDateUtc,
        (string Area, string Reviewer, ApprovalState State, int DueOffsetDays)[] approvals,
        (string Title, int Severity, string Status, string Mitigation)[] incidents,
        (string Name, EnvironmentTier Tier, DeploymentStatus Status, string Region, string Version, int Health, int LastDeploymentOffsetDays)[] environments,
        (string ExternalId, string Title, WorkItemType Type, WorkItemState State, string AssignedTo)[] workItems,
        (string Title, string Category, string Description, int OffsetDays)[] timeline)
    {
        return new ReleaseCandidate
        {
            Name = name,
            Version = version,
            Owner = owner,
            Summary = summary,
            Stage = stage,
            TargetDateUtc = targetDateUtc,
            Approvals = approvals.Select(item => new Approval
            {
                Area = item.Area,
                Reviewer = item.Reviewer,
                State = item.State,
                DueDateUtc = today.AddDays(item.DueOffsetDays),
                DecidedAtUtc = item.State == ApprovalState.Pending ? null : today.AddDays(Math.Min(item.DueOffsetDays, -1))
            }).ToList(),
            Incidents = incidents.Select(item => new Incident
            {
                Title = item.Title,
                Severity = item.Severity,
                Status = item.Status,
                Mitigation = item.Mitigation,
                OpenedAtUtc = today.AddDays(-Math.Max(item.Severity, 1))
            }).ToList(),
            Environments = environments.Select(item => new DeploymentEnvironment
            {
                Name = item.Name,
                Tier = item.Tier,
                Status = item.Status,
                Region = item.Region,
                CurrentVersion = item.Version,
                HealthScore = item.Health,
                LastDeploymentUtc = today.AddDays(item.LastDeploymentOffsetDays).AddHours(10)
            }).ToList(),
            WorkItems = workItems.Select(item => new WorkItem
            {
                ExternalId = item.ExternalId,
                Title = item.Title,
                Type = item.Type,
                State = item.State,
                AssignedTo = item.AssignedTo
            }).ToList(),
            TimelineEvents = timeline.Select(item => new TimelineEvent
            {
                Title = item.Title,
                Category = item.Category,
                Description = item.Description,
                OccurredAtUtc = today.AddDays(item.OffsetDays).AddHours(13)
            }).ToList()
        };
    }
}