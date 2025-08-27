using Insert.CurrencyWallet.Domain.Entities;

namespace Insert.CurrencyWallet.Domain.Repository;

public interface IWalletRepository
{
    Task<IEnumerable<Wallet>> GetWallets(CancellationToken cancellationToken = default);
    Task<Wallet?> GetById(int id, CancellationToken cancellationToken = default);
    Task Add(Wallet wallet, CancellationToken cancellationToken = default);
    void Update(Wallet wallet);
}