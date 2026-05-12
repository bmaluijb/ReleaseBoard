using ReleaseBoard.Domain.Enums;
using ReleaseBoard.Infrastructure.Data;

namespace ReleaseBoard.Tests;

public sealed class SeedDataTests
{
    [Fact]
    public void CreateReleaseTrains_ProvidesWorkshopScaleData()
    {
        var trains = ReleaseBoardSeedData.CreateReleaseTrains(DateTime.UtcNow);
        var releases = trains.SelectMany(train => train.Candidates).ToList();

        Assert.True(trains.Count >= 3);
        Assert.True(releases.Count >= 6);
        Assert.Contains(releases, release => release.Stage == ReleaseStage.Production);
        Assert.All(releases, release => Assert.NotEmpty(release.Environments));
        Assert.All(releases, release => Assert.NotEmpty(release.WorkItems));
    }
}