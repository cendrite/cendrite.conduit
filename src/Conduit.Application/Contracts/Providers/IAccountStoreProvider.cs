using Conduit.Application.Features.Profile.Queries.Get;
using Conduit.Application.Features.Store.Commands.Save;
using Conduit.Application.Features.Store.Queries.Get;
using Conduit.Domain.Common;

namespace Conduit.Application.Contracts.Providers;

public interface IAccountStoreProvider
{
    Task<Result<GetStoreDto>> GetStoreAsync(CancellationToken ct = default);
    Task<Result<SaveStoreDto>> SaveStoreAsync(int expectedVersion, byte[] ciphertext, byte[] recoveryBox, CancellationToken ct = default);
    Task<Result> SaveProfileAsync(string version, byte[] ciphertext, byte[]? avatar, CancellationToken ct = default);
    Task<Result<GetProfileDto>> GetProfileAsync(string version, CancellationToken ct = default);
}
