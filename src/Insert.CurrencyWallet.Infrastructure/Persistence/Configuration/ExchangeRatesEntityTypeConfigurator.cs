using System.Text.Json;
using System.Text.Json.Serialization;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Insert.CurrencyWallet.Infrastructure.Persistence.Configuration;

internal class ExchangeRatesEntityTypeConfigurator : IEntityTypeConfiguration<ExchangeRates>
{
    public void Configure(EntityTypeBuilder<ExchangeRates> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Rates)
            .HasConversion(
                rates => JsonSerializer.Serialize(rates, (JsonSerializerOptions?)null), 
                json => JsonSerializer.Deserialize<List<ExchangeRateItemVo>>(json, (JsonSerializerOptions?)null)!)
            .IsRequired()
            .HasColumnType("jsonb");
    }
}