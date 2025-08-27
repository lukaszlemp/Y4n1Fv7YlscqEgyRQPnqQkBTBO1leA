using System.Text.Json;
using Insert.CurrencyWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Insert.CurrencyWallet.Infrastructure.Persistence.Configuration;

internal class ExchangeRatesEntityTypeConfigurator : IEntityTypeConfiguration<ExchangeRates>
{
    public void Configure(EntityTypeBuilder<ExchangeRates> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Rates)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasConversion(
                rates => JsonSerializer.Serialize(rates, (JsonSerializerOptions?)null), 
                json => JsonSerializer.Deserialize<Dictionary<string, decimal>>(json, (JsonSerializerOptions?)null)!)
            .IsRequired()
            .HasColumnType("jsonb");
    }
}