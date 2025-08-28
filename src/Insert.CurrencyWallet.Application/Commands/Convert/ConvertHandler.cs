using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Application.Commands.Deposit;
using Insert.CurrencyWallet.Application.Mapping;
using Insert.CurrencyWallet.Application.Services;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Insert.CurrencyWallet.Application.Commands.Convert;

internal class ConvertHandler : IRequestHandler<ConvertCommand, ConvertResponse>
{
    private readonly ILogger _logger;
    private readonly IWalletRepository _walletRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExchangeRatesService _exchangeRatesService;

    public ConvertHandler(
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

    public async Task<ConvertResponse> Handle(ConvertCommand request, CancellationToken cancellationToken)
    {
        var wallet = await _walletRepository.GetById(request.WalletId, cancellationToken);

        if (wallet is null)
        {
            throw new EntityNotFoundException(nameof(Wallet), request.WalletId);
        }

        var currencyFromExists = await _exchangeRatesService.ContainsExchangeRate(request.CurrencyCodeFrom);
        if (currencyFromExists == false)
        {
            throw new ApplicationException($"There are no exchange rates for currency {request.CurrencyCodeFrom}");
        }

        var currencyToExists = await _exchangeRatesService.ContainsExchangeRate(request.CurrencyCodeTo);
        if (currencyToExists == false)
        {
            throw new ApplicationException($"There are no exchange rates for currency {request.CurrencyCodeTo}");
        }

        var exchangeRates = await _exchangeRatesService.GetExchangeRates();
        wallet.Convert(request.CurrencyCodeFrom, request.CurrencyCodeTo, request.Amount, exchangeRates);

        _walletRepository.Update(wallet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);


        _logger.LogInformation(LoggingEvents.WalletBalanceChanged, $"Successful convert ({request.Amount} {request.CurrencyCodeFrom} to {request.CurrencyCodeTo}) for wallet {{walletName}}", wallet.Name);

        return new ConvertResponse(wallet.ToDto());
    }
}