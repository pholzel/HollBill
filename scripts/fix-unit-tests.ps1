# Script to fix unit test compilation errors

# Fix ProductoServiceTests.cs - add ILogger
$file = "C:\Users\pholz\source\HolSoft\repos\HolBill\tests\HolBill.UnitTests\Services\ProductoServiceTests.cs"
$content = Get-Content $file -Raw
$content = $content -replace '(private readonly Mock<IMapper> _mapperMock;)', '$1`r`n    private readonly Mock<Microsoft.Extensions.Logging.ILogger<ProductoService>> _loggerMock;'
$content = $content -replace '(_mapperMock = new Mock<IMapper>\(\);)', '$1`r`n        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<ProductoService>>();'
$content = $content -replace '(new ProductoService\(\s+_unitOfWorkMock\.Object,\s+_currentUserMock\.Object,\s+_tenantServiceMock\.Object,\s+_mapperMock\.Object)\);', '$1,`r`n            _loggerMock.Object);'
Set-Content $file $content

# Fix TenantServiceTests.cs - add ILogger
$file = "C:\Users\pholz\source\HolSoft\repos\HolBill\tests\HolBill.UnitTests\Services\TenantServiceTests.cs"
$content = Get-Content $file -Raw
$content = $content -replace '(private readonly Mock<IStorageService> _storageServiceMock;)', '$1`r`n    private readonly Mock<Microsoft.Extensions.Logging.ILogger<TenantService>> _loggerMock;'
$content = $content -replace '(_storageServiceMock = new Mock<IStorageService>\(\);)', '$1`r`n        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<TenantService>>();'
$content = $content -replace '(new TenantService\(\s+_unitOfWorkMock\.Object,\s+_currentUserMock\.Object,\s+_storageServiceMock\.Object)\);', '$1,`r`n            _loggerMock.Object);'
Set-Content $file $content

# Fix ComprobanteServiceTests.cs - add ILogger
$file = "C:\Users\pholz\source\HolSoft\repos\HolBill\tests\HolBill.UnitTests\Services\ComprobanteServiceTests.cs"
$content = Get-Content $file -Raw
$content = $content -replace '(private readonly Mock<IMapper> _mapperMock;)', '$1`r`n    private readonly Mock<Microsoft.Extensions.Logging.ILogger<ComprobanteService>> _loggerMock;'
$content = $content -replace '(_mapperMock = new Mock<IMapper>\(\);)', '$1`r`n        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<ComprobanteService>>();'
$content = $content -replace '(new ComprobanteService\([^)]+_mapperMock\.Object)\);', '$1,`r`n            _loggerMock.Object);'
Set-Content $file $content

# Fix ImportServiceTests.cs - add IFileParserService and ILogger
$file = "C:\Users\pholz\source\HolSoft\repos\HolBill\tests\HolBill.UnitTests\Services\ImportServiceTests.cs"
$content = Get-Content $file -Raw
$content = $content -replace '(private readonly Mock<ITenantService> _tenantServiceMock;)', '$1`r`n    private readonly Mock<IFileParserService> _fileParserMock;`r`n    private readonly Mock<Microsoft.Extensions.Logging.ILogger<ImportService>> _loggerMock;'
$content = $content -replace '(_tenantServiceMock = new Mock<ITenantService>\(\);)', '$1`r`n        _fileParserMock = new Mock<IFileParserService>();`r`n        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<ImportService>>();'
$content = $content -replace '(new ImportService\(\s+_unitOfWorkMock\.Object,\s+_currentUserMock\.Object,\s+_tenantServiceMock\.Object)\);', '$1,`r`n            _fileParserMock.Object,`r`n            _loggerMock.Object);'
Set-Content $file $content

Write-Host "Unit test fixes applied successfully!"
