using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Domain.Entities;

public sealed class Approval
{
    public int Id { get; set; }
    public string Area { get; set; } = string.Empty;
    public string Reviewer { get; set; } = string.Empty;
    public ApprovalState State { get; set; }
    public DateTime DueDateUtc { get; set; }
    public DateTime? DecidedAtUtc { get; set; }
    public int ReleaseCandidateId { get; set; }
    public ReleaseCandidate? ReleaseCandidate { get; set; }
}