# Script to replace all .Name references with .FullName in views

$files = @(
    "IT15_FinalProj/Views/TimeLogs/Index.cshtml",
    "IT15_FinalProj/Views/TimeLogs/Delete.cshtml",
    "IT15_FinalProj/Views/Tasks/Index.cshtml",
    "IT15_FinalProj/Views/Tasks/Details.cshtml",
    "IT15_FinalProj/Views/Tasks/Delete.cshtml",
    "IT15_FinalProj/Views/Resources/Index.cshtml",
    "IT15_FinalProj/Views/Resources/Details.cshtml",
    "IT15_FinalProj/Views/Resources/Delete.cshtml",
    "IT15_FinalProj/Views/Reports/Index.cshtml",
    "IT15_FinalProj/Views/Reports/Delete.cshtml",
    "IT15_FinalProj/Views/Projects/Index.cshtml",
    "IT15_FinalProj/Views/Projects/Details.cshtml",
    "IT15_FinalProj/Views/Projects/Delete.cshtml",
    "IT15_FinalProj/Views/Dashboard/Index.cshtml",
    "IT15_FinalProj/Views/Users/Roles.cshtml",
    "IT15_FinalProj/Controllers/ResourcesController.cs"
)

foreach ($file in $files) {
    if (Test-Path $file) {
        Write-Host "Updating $file..." -ForegroundColor Yellow
        $content = Get-Content $file -Raw
        $content = $content -replace '\?\.Name', '?.FullName'
        $content = $content -replace '\.Name\[', '.FullName['
        $content = $content -replace '\.Name\s*\?\?', '.FullName ??'
        Set-Content $file -Value $content -NoNewline
        Write-Host "Updated" -ForegroundColor Green
    } else {
        Write-Host "File not found: $file" -ForegroundColor Red
    }
}

Write-Host "Done!" -ForegroundColor Cyan
