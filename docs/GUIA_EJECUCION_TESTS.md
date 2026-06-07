# Guía de Ejecución de Tests - HolBill

## 🎯 Introducción

Esta guía explica **cómo ejecutar los tests** en HolBill tanto desde la línea de comandos como desde Visual Studio o VS Code.

## 📋 Prerequisitos

1. **.NET 8 SDK** instalado
2. Proyecto compilado sin errores
3. Conexión a internet (para restaurar paquetes NuGet si es necesario)

## 🖥️ Ejecución desde Línea de Comandos

### Comandos Básicos

#### 1. Ejecutar TODOS los Tests
```bash
dotnet test
```
Este comando ejecuta todos los tests de todos los proyectos de test en la solución.

#### 2. Ejecutar Solo Tests Unitarios
```bash
dotnet test tests/HolBill.UnitTests/HolBill.UnitTests.csproj
```

#### 3. Ejecutar Solo Tests de Integración
```bash
dotnet test tests/HolBill.IntegrationTests/HolBill.IntegrationTests.csproj
```

### Filtros Avanzados

#### 4. Ejecutar Tests de una Clase Específica
```bash
# Solo tests de ComprobanteValidatorTests
dotnet test --filter "FullyQualifiedName~ComprobanteValidatorTests"

# Solo tests de ClienteServiceTests
dotnet test --filter "FullyQualifiedName~ClienteServiceTests"
```

#### 5. Ejecutar un Test Específico por Nombre
```bash
dotnet test --filter "FullyQualifiedName=HolBill.UnitTests.Validators.ComprobanteValidatorTests.CreateValidator_ValidRequest_ShouldNotHaveErrors"
```

#### 6. Ejecutar Tests por Categoría/Trait (si están etiquetados)
```bash
dotnet test --filter "Category=Unit"
dotnet test --filter "Category=Integration"
```

### Verbosidad y Output

#### 7. Ver Detalles de Cada Test
```bash
dotnet test --verbosity normal
```

Niveles de verbosidad:
- `q[uiet]` - Solo errores
- `m[inimal]` - Información básica (DEFAULT)
- `n[ormal]` - Información detallada
- `d[etailed]` - Información muy detallada
- `diag[nostic]` - Todo (para debugging)

#### 8. Ver Nombres de Tests mientras Ejecutan
```bash
dotnet test --verbosity normal --logger "console;verbosity=normal"
```

### Cobertura de Código

#### 9. Ejecutar con Cobertura
```bash
dotnet test --collect:"XPlat Code Coverage"
```

La cobertura se guarda en:
```
tests/HolBill.UnitTests/TestResults/{guid}/coverage.cobertura.xml
```

#### 10. Ejecutar con Cobertura y Generar Reporte HTML
```bash
# 1. Ejecutar tests con cobertura
dotnet test --collect:"XPlat Code Coverage"

# 2. Instalar ReportGenerator (solo una vez)
dotnet tool install -g dotnet-reportgenerator-globaltool

# 3. Generar reporte HTML
reportgenerator -reports:"tests/**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html

# 4. Abrir reporte
start coverage-report/index.html  # Windows
open coverage-report/index.html   # macOS
xdg-open coverage-report/index.html  # Linux
```

### Configuraciones Útiles

#### 11. No Compilar antes de Ejecutar (si ya compilaste)
```bash
dotnet test --no-build
```

#### 12. No Restaurar Paquetes (si ya restauraste)
```bash
dotnet test --no-restore
```

#### 13. Ejecutar en Paralelo (más rápido)
```bash
dotnet test --parallel
```

#### 14. Detener al Primer Fallo
```bash
dotnet test -- RunConfiguration.StopOnFirstError=true
```

## 🧪 Visual Studio

### Ejecutar Tests en Visual Studio 2022

1. **Abrir Test Explorer**:
   - Menú: `Test` → `Test Explorer`
   - O presionar `Ctrl+E, T`

2. **Ejecutar Tests**:
   - **Todos**: Click en "Run All" (▶▶)
   - **Uno**: Click derecho en el test → "Run"
   - **Clase**: Click derecho en la clase → "Run"
   - **Proyecto**: Click derecho en el proyecto → "Run"

3. **Debug de Tests**:
   - Click derecho en el test → "Debug"
   - O presionar `Ctrl+R, Ctrl+T` (run) o `Ctrl+R, Ctrl+D` (debug)

4. **Ver Cobertura** (solo Visual Studio Enterprise):
   - Menú: `Test` → `Analyze Code Coverage for All Tests`

### Atajos de Teclado Visual Studio

| Acción | Atajo |
|--------|-------|
| Ejecutar todos los tests | `Ctrl+R, A` |
| Ejecutar tests en contexto | `Ctrl+R, T` |
| Debug tests en contexto | `Ctrl+R, Ctrl+T` |
| Repetir última ejecución | `Ctrl+R, L` |
| Abrir Test Explorer | `Ctrl+E, T` |

## 💻 Visual Studio Code

### Ejecutar Tests en VS Code

1. **Instalar Extensión**:
   - Instalar ".NET Core Test Explorer" de Jun Han

2. **Ejecutar Tests**:
   - **Todos**: Click en "Run All Tests" en el panel de tests
   - **Uno**: Click en el ícono ▶ junto al test
   - **Terminal**: Usar comandos `dotnet test` descritos arriba

3. **Ver Resultados**:
   - Los resultados aparecen en el panel de tests
   - ✅ Verde = Pasó
   - ❌ Rojo = Falló
   - ⚠️ Amarillo = Advertencia

