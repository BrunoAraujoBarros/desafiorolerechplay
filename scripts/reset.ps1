$ErrorActionPreference = "Stop"

Write-Host "Removendo containers e o volume local do desafio..."
docker compose down --volumes --remove-orphans
Write-Host "Ambiente removido. Execute 'docker compose up --build' para recriar a massa."

