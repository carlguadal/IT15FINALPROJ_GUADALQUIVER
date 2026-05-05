# SYNCHRONO PRMS - Database Setup Script (PowerShell)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "SYNCHRONO PRMS - Database Setup Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Set-Location IT15_FinalProj

Write-Host "[1/3] Removing old migrations (if any)..." -ForegroundColor Yellow
dotnet ef migrations remove --force
Write-Host ""

Write-Host "[2/3] Creating new migration..." -ForegroundColor Yellow
dotnet ef migrations add InitialCreate
Write-Host ""

Write-Host "[3/3] Updating database..." -ForegroundColor Yellow
dotnet ef database update
Write-Host ""

Write-Host "========================================" -ForegroundColor Green
Write-Host "Database setup complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Default Login Credentials:" -ForegroundColor Cyan
Write-Host "Username: admin" -ForegroundColor White
Write-Host "Password: Admin@123" -ForegroundColor White
Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
