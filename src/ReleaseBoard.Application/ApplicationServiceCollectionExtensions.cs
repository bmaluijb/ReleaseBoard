using Microsoft.Extensions.DependencyInjection;
using ReleaseBoard.Application.Services;

namespace ReleaseBoard.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddReleaseBoardApplication(this IServiceCollection services)
    {
        services.AddScoped<IRiskScoringService, RiskScoringService>();
        services.AddScoped<IReleaseQueryService, ReleaseQueryService>();
        services.AddScoped<IReleaseDashboardService, ReleaseDashboardService>();

        return services;
    }
}