using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Application.Models;

public sealed record KpiDto(string Label, string Value, string Detail, string Tone);

public sealed record ReleaseCardDto(
    int Id,
    string Name,
    string Version,
    string Owner,
    string TrainName,
    ReleaseStage Stage,
    DateTime TargetDateUtc,
    RiskAssessment Risk,
    int CompletedWorkItems,
    int TotalWorkItems,
    int PendingApprovals,
    int OpenIncidents,
    DeploymentStatus ProductionStatus);

public sealed record ReleaseBoardColumnDto(ReleaseStage Stage, IReadOnlyList<ReleaseCardDto> Releases);

public sealed record DashboardSummaryDto(
    IReadOnlyList<KpiDto> Kpis,
    IReadOnlyList<ReleaseCardDto> UpcomingReleases,
    IReadOnlyList<TimelineEventDto> RecentEvents,
    IReadOnlyList<EnvironmentSummaryDto> EnvironmentsAtRisk);

public sealed record TimelineEventDto(string ReleaseName, string Title, string Category, string Description, DateTime OccurredAtUtc);

public sealed record EnvironmentSummaryDto(
    int ReleaseId,
    string ReleaseName,
    string EnvironmentName,
    EnvironmentTier Tier,
    DeploymentStatus Status,
    string Region,
    string CurrentVersion,
    int HealthScore,
    DateTime? LastDeploymentUtc);

public sealed record ApprovalQueueItemDto(
    int ReleaseId,
    string ReleaseName,
    string Area,
    string Reviewer,
    ApprovalState State,
    DateTime DueDateUtc,
    RiskAssessment Risk);

public sealed record WorkItemDto(string ExternalId, string Title, WorkItemType Type, WorkItemState State, string AssignedTo);

public sealed record ReleaseDetailDto(
    int Id,
    string Name,
    string Version,
    string Owner,
    string Summary,
    string TrainName,
    string TeamName,
    ReleaseStage Stage,
    DateTime TargetDateUtc,
    RiskAssessment Risk,
    IReadOnlyList<WorkItemDto> WorkItems,
    IReadOnlyList<EnvironmentSummaryDto> Environments,
    IReadOnlyList<ApprovalQueueItemDto> Approvals,
    IReadOnlyList<string> Incidents,
    IReadOnlyList<TimelineEventDto> Timeline);