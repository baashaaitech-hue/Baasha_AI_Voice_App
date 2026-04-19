# Baasha AI — Dev startup script
# Run from D:\Baasha_AI: .\start-dev.ps1

Write-Host "Starting Baasha AI dev environment..." -ForegroundColor Cyan

# 1. Start Redis (if not already running in Docker)
$redisRunning = docker ps --filter "name=baasha_redis" --filter "status=running" -q
if (-not $redisRunning) {
    Write-Host "Starting Redis container..." -ForegroundColor Yellow
    docker start baasha_redis 2>$null
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Redis container not found — starting via docker compose..." -ForegroundColor Yellow
        docker compose up redis -d
    }
} else {
    Write-Host "Redis already running." -ForegroundColor Green
}

# 2. Start .NET API in a new PowerShell tab
Write-Host "Starting .NET API on http://localhost:5000 ..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", `
    "cd D:\Baasha_AI\backend; Write-Host 'Baasha AI — .NET API' -ForegroundColor Cyan; dotnet watch run --project src/BaashaAI.API/BaashaAI.API.csproj"

# 3. Start Angular in a new PowerShell tab
Write-Host "Starting Angular on http://localhost:4200 ..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", `
    "cd D:\Baasha_AI\frontend; Write-Host 'Baasha AI — Angular' -ForegroundColor Cyan; ng serve"

Write-Host ""
Write-Host "All services starting:" -ForegroundColor Green
Write-Host "  API      -> http://localhost:5000/swagger" -ForegroundColor White
Write-Host "  Angular  -> http://localhost:4200" -ForegroundColor White
Write-Host "  Redis UI -> http://localhost:8001  (if Redis Stack)" -ForegroundColor White
Write-Host ""
Write-Host "Press any key to open VS Code workspace..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
code D:\Baasha_AI\baasha-ai.code-workspace
