@echo off
echo ========================================
echo SYNCHRONO PRMS - Database Setup Script
echo ========================================
echo.

cd IT15_FinalProj

echo [1/3] Removing old migrations (if any)...
dotnet ef migrations remove --force
echo.

echo [2/3] Creating new migration...
dotnet ef migrations add InitialCreate
echo.

echo [3/3] Updating database...
dotnet ef database update
echo.

echo ========================================
echo Database setup complete!
echo ========================================
echo.
echo Default Login Credentials:
echo Username: admin
echo Password: Admin@123
echo.
echo Press any key to exit...
pause > nul
