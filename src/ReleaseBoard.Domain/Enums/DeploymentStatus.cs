namespace ReleaseBoard.Domain.Enums;

public enum DeploymentStatus
{
    NotStarted,
    Queued,
    Running,
    Succeeded,
    Failed,
    Blocked
}