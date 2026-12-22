using System.ComponentModel.DataAnnotations;
using StackExchange.Redis;

namespace Conduit.Infrastructure.Settings;

public sealed record ValkeySettings
{
    [Required]
    public required string Host { get; init; }

    [Range(1, 65535)]
    public required int Port { get; init; }

    [Required]
    public required string User { get; init; }

    [Required]
    public required string Password { get; init; }

    public ConfigurationOptions ToConfigurationOptions() => new()
    {
        EndPoints = { { Host, Port } },
        User = User,
        Password = Password
    };
}
