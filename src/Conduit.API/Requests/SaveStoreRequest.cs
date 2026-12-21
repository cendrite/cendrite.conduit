namespace Conduit.API.Requests;

internal sealed record SaveStoreRequest
{
    public required int ExpectedVersion { get; init; }
    public required byte[] Ciphertext { get; init; }
    public required byte[] RecoveryBox { get; init; }
}
