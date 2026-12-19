using Conduit.Application.Features.Store.Commands.Save;
using Conduit.Domain.Common;

namespace Conduit.Application.Contracts.Providers;

public interface IAccountStoreProvider
{
    Task<Result<SaveStoreDto>> SaveStoreAsync(int expectedVersion, byte[] ciphertext, CancellationToken ct = default);
}
