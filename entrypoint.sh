#!/bin/sh
set -e

echo "Running DB migrations..."
dotnet /app/migrations/Insert.CurrencyWallet.Infrastructure.SchemaMigrations.dll "$DB_CONNECTION"

echo "Starting app..."
exec dotnet /app/Insert.CurrencyWallet.dll