using Conduit.Application.Abstractions;

namespace Conduit.Application.Features.Profile.Queries.Get;

public sealed record GetProfileQuery(string Version) : IQuery<GetProfileDto>;
