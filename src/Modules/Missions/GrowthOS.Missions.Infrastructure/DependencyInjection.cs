using GrowthOS.Missions.Application.Today;
using GrowthOS.Missions.Infrastructure.Persistence;
using GrowthOS.Missions.Infrastructure.Today;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GrowthOS.Missions.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMissionsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<MissionsDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("GrowthOS")));

        services.AddScoped<ITodayStatusRepository, EfTodayStatusRepository>();

        return services;
    }
}
