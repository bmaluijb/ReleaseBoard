using Microsoft.EntityFrameworkCore;

namespace ReleaseBoard.Infrastructure.Data;

public sealed class ReleaseBoardDbInitializer(ReleaseBoardDbContext dbContext)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (await dbContext.ReleaseTrains.AnyAsync(cancellationToken))
        {
            return;
        }

        dbContext.ReleaseTrains.AddRange(ReleaseBoardSeedData.CreateReleaseTrains(DateTime.UtcNow));
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}