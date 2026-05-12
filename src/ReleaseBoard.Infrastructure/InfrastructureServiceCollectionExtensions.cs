using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReleaseBoard.Application.Abstractions;
using ReleaseBoard.Infrastructure.Data;
using ReleaseBoard.Infrastructure.Repositories;

namespace ReleaseBoard.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddReleaseBoardInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ReleaseBoardDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IReleaseRepository, EfReleaseRepository>();
        services.AddScoped<ReleaseBoardDbInitializer>();

        return services;
    }
}