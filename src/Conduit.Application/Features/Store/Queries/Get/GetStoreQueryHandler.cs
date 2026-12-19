using Conduit.Application.Abstractions;
using Conduit.Application.Contracts.Providers;
using Conduit.Domain.Common;

namespace Conduit.Application.Features.Store.Queries.Get;

public sealed class GetStoreQueryHandler(IAccountStoreProvider accountStoreProvider) : IQueryHandler<GetStoreQuery, GetStoreDto>
{
    public async ValueTask<Result<GetStoreDto>> Handle(GetStoreQuery request, CancellationToken cancellationToken)
        => await accountStoreProvider.GetStoreAsync(cancellationToken);
}
