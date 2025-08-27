using Insert.CurrencyWallet.Application.Mapping;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Insert.CurrencyWallet.Application.Queries.GetWallet;

internal class GetWalletHandler : IRequestHandler<GetWalletQuery, GetWalletResponse>
{
    private readonly ILogger _logger;
    private readonly IWalletRepository _walletRepository;

    public GetWalletHandler(
        IWalletRepository walletRepository, 
        ILoggerFactory loggerFactory)
    {
        _walletRepository = walletRepository;
        _logger = loggerFactory.CreateLogger<GetWalletHandler>();
    }

    public async Task<GetWalletResponse> Handle(GetWalletQuery request, CancellationToken cancellationToken)
    {
        var wallet = await _walletRepository.GetById(request.WalletId, cancellationToken);

        if (wallet is null)
        {
            throw new EntityNotFoundException(nameof(Wallet), request.WalletId);
        }

        _logger.LogInformation(LoggingEvents.WalletsRetrieved, "Wallet {walletId} retrieved", request.WalletId);

        return new GetWalletResponse(wallet.ToDto());
    }
}