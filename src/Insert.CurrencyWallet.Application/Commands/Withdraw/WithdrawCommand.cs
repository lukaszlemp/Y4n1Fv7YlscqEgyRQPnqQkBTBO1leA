using MediatR;

namespace Insert.CurrencyWallet.Application.Commands.Withdraw;

public record WithdrawCommand(int WalletId, string CurrencyCode, decimal Amount) : IRequest<WithdrawResponse>;