using Conduit.Application.Abstractions;

namespace Conduit.Application.Features.Store.Commands.Save;

public sealed record SaveStoreCommand : ICommand<SaveStoreDto>
{
    public required int ExpectedVersion { get; init; }
    public required byte[] Ciphertext { get; init; }
    public required byte[] RecoveryBox { get; init; }
}
