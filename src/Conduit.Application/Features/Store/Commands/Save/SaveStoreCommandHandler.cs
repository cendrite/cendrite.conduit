using Conduit.Application.Abstractions;
using Conduit.Application.Contracts.Providers;
using Conduit.Domain.Common;

namespace Conduit.Application.Features.Store.Commands.Save;

public sealed class SaveStoreCommandHandler(IAccountStoreProvider accountStoreProvider) : ICommandHandler<SaveStoreCommand, SaveStoreDto>
{
    public async ValueTask<Result<SaveStoreDto>> Handle(SaveStoreCommand request, CancellationToken cancellationToken)
        => await accountStoreProvider.SaveStoreAsync(request.ExpectedVersion, request.Ciphertext, request.RecoveryBox, cancellationToken);
}
