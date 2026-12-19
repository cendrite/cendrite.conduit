using Conduit.Application.Abstractions;
using Conduit.Application.Contracts.Providers;
using Conduit.Domain.Common;

namespace Conduit.Application.Features.Profile.Commands.Save;

public sealed class SaveProfileCommandHandler(IAccountStoreProvider accountStoreProvider) : ICommandHandler<SaveProfileCommand>
{
    public async ValueTask<Result> Handle(SaveProfileCommand request, CancellationToken cancellationToken)
        => await accountStoreProvider.SaveProfileAsync(request.Version, request.Ciphertext, request.Avatar, cancellationToken);
}
