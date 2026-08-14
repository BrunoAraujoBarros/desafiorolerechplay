$ErrorActionPreference = "Stop"
$baseUrl = if ($env:BASE_URL) { $env:BASE_URL } else { "http://localhost:5100" }

$live = Invoke-RestMethod "$baseUrl/health/live"
$ready = Invoke-RestMethod "$baseUrl/health/ready"
$search = Invoke-RestMethod "$baseUrl/api/incidents/orders/search?customerId=4589"
$page = Invoke-RestMethod "$baseUrl/api/incidents/orders?page=8000&pageSize=50"
$report = Invoke-RestMethod "$baseUrl/api/incidents/reports/status-summary?take=10000"
$checkout = Invoke-RestMethod "$baseUrl/api/incidents/checkout?mode=success" -Method Post

if ($live.status -ne "healthy" -or $ready.status -ne "healthy") { throw "Health checks falharam." }
if ($search.recordsReturned -lt 1) { throw "A busca não retornou pedidos." }
if ($page.recordsReturned -ne 50) { throw "A paginação não retornou 50 pedidos." }
if ($report.summary.Count -ne 5) { throw "O relatório não retornou cinco status." }
if ($checkout.outcome -ne "completed") { throw "O checkout de sucesso falhou." }

Write-Host "Smoke test concluído com sucesso em $baseUrl"
