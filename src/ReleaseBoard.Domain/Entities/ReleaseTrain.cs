namespace ReleaseBoard.Domain.Entities;

public sealed class ReleaseTrain
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string ProgramIncrement { get; set; } = string.Empty;
    public DateTime ReleaseWindowStartUtc { get; set; }
    public DateTime ReleaseWindowEndUtc { get; set; }
    public List<ReleaseCandidate> Candidates { get; set; } = [];
}