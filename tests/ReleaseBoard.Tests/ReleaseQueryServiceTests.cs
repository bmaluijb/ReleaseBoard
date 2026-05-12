using ReleaseBoard.Application.Services;
using ReleaseBoard.Domain.Entities;
using ReleaseBoard.Domain.Enums;
using ReleaseBoard.Infrastructure.Data;

namespace ReleaseBoard.Tests;

public sealed class ReleaseQueryServiceTests
{
    [Fact]
    public async Task GetBoardAsync_FiltersByOwnerOrTeamSearchText()
    {
        var service = CreateQueryService();

        var board = await service.GetBoardAsync("Samira");
        var releases = board.SelectMany(column => column.Releases).ToList();

        Assert.Single(releases);
        Assert.Equal("Mobile Cart Refresh", releases[0].Name);
    }

    [Fact]
    public async Task GetDetailsAsync_ReturnsReleaseSignalsForSelectedCandidate()
    {
        var releases = SeedReleases();
        var candidate = releases.First(release => release.Name == "Catalog Search Hotfix");
        var service = CreateQueryService(releases);

        var details = await service.GetDetailsAsync(candidate.Id);

        Assert.NotNull(details);
        Assert.NotEmpty(details.Environments);
        Assert.NotEmpty(details.Incidents);
        Assert.True(details.Risk.Score > 0);
    }

    [Fact]
    public async Task GetApprovalQueueAsync_ReturnsPendingApprovalsFirst()
    {
        var service = CreateQueryService();

        var approvals = await service.GetApprovalQueueAsync();

        Assert.NotEmpty(approvals);
        Assert.Equal(ApprovalState.Pending, approvals[0].State);
    }

    private static ReleaseQueryService CreateQueryService(IReadOnlyList<ReleaseCandidate>? releases = null)
    {
        return new ReleaseQueryService(new FakeReleaseRepository(releases ?? SeedReleases()), new RiskScoringService());
    }

    private static IReadOnlyList<ReleaseCandidate> SeedReleases()
    {
        var candidates = ReleaseBoardSeedData.CreateReleaseTrains(DateTime.UtcNow)
            .SelectMany(train =>
            {
                foreach (var candidate in train.Candidates)
                {
                    candidate.ReleaseTrain = train;
                    candidate.Id = Math.Abs(HashCode.Combine(train.Name, candidate.Name));
                    foreach (var environment in candidate.Environments)
                    {
                        environment.ReleaseCandidate = candidate;
                        environment.ReleaseCandidateId = candidate.Id;
                    }
                }

                return train.Candidates;
            })
            .ToList();

        return candidates;
    }
}