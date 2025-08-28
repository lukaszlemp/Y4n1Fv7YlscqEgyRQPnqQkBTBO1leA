using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Application.Mapping;
using Insert.CurrencyWallet.Application.Services;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Insert.CurrencyWallet.Application.Commands.Deposit;

internal class DepositHandler : IRequestHandler<DepositCommand, DepositResponse>
{
    private readonly ILogger _logger;
    private readonly IWalletRepository _walletRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExchangeRatesService _exchangeRatesService;

    public DepositHandler(
        IWalletRepository walletRepository,
        IUnitOfWork unitOfWork,
        IExchangeRatesService exchangeRatesService,
        ILoggerFactory loggerFactory)
    {
        _walletRepository = walletRepository;
        _unitOfWork = unitOfWork;
        _exchangeRatesService = exchangeRatesService;
        _logger = loggerFactory.CreateLogger<DepositHandler>();
    }

    public async Task<DepositResponse> Handle(DepositCommand request, CancellationToken cancellationToken)
    {
        var wallet = await _walletRepository.GetById(request.WalletId, cancellationToken);

        if (wallet is null)
        {
            throw new EntityNotFoundException(nameof(Wallet), request.WalletId);
        }

        var currencyExists = await _exchangeRatesService.ContainsExchangeRate(request.CurrencyCode);
        if (currencyExists == false)
        {
            throw new ApplicationException($"There are no exchange rates for currency {request.CurrencyCode}");
        }

        wallet.Deposit(request.CurrencyCode, request.Amount);
        
        _walletRepository.Update(wallet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(LoggingEvents.WalletBalanceChanged, $"Successful deposit ({request.Amount} {request.CurrencyCode}) for wallet {{walletName}}", wallet.Name);

        return new DepositResponse(wallet.ToDto());
    }
}