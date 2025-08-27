using Insert.CurrencyWallet.Application.Mapping;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Domain.Repository;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Insert.CurrencyWallet.Application.Queries.ListWallets;

internal class ListWalletsHandler : IRequestHandler<ListWalletsQuery, ListWalletsResponse>
{
    private readonly ILogger _logger;
    private readonly IWalletRepository _walletRepository;

    public ListWalletsHandler(
        IWalletRepository walletRepository, 
        ILoggerFactory loggerFactory)
    {
        _walletRepository = walletRepository;
        _logger = loggerFactory.CreateLogger<ListWalletsHandler>();
    }

    public async Task<ListWalletsResponse> Handle(ListWalletsQuery request, CancellationToken cancellationToken)
    {
        var wallets = await _walletRepository.GetWallets(cancellationToken);
        
        _logger.LogInformation(LoggingEvents.WalletsRetrieved, $"Retrieved {wallets.Count} wallets");

        var dtos = wallets.Select(p => p.ToDto()).ToList();
        return new ListWalletsResponse(dtos);
    }
}