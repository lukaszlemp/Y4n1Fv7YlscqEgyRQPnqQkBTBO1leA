using MediatR;

namespace Insert.CurrencyWallet.Application.Commands.Deposit;

public record DepositCommand(int WalletId, string CurrencyCode, decimal Amount) : IRequest<DepositResponse>;