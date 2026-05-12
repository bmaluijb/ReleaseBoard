namespace ReleaseBoard.Domain.Entities;

public sealed class Incident
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Severity { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime OpenedAtUtc { get; set; }
    public string Mitigation { get; set; } = string.Empty;
    public int ReleaseCandidateId { get; set; }
    public ReleaseCandidate? ReleaseCandidate { get; set; }
}