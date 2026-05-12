using ReleaseBoard.Application.Services;
using ReleaseBoard.Infrastructure.Data;

namespace ReleaseBoard.Tests;

public sealed class ReleaseDashboardServiceTests
{
    [Fact]
    public async Task GetSummaryAsync_ReturnsKpisAndOperationalLists()
    {
        var releases = ReleaseBoardSeedData.CreateReleaseTrains(DateTime.UtcNow)
            .SelectMany(train =>
            {
                foreach (var candidate in train.Candidates)
                {
                    candidate.ReleaseTrain = train;
                    foreach (var environment in candidate.Environments)
                    {
                        environment.ReleaseCandidate = candidate;
                    }
                }

                return train.Candidates;
            })
            .ToList();
        var service = new ReleaseDashboardService(new FakeReleaseRepository(releases), new RiskScoringService());

        var summary = await service.GetSummaryAsync();

        Assert.Equal(5, summary.Kpis.Count);
        Assert.NotEmpty(summary.UpcomingReleases);
        Assert.NotEmpty(summary.RecentEvents);
        Assert.NotEmpty(summary.EnvironmentsAtRisk);
    }
}