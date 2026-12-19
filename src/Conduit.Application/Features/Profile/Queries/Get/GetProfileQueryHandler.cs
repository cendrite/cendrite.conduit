using Conduit.Application.Abstractions;
using Conduit.Application.Contracts.Providers;
using Conduit.Domain.Common;

namespace Conduit.Application.Features.Profile.Queries.Get;

public sealed class GetProfileQueryHandler(IAccountStoreProvider accountStoreProvider) : IQueryHandler<GetProfileQuery, GetProfileDto>
{
    public async ValueTask<Result<GetProfileDto>> Handle(GetProfileQuery request, CancellationToken cancellationToken)
        => await accountStoreProvider.GetProfileAsync(request.Version, cancellationToken);
}
