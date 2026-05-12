namespace ReleaseBoard.Domain.Entities;

public sealed class TimelineEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; }
    public int ReleaseCandidateId { get; set; }
    public ReleaseCandidate? ReleaseCandidate { get; set; }
}