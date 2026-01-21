// ============================================
// ARCHIVO: src/app/features/productos/components/producto-form/producto-form.component.ts
// Formulario completo de Producto (Crear/Editar)
// ============================================

import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ProductoService } from '../../services/producto.service';
import { 
  TIPO_PRODUCTO_LABELS, 
  UNIDAD_MEDIDA_LABELS,
  ALICUOTAS_IVA
} from '../../models/producto.model';

@Component({
  selector: 'app-producto-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule,
    MatProgressSpinnerModule,
    MatSnackBarModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div class="header-title">
          <button mat-icon-button routerLink="/productos" class="back-button">
            <mat-icon>arrow_back</mat-icon>
          </button>
          <div>
            <h1>{{ isEditMode() ? 'Editar Producto' : 'Nuevo Producto' }}</h1>
            <p class="subtitle">{{ isEditMode() ? 'Modifica los datos del producto' : 'Completa los datos del producto' }}</p>
          </div>
        </div>
      </div>

      <form [formGroup]="productoForm" (ngSubmit)="onSubmit()">
        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>Información Básica</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="form-grid">
              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Tipo</mat-label>
                <mat-select formControlName="tipo">
                  @for (tipo of tiposProducto; track tipo.value) {
                    <mat-option [value]="tipo.value">{{ tipo.label }}</mat-option>
                  }
                </mat-select>
                <mat-icon matPrefix>{{ productoForm.get('tipo')?.value === 'P' ? 'inventory_2' : 'build' }}</mat-icon>
                @if (productoForm.get('tipo')?.hasError('required') && productoForm.get('tipo')?.touched) {
                  <mat-error>El tipo es requerido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Código</mat-label>
                <input matInput formControlName="codigo" 
                       placeholder="Código interno (opcional)">
                <mat-icon matPrefix>tag</mat-icon>
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-2">
                <mat-label>Descripción *</mat-label>
                <input matInput formControlName="descripcion" 
                       placeholder="Descripción del producto o servicio">
                <mat-icon matPrefix>description</mat-icon>
                @if (productoForm.get('descripcion')?.hasError('required') && productoForm.get('descripcion')?.touched) {
                  <mat-error>La descripción es requerida</mat-error>
                }
                @if (productoForm.get('descripcion')?.hasError('minlength')) {
                  <mat-error>Mínimo 3 caracteres</mat-error>
                }
              </mat-form-field>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>Precio y Unidad</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="form-grid">
              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Precio Unitario *</mat-label>
                <input matInput type="number" formControlName="precioUnitario" 
                       min="0" step="0.01" placeholder="0.00">
                <span matPrefix>$&nbsp;</span>
                @if (productoForm.get('precioUnitario')?.hasError('required') && productoForm.get('precioUnitario')?.touched) {
                  <mat-error>El precio es requerido</mat-error>
                }
                @if (productoForm.get('precioUnitario')?.hasError('min')) {
                  <mat-error>El precio debe ser mayor o igual a 0</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Moneda</mat-label>
                <mat-select formControlName="monedaCodigo">
                  <mat-option value="ARS">ARS - Peso Argentino</mat-option>
                  <mat-option value="USD">USD - Dólar</mat-option>
                </mat-select>
                <mat-icon matPrefix>attach_money</mat-icon>
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Unidad de Medida</mat-label>
                <mat-select formControlName="unidadMedida">
                  @for (unidad of unidadesMedida; track unidad.value) {
                    <mat-option [value]="unidad.value">{{ unidad.label }}</mat-option>
                  }
                </mat-select>
                <mat-icon matPrefix>straighten</mat-icon>
                @if (productoForm.get('unidadMedida')?.hasError('required') && productoForm.get('unidadMedida')?.touched) {
                  <mat-error>La unidad de medida es requerida</mat-error>
                }
              </mat-form-field>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>Impuestos y Descuentos</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="form-grid">
              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Alícuota IVA</mat-label>
                <mat-select formControlName="alicuotaIva">
                  @for (alicuota of alicuotasIva; track alicuota.value) {
                    <mat-option [value]="alicuota.value">{{ alicuota.label }}</mat-option>
                  }
                </mat-select>
                <mat-icon matPrefix>receipt</mat-icon>
                @if (productoForm.get('alicuotaIva')?.hasError('required') && productoForm.get('alicuotaIva')?.touched) {
                  <mat-error>La alícuota IVA es requerida</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Descuento (%)</mat-label>
                <input matInput type="number" formControlName="descuentoPct" 
                       min="0" max="100" step="0.01" placeholder="0.00">
                <mat-icon matPrefix>percent</mat-icon>
                <mat-hint>Descuento fijo para este producto (opcional)</mat-hint>
                @if (productoForm.get('descuentoPct')?.hasError('min')) {
                  <mat-error>El descuento no puede ser negativo</mat-error>
                }
                @if (productoForm.get('descuentoPct')?.hasError('max')) {
                  <mat-error>El descuento no puede superar 100%</mat-error>
                }
              </mat-form-field>
            </div>
          </mat-card-content>
        </mat-card>

        @if (errorMessage()) {
          <mat-card class="error-card">
            <mat-card-content>
              <div class="error-message">
                <mat-icon>error_outline</mat-icon>
                <span>{{ errorMessage() }}</span>
              </div>
            </mat-card-content>
          </mat-card>
        }

        <div class="form-actions">
          <button mat-button type="button" routerLink="/productos" [disabled]="loading()">
            Cancelar
          </button>
          <button mat-raised-button color="primary" type="submit" 
                  [disabled]="loading() || productoForm.invalid">
            @if (loading()) {
              <mat-spinner diameter="20" class="button-spinner"></mat-spinner>
              <span>{{ isEditMode() ? 'Actualizando...' : 'Guardando...' }}</span>
            } @else {
              <mat-icon>{{ isEditMode() ? 'save' : 'add' }}</mat-icon>
              <span>{{ isEditMode() ? 'Actualizar Producto' : 'Crear Producto' }}</span>
            }
          </button>
        </div>
      </form>
    </div>
  `,
  styles: [`
    .page-container {
      max-width: 1000px;
      margin: 0 auto;
    }

    .page-header {
      margin-bottom: 24px;
    }

    .header-title {
      display: flex;
      align-items: center;
      gap: 16px;
    }

    .header-title h1 {
      margin: 0;
      font-size: 28px;
      font-weight: 500;
    }

    .subtitle {
      margin: 4px 0 0;
      color: #666;
      font-size: 14px;
    }

    .back-button {
      flex-shrink: 0;
    }

    .form-section {
      margin-bottom: 24px;
    }

    .form-grid {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 16px;
      padding-top: 16px;
    }

    .col-1 {
      grid-column: span 1;
    }

    .col-2 {
      grid-column: span 2;
    }

    .error-card {
      background-color: #ffebee;
      margin-bottom: 24px;
    }

    .error-message {
      display: flex;
      align-items: center;
      gap: 12px;
      color: #c62828;
    }

    .error-message mat-icon {
      color: #c62828;
    }

    .form-actions {
      display: flex;
      justify-content: flex-end;
      gap: 16px;
      margin-bottom: 40px;
    }

    .form-actions button {
      min-width: 120px;
    }

    .button-spinner {
      display: inline-block;
      margin-right: 8px;
    }

    @media (max-width: 768px) {
      .form-grid {
        grid-template-columns: 1fr;
      }

      .col-1, .col-2 {
        grid-column: span 1;
      }
    }
  `]
})
export class ProductoFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private productoService = inject(ProductoService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private snackBar = inject(MatSnackBar);

  productoForm: FormGroup;
  productoId = signal<string | null>(null);
  isEditMode = computed(() => !!this.productoId());
  loading = signal(false);
  errorMessage = signal('');

  tiposProducto = Object.entries(TIPO_PRODUCTO_LABELS).map(([value, label]) => ({ value, label }));
  unidadesMedida = Object.entries(UNIDAD_MEDIDA_LABELS).map(([value, label]) => ({ value, label }));
  alicuotasIva = ALICUOTAS_IVA;

  constructor() {
    this.productoForm = this.fb.group({
      codigo: [''],
      descripcion: ['', [Validators.required, Validators.minLength(3)]],
      tipo: ['P', Validators.required],
      precioUnitario: [0, [Validators.required, Validators.min(0)]],
      monedaCodigo: ['ARS'],
      unidadMedida: ['UN', Validators.required],
      alicuotaIva: [21, Validators.required],
      descuentoPct: [null, [Validators.min(0), Validators.max(100)]]
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.productoId.set(id);
      this.loadProducto(id);
    }
  }

  loadProducto(id: string): void {
    this.loading.set(true);
    this.productoService.getById(id).subscribe({
      next: (producto) => {
        this.productoForm.patchValue({
          codigo: producto.codigo,
          descripcion: producto.descripcion,
          tipo: producto.tipo,
          precioUnitario: producto.precioUnitario,
          monedaCodigo: producto.monedaCodigo,
          unidadMedida: producto.unidadMedida,
          alicuotaIva: producto.alicuotaIva,
          descuentoPct: producto.descuentoPct
        });
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);
        this.errorMessage.set('Error al cargar el producto');
        this.snackBar.open('Error al cargar el producto', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onSubmit(): void {
    if (this.productoForm.invalid) {
      Object.keys(this.productoForm.controls).forEach(key => {
        this.productoForm.get(key)?.markAsTouched();
      });
      this.errorMessage.set('Por favor completa todos los campos requeridos correctamente');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    const formData = {
      ...this.productoForm.value,
      precioUnitario: parseFloat(this.productoForm.value.precioUnitario),
      alicuotaIva: parseFloat(this.productoForm.value.alicuotaIva),
      descuentoPct: this.productoForm.value.descuentoPct ? parseFloat(this.productoForm.value.descuentoPct) : null
    };

    const request = this.isEditMode()
      ? this.productoService.update(this.productoId()!, formData)
      : this.productoService.create(formData);

    request.subscribe({
      next: (producto) => {
        this.loading.set(false);
        const message = this.isEditMode() 
          ? 'Producto actualizado exitosamente'
          : 'Producto creado exitosamente';
        
        this.snackBar.open(message, 'Cerrar', {
          duration: 3000,
          panelClass: ['success-snackbar']
        });

        this.router.navigate(['/productos', producto.id]);
      },
      error: (error) => {
        this.loading.set(false);
        const message = error.error?.error?.message || 
                       error.error?.message ||
                       'Error al guardar el producto';
        this.errorMessage.set(message);

        this.snackBar.open(message, 'Cerrar', {
          duration: 5000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }
}
