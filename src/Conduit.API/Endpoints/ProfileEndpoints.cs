using Conduit.API.Common;
using Conduit.API.Requests;
using Conduit.Application.Features.Profile.Commands.Save;
using Conduit.Application.Features.Profile.Queries.Get;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Conduit.API.Endpoints;

internal sealed class ProfileEndpoints : IEndpoint
{
    public void MapRoutes(IEndpointRouteBuilder routeBuilder)
    {
        var group = routeBuilder.MapGroup("api/profile")
            .WithTags("profile");

        group.MapPost("/", async (
                [FromBody] SaveProfileRequest req,
                ISender sender,
                CancellationToken ct) =>
            {
                var result = await sender.Send(new SaveProfileCommand
                {
                    Version = req.Version,
                    Ciphertext = req.Ciphertext,
                    Avatar = req.Avatar
                }, ct);

                return result.Success ? Results.Ok() : result.ToProblemDetails();
            })
            .RequireAuthorization()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapGet("/{version}", async (string version, ISender sender, CancellationToken ct) =>
            {
                var result = await sender.Send(new GetProfileQuery(version), ct);
                return result.Success ? Results.Ok(result.Value) : result.ToProblemDetails();
            })
            .Produces<GetProfileDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
