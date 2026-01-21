$outputFile = "holbill-codigo.txt"

# Extensiones para .NET + Angular + Configuración
$extensions = @(
    # Backend .NET
    "*.cs", "*.csproj", "*.sln",
    
    # Frontend Angular
    "*.ts", "*.html", "*.scss", "*.css",
    
    # Configuración (ambos)
    "*.json", "*.yaml", "*.yml", "*.xml",
    
    # Documentación
    "*.md"
)

# Carpetas a excluir
$excludeFolders = @(
    # .NET
    "bin", "obj", ".vs",
    
    # Angular
    "node_modules", "dist", ".angular",
    
    # General
    ".git", ".vscode", ".idea", "files"
)

Write-Host "Generando archivo consolidado..." -ForegroundColor Cyan
Write-Host "Extensiones incluidas: $($extensions -join ', ')" -ForegroundColor Yellow
Write-Host "Carpetas excluidas: $($excludeFolders -join ', ')" -ForegroundColor Yellow
Write-Host ""

$fileCount = 0

Get-ChildItem -Path "." -Recurse -Include $extensions | 
    Where-Object { 
        $path = $_.FullName
        -not ($excludeFolders | Where-Object { $path -like "*\$_\*" })
    } |
    ForEach-Object { 
        $fileCount++
        Write-Host "Procesando: $($_.FullName)" -ForegroundColor Gray
        "// ========== $($_.FullName) ==========" 
        Get-Content $_.FullName -Raw -ErrorAction SilentlyContinue
        "`n"
    } | Out-File -FilePath $outputFile -Encoding UTF8

Write-Host ""
Write-Host "✓ Archivo generado: $outputFile" -ForegroundColor Green
Write-Host "✓ Total de archivos procesados: $fileCount" -ForegroundColor Green
Write-Host ""
Write-Host "Puedes subir este archivo al proyecto de Claude." -ForegroundColor Cyan