## 📊 Interpretación de Resultados

### Ejemplo de Output Exitoso
```
Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 2 s
```

### Ejemplo de Output con Fallos
```
Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Failed!  - Failed:     3, Passed:    42, Skipped:     0, Total:    45, Duration: 2 s
```

### Detalles de Fallos
```
Failed TestMethod [127 ms]
  Error Message:
   Expected result to be True, but found False.
  Stack Trace:
     at HolBill.UnitTests.Services.ComprobanteServiceTests...
```

## 🎨 Scripts Útiles

### Script PowerShell: Ejecutar Tests con Cobertura
```powershell
# tests/run-tests-with-coverage.ps1
Write-Host "🧪 Ejecutando tests con cobertura..." -ForegroundColor Cyan

# Limpiar resultados anteriores
Remove-Item -Recurse -Force "./TestResults" -ErrorAction SilentlyContinue

# Ejecutar tests
dotnet test --collect:"XPlat Code Coverage" --results-directory:"./TestResults"

# Generar reporte
Write-Host "📊 Generando reporte de cobertura..." -ForegroundColor Cyan
reportgenerator -reports:"./TestResults/**/coverage.cobertura.xml" `
                -targetdir:"./coverage-report" `
                -reporttypes:"Html;HtmlSummary"

# Abrir reporte
Write-Host "✅ Abriendo reporte..." -ForegroundColor Green
Start-Process "./coverage-report/index.html"
```

### Script Bash: Ejecutar Solo Tests que Pasaron Antes
```bash
#!/bin/bash
# tests/run-passing-tests.sh

echo "🧪 Ejecutando solo tests de validadores..."
dotnet test --filter "FullyQualifiedName~Validator" --verbosity normal
```

## 🐛 Troubleshooting

### Problema 1: "No tests found"
**Solución**:
```bash
# Limpiar y reconstruir
dotnet clean
dotnet build
dotnet test
```

### Problema 2: Tests cuelgan infinitamente
**Solución**:
```bash
# Ejecutar con timeout
dotnet test --blame-hang-timeout 30s
```

### Problema 3: "Could not load file or assembly"
**Solución**:
```bash
# Restaurar paquetes
dotnet restore
dotnet build
```

### Problema 4: Tests fallan solo en CI/CD
**Posibles causas**:
- Variables de entorno diferentes
- Base de datos no disponible
- Permisos de archivo
- Timezone diferente

## 📈 Mejores Prácticas

### 1. Durante Desarrollo
```bash
# Ejecutar solo los tests relacionados con tu cambio
dotnet test --filter "FullyQualifiedName~ComprobanteService"
```

### 2. Antes de Commit
```bash
# Ejecutar todos los tests rápidos (unitarios)
dotnet test tests/HolBill.UnitTests/HolBill.UnitTests.csproj
```

### 3. Antes de Push
```bash
# Ejecutar todos los tests incluyendo integración
dotnet test
```

### 4. Antes de Merge a Main
```bash
# Ejecutar con cobertura
dotnet test --collect:"XPlat Code Coverage"
# Verificar que cobertura > 75%
```

## 🔍 Debugging de Tests

### Desde Línea de Comandos
```bash
# Ver trace completo de fallos
dotnet test --verbosity detailed --logger:"console;verbosity=detailed"
```

### Desde Visual Studio
1. Poner breakpoint en el test
2. Click derecho → "Debug Test"
3. Usar F10/F11 para navegar

### Desde VS Code
1. Poner breakpoint en el test
2. Click en "Debug Test" en CodeLens
3. Usar F10/F11 para navegar

## 📝 Logs de Tests

### Ver Logs en Consola
Los tests pueden escribir a consola con:
```csharp
Console.WriteLine("Debug info");
// O
_output.WriteLine("Test info"); // ITestOutputHelper
```

Para ver estos logs:
```bash
dotnet test --logger "console;verbosity=detailed"
```

## 🎯 Ejemplos Completos

### Ejemplo 1: Desarrollo de Feature
```bash
# 1. Escribir test
# 2. Verificar que falla (TDD)
dotnet test --filter "FullyQualifiedName~MiNuevoTest"

# 3. Implementar código
# 4. Verificar que pasa
dotnet test --filter "FullyQualifiedName~MiNuevoTest"

# 5. Ejecutar todos los tests relacionados
dotnet test --filter "FullyQualifiedName~MiFeature"
```

### Ejemplo 2: Fix de Bug
```bash
# 1. Escribir test que reproduce el bug
dotnet test --filter "FullyQualifiedName~Bug1234" # Debe fallar

# 2. Arreglar el código
# 3. Verificar fix
dotnet test --filter "FullyQualifiedName~Bug1234" # Debe pasar

# 4. Regression test
dotnet test  # Todos deben pasar
```

### Ejemplo 3: Refactoring
```bash
# 1. Ejecutar tests antes del refactoring
dotnet test > before.txt

# 2. Hacer refactoring
# 3. Ejecutar tests después
dotnet test > after.txt

# 4. Comparar resultados
diff before.txt after.txt  # Deben ser iguales
```

## 📚 Recursos Adicionales

- [Documentación oficial dotnet test](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-test)
- [xUnit documentation](https://xunit.net/)
- [FluentAssertions documentation](https://fluentassertions.com/)
- [Moq documentation](https://github.com/moq/moq4)

---

**Última actualización**: 2026-02-09
