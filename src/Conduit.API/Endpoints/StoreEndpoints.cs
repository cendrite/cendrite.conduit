using Conduit.API.Common;
using Conduit.API.Requests;
using Conduit.Application.Features.Store.Commands.Save;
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
    }
}
