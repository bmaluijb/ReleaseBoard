using ReleaseBoard.Domain.Entities;

namespace ReleaseBoard.Application.Abstractions;

public interface IReleaseRepository
{
    Task<IReadOnlyList<ReleaseCandidate>> ListCandidatesAsync(CancellationToken cancellationToken = default);
    Task<ReleaseCandidate?> GetCandidateAsync(int id, CancellationToken cancellationToken = default);
}