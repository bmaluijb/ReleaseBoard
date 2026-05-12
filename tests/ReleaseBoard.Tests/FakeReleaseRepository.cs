using ReleaseBoard.Application.Abstractions;
using ReleaseBoard.Domain.Entities;

namespace ReleaseBoard.Tests;

internal sealed class FakeReleaseRepository(IReadOnlyList<ReleaseCandidate> releases) : IReleaseRepository
{
    public Task<IReadOnlyList<ReleaseCandidate>> ListCandidatesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(releases);
    }

    public Task<ReleaseCandidate?> GetCandidateAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(releases.FirstOrDefault(candidate => candidate.Id == id));
    }
}