using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Insert.CurrencyWallet.Application.Commands.CreateWallet;

internal class CreateWalletHandler : IRequestHandler<CreateWalletCommand, CreateWalletResponse>
{
    private readonly ILogger _logger;

    private readonly IWalletRepository _walletRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateWalletHandler(
        IWalletRepository walletRepository,
        IUnitOfWork unitOfWork,
        ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<CreateWalletHandler>();
        _walletRepository = walletRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateWalletResponse> Handle(CreateWalletCommand request, CancellationToken cancellationToken)
    {
        if (await _walletRepository.CheckWalletExists(request.Name, cancellationToken))
        {
            throw new DomainException($"Wallet with name {request.Name} already exists");
        }

        var newWallet = new Wallet(request.Name);
        await _walletRepository.Add(newWallet, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(LoggingEvents.WalletCreated, "Wallet {walletName} successfully created", request.Name);

        return new CreateWalletResponse(newWallet.Id);
    }
}