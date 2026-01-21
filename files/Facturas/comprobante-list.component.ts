// ============================================
// ARCHIVO: src/app/features/comprobantes/components/comprobante-list/comprobante-list.component.ts
// Lista de comprobantes con filtros y acciones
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
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDividerModule } from '@angular/material/divider';
import { merge } from 'rxjs';
import { debounceTime } from 'rxjs/operators';
import { ComprobanteService } from '../../services/comprobante.service';
import { 
  ComprobanteList,
  TipoComprobante,
  EstadoComprobante,
  TIPO_COMPROBANTE_LABELS,
  ESTADO_COMPROBANTE_LABELS 
} from '../../models/comprobante.model';
import { PaginationInfo } from '../../../../core/models/api-response.model';

@Component({
  selector: 'app-comprobante-list',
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
    MatDatepickerModule,
    MatNativeDateModule,
    MatDividerModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div class="header-title">
          <h1>Comprobantes</h1>
          <p class="subtitle">Gestión de facturas y comprobantes electrónicos</p>
        </div>
        <button mat-raised-button color="primary" routerLink="/comprobantes/nuevo" class="add-button">
          <mat-icon>add</mat-icon>
          Nueva Factura
        </button>
      </div>

      <!-- Filtros -->
      <mat-card class="filters-card">
        <mat-card-content>
          <div class="filters-grid">
            <mat-form-field appearance="outline" class="search-field">
              <mat-label>Buscar</mat-label>
              <input matInput [formControl]="searchControl" 
                     placeholder="Número, cliente...">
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
                @for (tipo of tiposComprobante; track tipo.value) {
                  <mat-option [value]="tipo.value">{{ tipo.label }}</mat-option>
                }
              </mat-select>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Estado</mat-label>
              <mat-select [formControl]="estadoControl">
                <mat-option [value]="null">Todos</mat-option>
                @for (estado of estados; track estado.value) {
                  <mat-option [value]="estado.value">{{ estado.label }}</mat-option>
                }
              </mat-select>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Desde</mat-label>
              <input matInput [matDatepicker]="pickerDesde" [formControl]="fechaDesdeControl">
              <mat-datepicker-toggle matSuffix [for]="pickerDesde"></mat-datepicker-toggle>
              <mat-datepicker #pickerDesde></mat-datepicker>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Hasta</mat-label>
              <input matInput [matDatepicker]="pickerHasta" [formControl]="fechaHastaControl">
              <mat-datepicker-toggle matSuffix [for]="pickerHasta"></mat-datepicker-toggle>
              <mat-datepicker #pickerHasta></mat-datepicker>
            </mat-form-field>

            <button mat-raised-button (click)="clearFilters()" class="clear-filters-btn">
              <mat-icon>clear_all</mat-icon>
              Limpiar
            </button>
          </div>
        </mat-card-content>
      </mat-card>

      <!-- Resultados Info -->
      <div class="results-info">
        <p>
          Mostrando {{ comprobantes().length }} de {{ pagination().totalCount }} comprobantes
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
            <p>Cargando comprobantes...</p>
          </div>
        } @else if (comprobantes().length === 0) {
          <div class="empty-state">
            <mat-icon>receipt_long</mat-icon>
            <h3>No hay comprobantes</h3>
            @if (hasActiveFilters()) {
              <p>No se encontraron comprobantes con los filtros aplicados</p>
              <button mat-raised-button (click)="clearFilters()">
                Limpiar Filtros
              </button>
            } @else {
              <p>Comienza emitiendo tu primera factura</p>
              <button mat-raised-button color="primary" routerLink="/comprobantes/nuevo">
                <mat-icon>add</mat-icon>
                Nueva Factura
              </button>
            }
          </div>
        } @else {
          <div class="table-container">
            <table mat-table [dataSource]="comprobantes()" class="comprobantes-table">
              
              <!-- Número -->
              <ng-container matColumnDef="numero">
                <th mat-header-cell *matHeaderCellDef>Número</th>
                <td mat-cell *matCellDef="let comp">
                  <div class="numero-cell">
                    <span class="numero">{{ comp.numeroFormateado }}</span>
                    <mat-chip [class]="'tipo-chip tipo-' + getTipoClass(comp.tipoComprobante)">
                      {{ getTipoLabel(comp.tipoComprobante) }}
                    </mat-chip>
                  </div>
                </td>
              </ng-container>

              <!-- Fecha -->
              <ng-container matColumnDef="fecha">
                <th mat-header-cell *matHeaderCellDef>Fecha</th>
                <td mat-cell *matCellDef="let comp">
                  {{ comp.fecha | date:'dd/MM/yyyy' }}
                </td>
              </ng-container>

              <!-- Cliente -->
              <ng-container matColumnDef="cliente">
                <th mat-header-cell *matHeaderCellDef>Cliente</th>
                <td mat-cell *matCellDef="let comp">
                  <strong>{{ comp.clienteRazonSocial }}</strong>
                </td>
              </ng-container>

              <!-- Total -->
              <ng-container matColumnDef="total">
                <th mat-header-cell *matHeaderCellDef>Total</th>
                <td mat-cell *matCellDef="let comp">
                  <span class="total-amount">{{ formatCurrency(comp.total) }}</span>
                </td>
              </ng-container>

              <!-- Estado -->
              <ng-container matColumnDef="estado">
                <th mat-header-cell *matHeaderCellDef>Estado</th>
                <td mat-cell *matCellDef="let comp">
                  <mat-chip [class]="'estado-chip estado-' + comp.estado.toLowerCase()">
                    <mat-icon>{{ getEstadoIcon(comp.estado) }}</mat-icon>
                    {{ getEstadoLabel(comp.estado) }}
                  </mat-chip>
                </td>
              </ng-container>

              <!-- CAE -->
              <ng-container matColumnDef="cae">
                <th mat-header-cell *matHeaderCellDef>CAE</th>
                <td mat-cell *matCellDef="let comp">
                  @if (comp.cae) {
                    <span class="cae">{{ comp.cae }}</span>
                  } @else {
                    <span class="no-data">-</span>
                  }
                </td>
              </ng-container>

              <!-- Acciones -->
              <ng-container matColumnDef="acciones">
                <th mat-header-cell *matHeaderCellDef>Acciones</th>
                <td mat-cell *matCellDef="let comp">
                  <button mat-icon-button [matMenuTriggerFor]="menu" 
                          [matTooltip]="'Acciones'">
                    <mat-icon>more_vert</mat-icon>
                  </button>
                  <mat-menu #menu="matMenu">
                    <button mat-menu-item (click)="onView(comp)">
                      <mat-icon>visibility</mat-icon>
                      <span>Ver Detalle</span>
                    </button>
                    @if (comp.estado === 'EMITIDA' || comp.estado === 'ENVIADA') {
                      <button mat-menu-item (click)="onDownloadPdf(comp)">
                        <mat-icon>picture_as_pdf</mat-icon>
                        <span>Descargar PDF</span>
                      </button>
                      <button mat-menu-item (click)="onSendEmail(comp)">
                        <mat-icon>email</mat-icon>
                        <span>Enviar por Email</span>
                      </button>
                    }
                    @if (comp.estado === 'BORRADOR' || comp.estado === 'ERROR') {
                      <mat-divider></mat-divider>
                      <button mat-menu-item (click)="onDelete(comp)" class="delete-action">
                        <mat-icon>delete</mat-icon>
                        <span>Eliminar</span>
                      </button>
                    }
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
      max-width: 1600px;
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
      grid-template-columns: 2fr repeat(4, 1fr) auto;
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

    .loading-container, .empty-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 80px 20px;
      text-align: center;
    }

    .loading-container p {
      margin: 16px 0 0;
      color: #666;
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

    .comprobantes-table {
      width: 100%;
    }

    .table-row {
      cursor: pointer;
      transition: background-color 0.2s;
    }

    .table-row:hover {
      background-color: rgba(0,0,0,0.02);
    }

    .numero-cell {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .numero {
      font-family: monospace;
      font-size: 13px;
      font-weight: 700;
    }

    .tipo-chip {
      font-size: 10px;
      font-weight: 600;
      min-height: 20px;
      width: fit-content;
    }

    .tipo-fa, .tipo-nca, .tipo-nda { background: #e3f2fd; color: #1976d2; }
    .tipo-fb, .tipo-ncb, .tipo-ndb { background: #f3e5f5; color: #7b1fa2; }
    .tipo-fc, .tipo-ncc, .tipo-ndc { background: #fff3e0; color: #f57c00; }

    .total-amount {
      font-size: 14px;
      font-weight: 600;
      color: #2e7d32;
    }

    .estado-chip {
      font-size: 11px;
      min-height: 24px;
    }

    .estado-borrador { background: #fff3e0; color: #f57c00; }
    .estado-emitida { background: #e8f5e9; color: #2e7d32; }
    .estado-enviada { background: #e3f2fd; color: #1976d2; }
    .estado-error { background: #ffebee; color: #c62828; }

    .cae {
      font-family: monospace;
      font-size: 12px;
      color: #666;
    }

    .no-data {
      color: #999;
      font-size: 12px;
    }

    .delete-action {
      color: #f44336;
    }

    @media (max-width: 1400px) {
      .filters-grid {
        grid-template-columns: 1fr 1fr;
      }

      .search-field {
        grid-column: 1 / -1;
      }
    }
  `]
})
export class ComprobanteListComponent implements OnInit {
  private comprobanteService = inject(ComprobanteService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  comprobantes = signal<ComprobanteList[]>([]);
  loading = signal(false);
  pagination = signal<PaginationInfo>({
    page: 1,
    pageSize: 20,
    totalPages: 0,
    totalCount: 0
  });

  searchControl = new FormControl('');
  tipoControl = new FormControl<TipoComprobante | null>(null);
  estadoControl = new FormControl<EstadoComprobante | null>(null);
  fechaDesdeControl = new FormControl<Date | null>(null);
  fechaHastaControl = new FormControl<Date | null>(null);

  displayedColumns = ['numero', 'fecha', 'cliente', 'total', 'estado', 'cae', 'acciones'];

  tiposComprobante = Object.entries(TIPO_COMPROBANTE_LABELS).map(([value, label]) => 
    ({ value: value as TipoComprobante, label })
  );

  estados = Object.entries(ESTADO_COMPROBANTE_LABELS).map(([value, label]) => 
    ({ value: value as EstadoComprobante, label })
  );

  ngOnInit(): void {
    this.loadComprobantes();
    this.setupFilterListeners();
  }

  private setupFilterListeners(): void {
    merge(
      this.searchControl.valueChanges.pipe(debounceTime(400)),
      this.tipoControl.valueChanges,
      this.estadoControl.valueChanges,
      this.fechaDesdeControl.valueChanges,
      this.fechaHastaControl.valueChanges
    ).subscribe(() => this.loadComprobantes());
  }

  loadComprobantes(page = 1): void {
    this.loading.set(true);

    const params = {
      search: this.searchControl.value || undefined,
      tipo: this.tipoControl.value || undefined,
      estado: this.estadoControl.value || undefined,
      fechaDesde: this.fechaDesdeControl.value?.toISOString(),
      fechaHasta: this.fechaHastaControl.value?.toISOString(),
      page,
      pageSize: this.pagination().pageSize
    };

    this.comprobanteService.getAll(params).subscribe({
      next: (response) => {
        this.comprobantes.set(response.data);
        this.pagination.set(response.pagination);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.snackBar.open('Error al cargar comprobantes', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onPageChange(event: PageEvent): void {
    this.pagination.update(p => ({ ...p, pageSize: event.pageSize }));
    this.loadComprobantes(event.pageIndex + 1);
  }

  onView(comp: ComprobanteList): void {
    this.router.navigate(['/comprobantes', comp.id]);
  }

  onDownloadPdf(comp: ComprobanteList): void {
    this.comprobanteService.getPdf(comp.id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `comprobante-${comp.numeroFormateado}.pdf`;
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: () => {
        this.snackBar.open('Error al descargar PDF', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onSendEmail(comp: ComprobanteList): void {
    const email = prompt('Email del destinatario:');
    if (email) {
      this.comprobanteService.enviarEmail(comp.id, { email }).subscribe({
        next: () => {
          this.snackBar.open('Email enviado exitosamente', 'Cerrar', { duration: 3000 });
        },
        error: () => {
          this.snackBar.open('Error al enviar email', 'Cerrar', {
            duration: 3000,
            panelClass: ['error-snackbar']
          });
        }
      });
    }
  }

  onDelete(comp: ComprobanteList): void {
    const confirm = window.confirm(
      `¿Estás seguro de eliminar el comprobante ${comp.numeroFormateado}?`
    );
    if (confirm) {
      this.comprobanteService.delete(comp.id).subscribe({
        next: () => {
          this.snackBar.open('Comprobante eliminado', 'Cerrar', { duration: 3000 });
          this.loadComprobantes(this.pagination().page);
        },
        error: () => {
          this.snackBar.open('Error al eliminar comprobante', 'Cerrar', {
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
    this.estadoControl.setValue(null);
    this.fechaDesdeControl.setValue(null);
    this.fechaHastaControl.setValue(null);
  }

  clearSearch(): void {
    this.searchControl.setValue('');
  }

  hasActiveFilters(): boolean {
    return !!(
      this.searchControl.value ||
      this.tipoControl.value ||
      this.estadoControl.value ||
      this.fechaDesdeControl.value ||
      this.fechaHastaControl.value
    );
  }

  getTipoLabel(tipo: TipoComprobante): string {
    return TIPO_COMPROBANTE_LABELS[tipo] || tipo;
  }

  getTipoClass(tipo: TipoComprobante): string {
    return tipo.toLowerCase();
  }

  getEstadoLabel(estado: EstadoComprobante): string {
    return ESTADO_COMPROBANTE_LABELS[estado] || estado;
  }

  getEstadoIcon(estado: EstadoComprobante): string {
    const icons: Record<EstadoComprobante, string> = {
      'BORRADOR': 'edit',
      'EMITIDA': 'check_circle',
      'ENVIADA': 'email',
      'ERROR': 'error'
    };
    return icons[estado] || 'help';
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('es-AR', {
      style: 'currency',
      currency: 'ARS'
    }).format(amount);
  }
}
