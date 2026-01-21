// ============================================
// ARCHIVO: src/app/features/productos/components/producto-list/producto-list.component.ts
// Componente para lista paginada de productos
// ============================================

import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chip';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatMenuModule } from '@angular/material/menu';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { merge } from 'rxjs';
import { debounceTime } from 'rxjs/operators';
import { ProductoService } from '../../services/producto.service';
import { 
  Producto, 
  TipoProducto, 
  TIPO_PRODUCTO_LABELS,
  UNIDAD_MEDIDA_LABELS 
} from '../../models/producto.model';
import { PaginationInfo } from '../../../../core/models/api-response.model';

@Component({
  selector: 'app-producto-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatTooltipModule,
    MatProgressSpinnerModule,
    MatCardModule,
    MatMenuModule,
    MatSnackBarModule,
    MatDialogModule,
    MatDividerModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div class="header-title">
          <h1>Productos y Servicios</h1>
          <p class="subtitle">Gestión de productos y servicios</p>
        </div>
        <button mat-raised-button color="primary" routerLink="/productos/nuevo" class="add-button">
          <mat-icon>add</mat-icon>
          Nuevo Producto
        </button>
      </div>

      <!-- Filtros -->
      <mat-card class="filters-card">
        <mat-card-content>
          <div class="filters-grid">
            <mat-form-field appearance="outline" class="search-field">
              <mat-label>Buscar</mat-label>
              <input matInput [formControl]="searchControl" 
                     placeholder="Código, descripción...">
              <mat-icon matPrefix>search</mat-icon>
              @if (searchControl.value) {
                <button mat-icon-button matSuffix (click)="clearSearch()">
                  <mat-icon>close</mat-icon>
                </button>
              }
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Tipo</mat-label>
              <mat-select [formControl]="tipoControl">
                <mat-option [value]="null">Todos</mat-option>
                @for (tipo of tiposProducto; track tipo.value) {
                  <mat-option [value]="tipo.value">{{ tipo.label }}</mat-option>
                }
              </mat-select>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Estado</mat-label>
              <mat-select [formControl]="isActiveControl">
                <mat-option [value]="null">Todos</mat-option>
                <mat-option [value]="true">Activos</mat-option>
                <mat-option [value]="false">Inactivos</mat-option>
              </mat-select>
            </mat-form-field>

            <button mat-raised-button (click)="clearFilters()" class="clear-filters-btn">
              <mat-icon>clear_all</mat-icon>
              Limpiar Filtros
            </button>
          </div>
        </mat-card-content>
      </mat-card>

      <!-- Resultados Info -->
      <div class="results-info">
        <p>
          Mostrando {{ productos().length }} de {{ pagination().totalCount }} productos
          @if (hasActiveFilters()) {
            <mat-chip class="filter-chip">
              <mat-icon>filter_list</mat-icon>
              Filtros activos
            </mat-chip>
          }
        </p>
      </div>

      <!-- Tabla -->
      <mat-card>
        @if (loading()) {
          <div class="loading-container">
            <mat-spinner diameter="50"></mat-spinner>
            <p>Cargando productos...</p>
          </div>
        } @else if (productos().length === 0) {
          <div class="empty-state">
            <mat-icon>inventory_2</mat-icon>
            <h3>No hay productos</h3>
            @if (hasActiveFilters()) {
              <p>No se encontraron productos con los filtros aplicados</p>
              <button mat-raised-button (click)="clearFilters()">
                Limpiar Filtros
              </button>
            } @else {
              <p>Comienza agregando tu primer producto</p>
              <button mat-raised-button color="primary" routerLink="/productos/nuevo">
                <mat-icon>add</mat-icon>
                Nuevo Producto
              </button>
            }
          </div>
        } @else {
          <div class="table-container">
            <table mat-table [dataSource]="productos()" class="productos-table">
              
              <!-- Código -->
              <ng-container matColumnDef="codigo">
                <th mat-header-cell *matHeaderCellDef>Código</th>
                <td mat-cell *matCellDef="let producto">
                  @if (producto.codigo) {
                    <span class="codigo-text">{{ producto.codigo }}</span>
                  } @else {
                    <span class="no-data">Sin código</span>
                  }
                </td>
              </ng-container>

              <!-- Descripción -->
              <ng-container matColumnDef="descripcion">
                <th mat-header-cell *matHeaderCellDef>Descripción</th>
                <td mat-cell *matCellDef="let producto">
                  <div class="descripcion-cell">
                    <strong>{{ producto.descripcion }}</strong>
                    <div class="metadata">
                      <mat-chip class="tipo-chip" [class.tipo-producto]="producto.tipo === 'P'" 
                                [class.tipo-servicio]="producto.tipo === 'S'">
                        <mat-icon>{{ producto.tipo === 'P' ? 'inventory_2' : 'build' }}</mat-icon>
                        {{ getTipoLabel(producto.tipo) }}
                      </mat-chip>
                    </div>
                  </div>
                </td>
              </ng-container>

              <!-- Precio -->
              <ng-container matColumnDef="precio">
                <th mat-header-cell *matHeaderCellDef>Precio</th>
                <td mat-cell *matCellDef="let producto">
                  <div class="precio-cell">
                    <strong class="precio-amount">
                      {{ formatPrecio(producto.precioUnitario, producto.monedaCodigo) }}
                    </strong>
                    <span class="precio-unidad">por {{ getUnidadMedidaLabel(producto.unidadMedida) }}</span>
                  </div>
                </td>
              </ng-container>

              <!-- IVA -->
              <ng-container matColumnDef="iva">
                <th mat-header-cell *matHeaderCellDef>IVA</th>
                <td mat-cell *matCellDef="let producto">
                  <mat-chip class="iva-chip">
                    {{ producto.alicuotaIva }}%
                  </mat-chip>
                </td>
              </ng-container>

              <!-- Descuento -->
              <ng-container matColumnDef="descuento">
                <th mat-header-cell *matHeaderCellDef>Desc.</th>
                <td mat-cell *matCellDef="let producto">
                  @if (producto.descuentoPct) {
                    <mat-chip class="descuento-chip">
                      -{{ producto.descuentoPct }}%
                    </mat-chip>
                  } @else {
                    <span class="no-data">-</span>
                  }
                </td>
              </ng-container>

              <!-- Estado -->
              <ng-container matColumnDef="estado">
                <th mat-header-cell *matHeaderCellDef>Estado</th>
                <td mat-cell *matCellDef="let producto">
                  <mat-chip [class]="producto.isActive ? 'status-active' : 'status-inactive'">
                    <mat-icon>{{ producto.isActive ? 'check_circle' : 'cancel' }}</mat-icon>
                    {{ producto.isActive ? 'Activo' : 'Inactivo' }}
                  </mat-chip>
                </td>
              </ng-container>

              <!-- Acciones -->
              <ng-container matColumnDef="acciones">
                <th mat-header-cell *matHeaderCellDef>Acciones</th>
                <td mat-cell *matCellDef="let producto">
                  <button mat-icon-button [matMenuTriggerFor]="menu" 
                          [matTooltip]="'Acciones'">
                    <mat-icon>more_vert</mat-icon>
                  </button>
                  <mat-menu #menu="matMenu">
                    <button mat-menu-item (click)="onView(producto)">
                      <mat-icon>visibility</mat-icon>
                      <span>Ver Detalle</span>
                    </button>
                    <button mat-menu-item (click)="onEdit(producto)">
                      <mat-icon>edit</mat-icon>
                      <span>Editar</span>
                    </button>
                    <mat-divider></mat-divider>
                    <button mat-menu-item (click)="onDelete(producto)" class="delete-action">
                      <mat-icon>delete</mat-icon>
                      <span>Eliminar</span>
                    </button>
                  </mat-menu>
                </td>
              </ng-container>

              <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
              <tr mat-row *matRowDef="let row; columns: displayedColumns;" 
                  class="table-row"
                  (click)="onView(row)"></tr>
            </table>
          </div>

          <!-- Paginador -->
          <mat-paginator
            [length]="pagination().totalCount"
            [pageSize]="pagination().pageSize"
            [pageIndex]="pagination().page - 1"
            [pageSizeOptions]="[10, 20, 50, 100]"
            (page)="onPageChange($event)"
            showFirstLastButtons>
          </mat-paginator>
        }
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container {
      max-width: 1400px;
      margin: 0 auto;
    }

    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 24px;
      flex-wrap: wrap;
      gap: 16px;
    }

    .header-title h1 {
      margin: 0 0 4px;
      font-size: 28px;
      font-weight: 500;
    }

    .subtitle {
      margin: 0;
      color: #666;
      font-size: 14px;
    }

    .add-button {
      height: 48px;
      font-size: 16px;
    }

    .filters-card {
      margin-bottom: 20px;
    }

    .filters-grid {
      display: grid;
      grid-template-columns: 2fr 1fr 1fr auto;
      gap: 16px;
      align-items: start;
    }

    .search-field {
      grid-column: 1 / 2;
    }

    .clear-filters-btn {
      white-space: nowrap;
    }

    .results-info {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 16px;
      padding: 0 16px;
    }

    .results-info p {
      margin: 0;
      color: #666;
      display: flex;
      align-items: center;
      gap: 8px;
    }

    .filter-chip {
      font-size: 12px;
      min-height: 24px;
      padding: 0 8px;
    }

    .loading-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 80px 20px;
      gap: 16px;
    }

    .loading-container p {
      margin: 0;
      color: #666;
    }

    .empty-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 80px 20px;
      text-align: center;
    }

    .empty-state mat-icon {
      font-size: 64px;
      width: 64px;
      height: 64px;
      color: #ccc;
      margin-bottom: 16px;
    }

    .empty-state h3 {
      margin: 0 0 8px;
      font-size: 20px;
      color: #333;
    }

    .empty-state p {
      margin: 0 0 24px;
      color: #666;
    }

    .table-container {
      overflow-x: auto;
    }

    .productos-table {
      width: 100%;
    }

    .table-row {
      cursor: pointer;
      transition: background-color 0.2s;
    }

    .table-row:hover {
      background-color: rgba(0,0,0,0.02);
    }

    .codigo-text {
      font-family: monospace;
      font-size: 13px;
      font-weight: 600;
      color: #555;
    }

    .no-data {
      color: #999;
      font-style: italic;
      font-size: 12px;
    }

    .descripcion-cell {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .metadata {
      display: flex;
      gap: 4px;
    }

    .tipo-chip {
      font-size: 11px;
      font-weight: 500;
      min-height: 24px;
      display: inline-flex;
      align-items: center;
      gap: 4px;
    }

    .tipo-chip mat-icon {
      font-size: 14px;
      width: 14px;
      height: 14px;
    }

    .tipo-producto {
      background: #e3f2fd;
      color: #1976d2;
    }

    .tipo-servicio {
      background: #f3e5f5;
      color: #7b1fa2;
    }

    .precio-cell {
      display: flex;
      flex-direction: column;
      gap: 2px;
    }

    .precio-amount {
      font-size: 14px;
      color: #2e7d32;
    }

    .precio-unidad {
      font-size: 11px;
      color: #999;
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

    .status-active {
      background: #e8f5e9;
      color: #2e7d32;
    }

    .status-inactive {
      background: #ffebee;
      color: #c62828;
    }

    .delete-action {
      color: #f44336;
    }

    @media (max-width: 1200px) {
      .filters-grid {
        grid-template-columns: 1fr;
      }

      .search-field {
        grid-column: 1;
      }
    }
  `]
})
export class ProductoListComponent implements OnInit {
  private productoService = inject(ProductoService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(MatDialog);

  productos = signal<Producto[]>([]);
  loading = signal(false);
  pagination = signal<PaginationInfo>({
    page: 1,
    pageSize: 20,
    totalPages: 0,
    totalCount: 0
  });

  // Controles de filtros
  searchControl = new FormControl('');
  tipoControl = new FormControl<TipoProducto | null>(null);
  isActiveControl = new FormControl<boolean | null>(null);

  displayedColumns = ['codigo', 'descripcion', 'precio', 'iva', 'descuento', 'estado', 'acciones'];

  tiposProducto = Object.entries(TIPO_PRODUCTO_LABELS).map(([value, label]) => ({ value, label }));

  ngOnInit(): void {
    this.loadProductos();
    this.setupFilterListeners();
  }

  private setupFilterListeners(): void {
    merge(
      this.searchControl.valueChanges.pipe(debounceTime(400)),
      this.tipoControl.valueChanges,
      this.isActiveControl.valueChanges
    ).subscribe(() => this.loadProductos());
  }

  loadProductos(page = 1): void {
    this.loading.set(true);

    const params = {
      search: this.searchControl.value || undefined,
      tipo: this.tipoControl.value || undefined,
      isActive: this.isActiveControl.value ?? undefined,
      page,
      pageSize: this.pagination().pageSize
    };

    this.productoService.getAll(params).subscribe({
      next: (response) => {
        this.productos.set(response.data);
        this.pagination.set(response.pagination);
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);
        this.snackBar.open('Error al cargar productos', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onPageChange(event: PageEvent): void {
    this.pagination.update(p => ({ ...p, pageSize: event.pageSize }));
    this.loadProductos(event.pageIndex + 1);
  }

  onView(producto: Producto): void {
    this.router.navigate(['/productos', producto.id]);
  }

  onEdit(producto: Producto): void {
    this.router.navigate(['/productos', producto.id, 'editar']);
  }

  onDelete(producto: Producto): void {
    const confirmDelete = confirm(`¿Estás seguro de eliminar ${producto.descripcion}?`);
    if (confirmDelete) {
      this.productoService.delete(producto.id).subscribe({
        next: () => {
          this.snackBar.open('Producto eliminado exitosamente', 'Cerrar', { duration: 3000 });
          this.loadProductos(this.pagination().page);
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

  clearFilters(): void {
    this.searchControl.setValue('');
    this.tipoControl.setValue(null);
    this.isActiveControl.setValue(null);
  }

  clearSearch(): void {
    this.searchControl.setValue('');
  }

  hasActiveFilters(): boolean {
    return !!(
      this.searchControl.value ||
      this.tipoControl.value ||
      this.isActiveControl.value !== null
    );
  }

  getTipoLabel(tipo: TipoProducto): string {
    return TIPO_PRODUCTO_LABELS[tipo] || tipo;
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
}
