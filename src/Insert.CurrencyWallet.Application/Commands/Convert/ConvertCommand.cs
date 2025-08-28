using MediatR;

namespace Insert.CurrencyWallet.Application.Commands.Convert;

public record ConvertCommand(int WalletId, string CurrencyCodeFrom, string CurrencyCodeTo, decimal Amount) : IRequest<ConvertResponse>;