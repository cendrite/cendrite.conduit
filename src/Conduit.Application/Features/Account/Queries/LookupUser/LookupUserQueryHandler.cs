using Conduit.Application.Abstractions;
using Conduit.Application.Contracts.Providers;
using Conduit.Application.Features.Device.Queries.GetDeviceChain;
using Conduit.Domain.Common;

namespace Conduit.Application.Features.Account.Queries.LookupUser;

public sealed class LookupUserQueryHandler(IIdentityUserProvider provider) : IQueryHandler<LookupUserQuery, DeviceChainDto>
{
    public async ValueTask<Result<DeviceChainDto>> Handle(LookupUserQuery q, CancellationToken ct)
        => await provider.LookupUserAsync(q.Tag, ct);
}
