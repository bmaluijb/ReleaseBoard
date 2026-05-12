using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Domain.Entities;

public sealed class ReleaseCandidate
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public ReleaseStage Stage { get; set; }
    public DateTime TargetDateUtc { get; set; }
    public int ReleaseTrainId { get; set; }
    public ReleaseTrain? ReleaseTrain { get; set; }
    public List<WorkItem> WorkItems { get; set; } = [];
    public List<DeploymentEnvironment> Environments { get; set; } = [];
    public List<Approval> Approvals { get; set; } = [];
    public List<Incident> Incidents { get; set; } = [];
    public List<TimelineEvent> TimelineEvents { get; set; } = [];
}