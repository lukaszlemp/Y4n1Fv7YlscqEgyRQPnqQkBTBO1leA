using Insert.CurrencyWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Insert.CurrencyWallet.Infrastructure.Persistence.Configuration;

internal class WalletBalanceEntityTypeBuilder : IEntityTypeConfiguration<WalletBalance>
{
    public void Configure(EntityTypeBuilder<WalletBalance> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.CurrencyCode)
            .IsRequired();

        builder.Property(p => p.Amount)
            .IsRequired();

        builder.HasIndex(p => p.WalletId);

        builder.HasIndex(p => new {p.WalletId, p.CurrencyCode})
            .IsUnique();

        builder.HasOne<Wallet>()
            .WithMany(p => p.Balances)
            .HasForeignKey(p => p.WalletId);
    }
}