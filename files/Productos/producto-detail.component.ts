// ============================================
// ARCHIVO: src/app/features/productos/components/producto-detail/producto-detail.component.ts
// Componente de detalle de Producto
// ============================================

import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { ProductoService } from '../../services/producto.service';
import { 
  Producto, 
  TIPO_PRODUCTO_LABELS,
  UNIDAD_MEDIDA_LABELS 
} from '../../models/producto.model';

@Component({
  selector: 'app-producto-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatMenuModule,
    MatDividerModule
  ],
  template: `
    <div class="page-container">
      @if (loading()) {
        <div class="loading-container">
          <mat-spinner diameter="50"></mat-spinner>
          <p>Cargando producto...</p>
        </div>
      } @else if (producto()) {
        <div class="page-header">
          <div class="header-title">
            <button mat-icon-button routerLink="/productos" class="back-button">
              <mat-icon>arrow_back</mat-icon>
            </button>
            <div class="title-content">
              <div class="title-row">
                <h1>{{ producto()!.descripcion }}</h1>
                <mat-chip [class]="producto()!.isActive ? 'status-active' : 'status-inactive'">
                  <mat-icon>{{ producto()!.isActive ? 'check_circle' : 'cancel' }}</mat-icon>
                  {{ producto()!.isActive ? 'Activo' : 'Inactivo' }}
                </mat-chip>
              </div>
              @if (producto()!.codigo) {
                <p class="subtitle">Código: {{ producto()!.codigo }}</p>
              }
            </div>
          </div>
          <div class="header-actions">
            <button mat-raised-button color="primary" 
                    [routerLink]="['/productos', producto()!.id, 'editar']">
              <mat-icon>edit</mat-icon>
              Editar
            </button>
            <button mat-button [matMenuTriggerFor]="menu">
              <mat-icon>more_vert</mat-icon>
            </button>
            <mat-menu #menu="matMenu">
              <button mat-menu-item (click)="onDelete()">
                <mat-icon class="delete-action">delete</mat-icon>
                <span>Eliminar Producto</span>
              </button>
            </mat-menu>
          </div>
        </div>

        <div class="detail-grid">
          <!-- Información General -->
          <mat-card>
            <mat-card-header>
              <mat-card-title>
                <mat-icon>info</mat-icon>
                Información General
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div class="info-grid">
                <div class="info-item">
                  <span class="label">Tipo</span>
                  <mat-chip [class]="producto()!.tipo === 'P' ? 'tipo-producto' : 'tipo-servicio'">
                    <mat-icon>{{ producto()!.tipo === 'P' ? 'inventory_2' : 'build' }}</mat-icon>
                    {{ getTipoLabel(producto()!.tipo) }}
                  </mat-chip>
                </div>
                <div class="info-item">
                  <span class="label">Unidad de Medida</span>
                  <span class="value">{{ getUnidadMedidaLabel(producto()!.unidadMedida) }}</span>
                </div>
                @if (producto()!.codigo) {
                  <div class="info-item">
                    <span class="label">Código</span>
                    <span class="value codigo">{{ producto()!.codigo }}</span>
                  </div>
                }
              </div>
            </mat-card-content>
          </mat-card>

          <!-- Precio -->
          <mat-card>
            <mat-card-header>
              <mat-card-title>
                <mat-icon>attach_money</mat-icon>
                Precio
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div class="precio-display">
                <div class="precio-main">
                  <span class="precio-amount">{{ formatPrecio(producto()!.precioUnitario, producto()!.monedaCodigo) }}</span>
                  <span class="precio-unidad">por {{ getUnidadMedidaLabel(producto()!.unidadMedida) }}</span>
                </div>
                <div class="info-grid">
                  <div class="info-item">
                    <span class="label">Moneda</span>
                    <span class="value">{{ producto()!.monedaCodigo }}</span>
                  </div>
                  <div class="info-item">
                    <span class="label">IVA</span>
                    <mat-chip class="iva-chip">{{ producto()!.alicuotaIva }}%</mat-chip>
                  </div>
                  @if (producto()!.descuentoPct) {
                    <div class="info-item">
                      <span class="label">Descuento</span>
                      <mat-chip class="descuento-chip">-{{ producto()!.descuentoPct }}%</mat-chip>
                    </div>
                  }
                </div>
              </div>
            </mat-card-content>
          </mat-card>

          <!-- Información del Sistema -->
          <mat-card class="full-width">
            <mat-card-header>
              <mat-card-title>
                <mat-icon>info</mat-icon>
                Información del Sistema
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div class="info-grid">
                <div class="info-item">
                  <span class="label">Creado</span>
                  <span class="value">{{ producto()!.createdAt | date:'dd/MM/yyyy HH:mm' }}</span>
                </div>
                @if (producto()!.updatedAt) {
                  <div class="info-item">
                    <span class="label">Última Actualización</span>
                    <span class="value">{{ producto()!.updatedAt | date:'dd/MM/yyyy HH:mm' }}</span>
                  </div>
                }
              </div>
            </mat-card-content>
          </mat-card>
        </div>
      } @else {
        <mat-card>
          <mat-card-content>
            <div class="error-state">
              <mat-icon>error_outline</mat-icon>
              <h3>Producto no encontrado</h3>
              <p>El producto solicitado no existe o fue eliminado</p>
              <button mat-raised-button color="primary" routerLink="/productos">
                Volver a Productos
              </button>
            </div>
          </mat-card-content>
        </mat-card>
      }
    </div>
  `,
  styles: [`
    .page-container {
      max-width: 1200px;
      margin: 0 auto;
    }

    .loading-container, .error-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 80px 20px;
      text-align: center;
    }

    .loading-container p, .error-state p {
      margin: 16px 0 0;
      color: #666;
    }

    .error-state mat-icon {
      font-size: 64px;
      width: 64px;
      height: 64px;
      color: #f44336;
      margin-bottom: 16px;
    }

    .error-state h3 {
      margin: 0 0 8px;
      font-size: 20px;
    }

    .error-state button {
      margin-top: 24px;
    }

    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 24px;
      flex-wrap: wrap;
      gap: 16px;
    }

    .header-title {
      display: flex;
      align-items: flex-start;
      gap: 16px;
      flex: 1;
    }

    .back-button {
      margin-top: 4px;
    }

    .title-content {
      flex: 1;
    }

    .title-row {
      display: flex;
      align-items: center;
      gap: 16px;
      flex-wrap: wrap;
    }

    .title-row h1 {
      margin: 0;
      font-size: 28px;
      font-weight: 500;
    }

    .subtitle {
      margin: 4px 0 0;
      color: #666;
      font-size: 16px;
      font-style: italic;
    }

    .status-active {
      background: #e8f5e9;
      color: #2e7d32;
    }

    .status-inactive {
      background: #ffebee;
      color: #c62828;
    }

    .header-actions {
      display: flex;
      gap: 8px;
      align-items: center;
    }

    .detail-grid {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 24px;
    }

    .full-width {
      grid-column: 1 / -1;
    }

    mat-card-header {
      margin-bottom: 16px;
    }

    mat-card-title {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 18px;
    }

    .info-grid {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 16px;
    }

    .info-item {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .label {
      font-size: 12px;
      color: #999;
      text-transform: uppercase;
      font-weight: 500;
    }

    .value {
      font-size: 15px;
      color: #333;
    }

    .codigo {
      font-family: monospace;
      font-weight: 600;
      color: #555;
    }

    .tipo-producto {
      background: #e3f2fd;
      color: #1976d2;
    }

    .tipo-servicio {
      background: #f3e5f5;
      color: #7b1fa2;
    }

    .precio-display {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }

    .precio-main {
      display: flex;
      flex-direction: column;
      gap: 4px;
      padding: 16px;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      border-radius: 8px;
      color: white;
    }

    .precio-amount {
      font-size: 32px;
      font-weight: 700;
    }

    .precio-unidad {
      font-size: 14px;
      opacity: 0.9;
    }

    .iva-chip {
      font-size: 12px;
      min-height: 24px;
      background: #fff3e0;
      color: #f57c00;
      font-weight: 600;
    }

    .descuento-chip {
      font-size: 12px;
      min-height: 24px;
      background: #e8f5e9;
      color: #2e7d32;
      font-weight: 600;
    }

    .delete-action {
      color: #f44336;
    }

    @media (max-width: 768px) {
      .detail-grid {
        grid-template-columns: 1fr;
      }

      .info-grid {
        grid-template-columns: 1fr;
      }

      .header-title {
        flex-direction: column;
      }

      .back-button {
        margin-top: 0;
      }
    }
  `]
})
export class ProductoDetailComponent implements OnInit {
  private productoService = inject(ProductoService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private snackBar = inject(MatSnackBar);

  producto = signal<Producto | null>(null);
  loading = signal(false);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadProducto(id);
    }
  }

  loadProducto(id: string): void {
    this.loading.set(true);
    this.productoService.getById(id).subscribe({
      next: (producto) => {
        this.producto.set(producto);
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);
        this.snackBar.open('Error al cargar el producto', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  getTipoLabel(tipo: string): string {
    return TIPO_PRODUCTO_LABELS[tipo as keyof typeof TIPO_PRODUCTO_LABELS] || tipo;
  }

  getUnidadMedidaLabel(unidad: string): string {
    return UNIDAD_MEDIDA_LABELS[unidad as keyof typeof UNIDAD_MEDIDA_LABELS] || unidad;
  }

  formatPrecio(precio: number, moneda: string): string {
    const formatter = new Intl.NumberFormat('es-AR', {
      style: 'currency',
      currency: moneda === 'ARS' ? 'ARS' : 'USD',
      minimumFractionDigits: 2,
      maximumFractionDigits: 4
    });
    return formatter.format(precio);
  }

  onDelete(): void {
    if (!this.producto()) return;

    const confirmDelete = confirm(
      `¿Estás seguro de eliminar ${this.producto()!.descripcion}? Esta acción no se puede deshacer.`
    );

    if (confirmDelete) {
      this.productoService.delete(this.producto()!.id).subscribe({
        next: () => {
          this.snackBar.open('Producto eliminado exitosamente', 'Cerrar', { duration: 3000 });
          this.router.navigate(['/productos']);
        },
        error: () => {
          this.snackBar.open('Error al eliminar producto', 'Cerrar', {
            duration: 3000,
            panelClass: ['error-snackbar']
          });
        }
      });
    }
  }
}
