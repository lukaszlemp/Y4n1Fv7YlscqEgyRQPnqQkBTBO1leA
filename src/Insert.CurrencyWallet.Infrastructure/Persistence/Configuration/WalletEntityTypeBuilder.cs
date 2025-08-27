using Insert.CurrencyWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Insert.CurrencyWallet.Infrastructure.Persistence.Configuration;

internal class WalletEntityTypeBuilder : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired();

        builder.Navigation(p => p.Balances)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(p => p.Balances);

        builder.HasIndex(p => p.Name)
            .IsUnique();
    }
}