namespace Conduit.API.Requests;

internal sealed record SaveProfileRequest
{
    public required string Version { get; init; }
    public required byte[] Ciphertext { get; init; }
    public byte[]? Avatar { get; init; }
}
