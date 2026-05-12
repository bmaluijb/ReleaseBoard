using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Domain.Entities;

public sealed class DeploymentEnvironment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public EnvironmentTier Tier { get; set; }
    public DeploymentStatus Status { get; set; }
    public string Region { get; set; } = string.Empty;
    public string CurrentVersion { get; set; } = string.Empty;
    public int HealthScore { get; set; }
    public DateTime? LastDeploymentUtc { get; set; }
    public int ReleaseCandidateId { get; set; }
    public ReleaseCandidate? ReleaseCandidate { get; set; }
}