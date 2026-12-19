using Conduit.Application.Abstractions;
using Conduit.Application.Contracts.Providers;
using Conduit.Domain.Common;

namespace Conduit.Application.Features.Account.Commands.Delete;

public sealed class DeleteAccountCommandHandler(IIdentityUserProvider identityUserProvider) : ICommandHandler<DeleteAccountCommand>
{
    public async ValueTask<Result> Handle(DeleteAccountCommand request, CancellationToken ct)
    {
        return await identityUserProvider.DeleteAccountAsync(ct);
    }
}
