# setup.ps1
param(
    [string]$dbName = "CondominioDB",
    [string]$dbUser = "postgres",
    [string]$dbPassword = "[SUASENHA]",
    [string]$dbHost = "localhost",
    [int]$dbPort = 5432
)

Write-Host "=== Configuração do ambiente ==="

# Criação do banco de dados
Write-Host "Verificando se o banco $dbName já existe..."
$env:PGPASSWORD = $dbPassword
$dbExists = & psql -h $dbHost -U $dbUser -p $dbPort -tAc "SELECT 1 FROM pg_database WHERE datname='$dbName';"

if ($dbExists -eq "1") {
    Write-Host "Banco $dbName já existe. Pulando criação..."
} else {
    Write-Host "Criando banco de dados $dbName..."
    & psql -h $dbHost -U $dbUser -p $dbPort -c "CREATE DATABASE \"$dbName\";"
    Write-Host "Banco $dbName criado com sucesso!"
}

# Executar migrations (caminhos relativos corretos à raiz da solução)
Write-Host "Executando migrations..."
dotnet ef database update `
    --project ./CondominioHyrule.Infrastructure/CondominioHyrule.Infrastructure.csproj `
    --startup-project ./CondominioHyrule.API/CondominioHyrule.API.csproj

Write-Host "=== Setup concluído com sucesso! ==="
