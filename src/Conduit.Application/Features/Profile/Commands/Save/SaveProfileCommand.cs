using Conduit.Application.Abstractions;

namespace Conduit.Application.Features.Profile.Commands.Save;

public sealed record SaveProfileCommand : ICommand
{
    public required string Version { get; init; }
    public required byte[] Ciphertext { get; init; }
    public byte[]? Avatar { get; init; }
}
