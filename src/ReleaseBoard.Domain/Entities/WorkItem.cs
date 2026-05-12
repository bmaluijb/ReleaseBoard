using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Domain.Entities;

public sealed class WorkItem
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public WorkItemType Type { get; set; }
    public WorkItemState State { get; set; }
    public string AssignedTo { get; set; } = string.Empty;
    public int ReleaseCandidateId { get; set; }
    public ReleaseCandidate? ReleaseCandidate { get; set; }
}