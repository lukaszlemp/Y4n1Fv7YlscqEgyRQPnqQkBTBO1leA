using Insert.CurrencyWallet.Infrastructure.SchemaMigrations;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Migrations runner loaded.");

var connectionString = args[0];//"ArgsParser.GetConnectionStringArguments(args);
if (connectionString is null)
{
    throw new ArgumentException(nameof(args));
}

var migrationsRunnerFactory = new MigrationsRunnerFactory();
using var walletDbContext = migrationsRunnerFactory.CreateDbContext(connectionString);

walletDbContext.Database.EnsureCreated();

var pendingMigrations = walletDbContext.Database.GetPendingMigrations().ToList();
if (pendingMigrations.Any())
{
    
    Console.WriteLine($"Found {pendingMigrations.Count} migrations.");
    Console.WriteLine("Updating database");
    walletDbContext.Database.Migrate();
    Console.WriteLine("Update succeed");
}
else
{
    Console.WriteLine("Database schema is up to date");
}

Console.WriteLine("Done");