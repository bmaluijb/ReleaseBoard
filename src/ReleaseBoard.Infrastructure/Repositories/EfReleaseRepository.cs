using Microsoft.EntityFrameworkCore;
using ReleaseBoard.Application.Abstractions;
using ReleaseBoard.Domain.Entities;
using ReleaseBoard.Infrastructure.Data;

namespace ReleaseBoard.Infrastructure.Repositories;

public sealed class EfReleaseRepository(ReleaseBoardDbContext dbContext) : IReleaseRepository
{
    public async Task<IReadOnlyList<ReleaseCandidate>> ListCandidatesAsync(CancellationToken cancellationToken = default)
    {
        return await QueryCandidates()
            .OrderBy(candidate => candidate.TargetDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReleaseCandidate?> GetCandidateAsync(int id, CancellationToken cancellationToken = default)
    {
        return await QueryCandidates().FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
    }

    private IQueryable<ReleaseCandidate> QueryCandidates()
    {
        return dbContext.ReleaseCandidates
            .AsNoTracking()
            .AsSplitQuery()
            .Include(candidate => candidate.ReleaseTrain)
            .Include(candidate => candidate.WorkItems)
            .Include(candidate => candidate.Environments)
            .Include(candidate => candidate.Approvals)
            .Include(candidate => candidate.Incidents)
            .Include(candidate => candidate.TimelineEvents);
    }
}