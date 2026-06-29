using FluentValidation;
using GrowthOS.BuildingBlocks;
using GrowthOS.Identity.Infrastructure;
using GrowthOS.Missions.Application;
using GrowthOS.Missions.Infrastructure;
using GrowthOS.Missions.Presentation;
using MediatR;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GrowthOS.Bootstrapper;

public static class DependencyInjection
{
    public static IServiceCollection AddGrowthOS(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddBuildingBlocks();

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(typeof(MissionsApplicationAssembly).Assembly);
        });

        services.AddValidatorsFromAssembly(typeof(MissionsApplicationAssembly).Assembly);

        services.AddIdentityInfrastructure(configuration);
        services.AddMissionsInfrastructure(configuration);

        return services;
    }

    public static IEndpointRouteBuilder MapGrowthOSModules(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapMissionsEndpoints();
        return endpoints;
    }
}
