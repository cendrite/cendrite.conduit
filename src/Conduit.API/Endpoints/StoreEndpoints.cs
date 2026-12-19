using Conduit.API.Common;
using Conduit.API.Requests;
using Conduit.Application.Features.Profile.Commands.Save;
using Conduit.Application.Features.Store.Commands.Save;
using Conduit.Application.Features.Store.Queries.Get;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Conduit.API.Endpoints;

internal sealed class StoreEndpoints : IEndpoint
{
    public void MapRoutes(IEndpointRouteBuilder routeBuilder)
    {
        var group = routeBuilder.MapGroup("api/store")
            .WithTags("store")
            .RequireAuthorization()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            {
                var result = await sender.Send(new GetStoreQuery(), ct);
                return result.Success ? Results.Ok(result.Value) : result.ToProblemDetails();
            })
            .Produces<GetStoreDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
                [FromBody] SaveStoreRequest req,
                ISender sender,
                CancellationToken ct) =>
            {
                var result = await sender.Send(new SaveStoreCommand
                {
                    ExpectedVersion = req.ExpectedVersion,
                    Ciphertext = req.Ciphertext
                }, ct);

                return result.Success ? Results.Ok(result.Value) : result.ToProblemDetails();
            })
            .Produces<SaveStoreDto>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("profile", async (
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
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
