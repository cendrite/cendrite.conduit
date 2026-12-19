using Conduit.Application.Abstractions;
using Conduit.Application.Features.Device.Queries.GetDeviceChain;

namespace Conduit.Application.Features.Account.Queries.LookupUser;

public sealed record LookupUserQuery : IQuery<DeviceChainDto>
{
    public required string Tag { get; init; }
}
