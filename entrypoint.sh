#!/bin/sh
set -e

until pg_isready -h postgres -p 5432 -U dbuser; do #wait till progress is ready - otherwise migrations will fail
  echo "Waiting for Postgres..."
  sleep 2
done


echo "Running DB migrations..."
dotnet /app/migrations/Insert.CurrencyWallet.Infrastructure.SchemaMigrations.dll "$DB_CONNECTION"

echo "Starting app..."
exec dotnet /app/Insert.CurrencyWallet.dll