using GrowthOS.Missions.Application.Today;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace GrowthOS.Missions.Presentation;

public static class TodayEndpoints
{
    public static IEndpointRouteBuilder MapMissionsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1");

        group.MapGet("/today", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new GetTodayStatusQuery(), cancellationToken);
            return Results.Ok(response);
        })
        .AllowAnonymous()
        .WithName("GetTodayStatus")
        .WithTags("Foundation");

        return endpoints;
    }
}
