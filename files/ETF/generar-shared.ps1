# ============================================
# SCRIPT: scripts/generar-shared.ps1
# Genera componentes compartidos
# ============================================

Write-Host "→ Generando componentes compartidos..." -ForegroundColor Cyan

# Pipes
$currencyArPipe = @'
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'currencyAr',
  standalone: true
})
export class CurrencyArPipe implements PipeTransform {
  transform(value: number | string): string {
    if (value === null || value === undefined) return '$0,00';
    
    const num = typeof value === 'string' ? parseFloat(value) : value;
    
    return new Intl.NumberFormat('es-AR', {
      style: 'currency',
      currency: 'ARS',
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    }).format(num);
  }
}
'@
Set-Content -Path "src/app/shared/pipes/currency-ar.pipe.ts" -Value $currencyArPipe

$cuitFormatPipe = @'
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'cuitFormat',
  standalone: true
})
export class CuitFormatPipe implements PipeTransform {
  transform(value: string): string {
    if (!value) return '';
    
    const cleaned = value.replace(/\D/g, '');
    
    if (cleaned.length !== 11) return value;
    
    return `${cleaned.substring(0, 2)}-${cleaned.substring(2, 10)}-${cleaned.substring(10)}`;
  }
}
'@
Set-Content -Path "src/app/shared/pipes/cuit-format.pipe.ts" -Value $cuitFormatPipe

Write-Host "  ✓ Componentes compartidos generados" -ForegroundColor Green
