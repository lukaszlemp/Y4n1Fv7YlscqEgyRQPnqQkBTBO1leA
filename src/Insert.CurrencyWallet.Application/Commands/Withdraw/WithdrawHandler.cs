using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Application.Commands.Deposit;
using Insert.CurrencyWallet.Application.Mapping;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Insert.CurrencyWallet.Application.Commands.Withdraw;

internal class WithdrawHandler : IRequestHandler<WithdrawCommand, WithdrawResponse>
{
    private readonly ILogger _logger;
    private readonly IWalletRepository _walletRepository;
    private readonly IUnitOfWork _unitOfWork;

    public WithdrawHandler(
        IWalletRepository walletRepository,
        IUnitOfWork unitOfWork,
        ILoggerFactory loggerFactory)
    {
        _walletRepository = walletRepository;
        _unitOfWork = unitOfWork;
        _logger = loggerFactory.CreateLogger<DepositHandler>();
    }

    public async Task<WithdrawResponse> Handle(WithdrawCommand request, CancellationToken cancellationToken)
    {
        var wallet = await _walletRepository.GetById(request.WalletId, cancellationToken);

        if (wallet is null)
        {
            throw new EntityNotFoundException(nameof(Wallet), request.WalletId);
        }

        wallet.Withdraw(request.CurrencyCode, request.Amount);

        _walletRepository.Update(wallet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(LoggingEvents.WalletBalanceChanged, $"Successful withdraw ({request.Amount} {request.CurrencyCode}) from wallet {wallet.Name}");

        return new WithdrawResponse(wallet.ToDto());
    }
}