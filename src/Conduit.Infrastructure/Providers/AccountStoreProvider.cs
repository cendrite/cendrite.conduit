using System.Net.Http.Json;
using Conduit.Application.Contracts.Providers;
using Conduit.Application.Features.Profile.Queries.Get;
using Conduit.Application.Features.Store.Commands.Save;
using Conduit.Application.Features.Store.Queries.Get;
using Conduit.Domain.Common;
using Conduit.Infrastructure.Constants;
using Conduit.Infrastructure.Extensions;
using Microsoft.Extensions.Logging;

namespace Conduit.Infrastructure.Providers;

internal sealed class AccountStoreProvider(
    IHttpClientFactory clientFactory,
    ILogger<AccountStoreProvider> logger)
    : IAccountStoreProvider
{
    private readonly HttpClient _client = clientFactory.CreateClient(ClientNames.AccountStoreClient);
    private readonly HttpClient _profileClient = clientFactory.CreateClient(ClientNames.AccountStoreProfileClient);

    public async Task<Result<GetStoreDto>> GetStoreAsync(CancellationToken ct = default)
    {
        var response = await _client.GetAsync("store", ct);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("AccountStoreClient failed with status code {ResponseStatusCode}", response.StatusCode);
            return await response.ToFailureResultAsync<GetStoreDto>(ct);
        }

        var dto = await response.Content.ReadFromJsonAsync<GetStoreDto>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Response content is null");

        return Result.Ok(dto);
    }

    public async Task<Result<SaveStoreDto>> SaveStoreAsync(int expectedVersion, byte[] ciphertext, byte[] recoveryBox, CancellationToken ct = default)
    {
        var response = await _client.PostAsJsonAsync(
            "store",
            new
            {
                ExpectedVersion = expectedVersion,
                Ciphertext = ciphertext,
                RecoveryBox = recoveryBox
            },
            ct);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("AccountStoreClient failed with status code {ResponseStatusCode}", response.StatusCode);
            return await response.ToFailureResultAsync<SaveStoreDto>(ct);
        }

        var dto = await response.Content.ReadFromJsonAsync<SaveStoreDto>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Response content is null");

        return Result.Ok(dto);
    }

    public async Task<Result> SaveProfileAsync(string version, byte[] ciphertext, byte[]? avatar, CancellationToken ct = default)
    {
        var response = await _client.PostAsJsonAsync(
            "profile",
            new
            {
                Version = version,
                Ciphertext = ciphertext,
                Avatar = avatar
            },
            ct);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("AccountStoreClient failed with status code {ResponseStatusCode}", response.StatusCode);
            return await response.ToFailureResultAsync(ct);
        }

        return Result.Ok();
    }

    public async Task<Result<GetProfileDto>> GetProfileAsync(string version, CancellationToken ct = default)
    {
        var response = await _profileClient.GetAsync($"profile/{Uri.EscapeDataString(version)}", ct);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("AccountStoreProfileClient failed with status code {ResponseStatusCode}", response.StatusCode);
            return await response.ToFailureResultAsync<GetProfileDto>(ct);
        }

        var dto = await response.Content.ReadFromJsonAsync<GetProfileDto>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Response content is null");

        return Result.Ok(dto);
    }
}
