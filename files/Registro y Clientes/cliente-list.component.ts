// ============================================
// ARCHIVO: src/app/features/clientes/components/cliente-list/cliente-list.component.ts
// Lista completa de clientes con filtros, búsqueda y paginación
// ============================================

import { Component, inject, OnInit, signal } from '@angular/core';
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
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatMenuModule } from '@angular/material/menu';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { debounceTime, merge } from 'rxjs';
import { ClienteService } from '../../services/cliente.service';
import { 
  Cliente, 
  TIPO_DOCUMENTO_LABELS, 
  CONDICION_IVA_LABELS,
  TipoDocumento,
  CondicionIva
} from '../../models/cliente.model';
import { PaginationInfo } from '../../../../core/models/api-response.model';
import { CuitFormatPipe } from '../../../../shared/pipes/cuit-format.pipe';

@Component({
  selector: 'app-cliente-list',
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
    CuitFormatPipe
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div class="header-title">
          <h1>Clientes</h1>
          <p class="subtitle">Gestión de clientes y contactos</p>
        </div>
        <button mat-raised-button color="primary" routerLink="/clientes/nuevo" class="add-button">
          <mat-icon>add</mat-icon>
          Nuevo Cliente
        </button>
      </div>

      <!-- Filtros -->
      <mat-card class="filters-card">
        <mat-card-content>
          <div class="filters-grid">
            <mat-form-field appearance="outline" class="search-field">
              <mat-label>Buscar</mat-label>
              <input matInput [formControl]="searchControl" 
                     placeholder="Razón social, CUIT, email...">
              <mat-icon matPrefix>search</mat-icon>
              @if (searchControl.value) {
                <button mat-icon-button matSuffix (click)="clearSearch()">
                  <mat-icon>close</mat-icon>
                </button>
              }
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Tipo Documento</mat-label>
              <mat-select [formControl]="tipoDocumentoControl">
                <mat-option [value]="null">Todos</mat-option>
                @for (tipo of tiposDocumento; track tipo.value) {
                  <mat-option [value]="tipo.value">{{ tipo.label }}</mat-option>
                }
              </mat-select>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Condición IVA</mat-label>
              <mat-select [formControl]="condicionIvaControl">
                <mat-option [value]="null">Todas</mat-option>
                @for (condicion of condicionesIva; track condicion.value) {
                  <mat-option [value]="condicion.value">{{ condicion.label }}</mat-option>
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
          Mostrando {{ clientes().length }} de {{ pagination().totalCount }} clientes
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
            <p>Cargando clientes...</p>
          </div>
        } @else if (clientes().length === 0) {
          <div class="empty-state">
            <mat-icon>people_outline</mat-icon>
            <h3>No hay clientes</h3>
            @if (hasActiveFilters()) {
              <p>No se encontraron clientes con los filtros aplicados</p>
              <button mat-raised-button (click)="clearFilters()">
                Limpiar Filtros
              </button>
            } @else {
              <p>Comienza agregando tu primer cliente</p>
              <button mat-raised-button color="primary" routerLink="/clientes/nuevo">
                <mat-icon>add</mat-icon>
                Nuevo Cliente
              </button>
            }
          </div>
        } @else {
          <div class="table-container">
            <table mat-table [dataSource]="clientes()" class="clientes-table">
              
              <!-- Documento -->
              <ng-container matColumnDef="documento">
                <th mat-header-cell *matHeaderCellDef>Documento</th>
                <td mat-cell *matCellDef="let cliente">
                  <div class="documento-cell">
                    <span class="tipo-doc">{{ cliente.tipoDocumento }}</span>
                    <span class="numero-doc">{{ formatDocumento(cliente) }}</span>
                  </div>
                </td>
              </ng-container>

              <!-- Razón Social -->
              <ng-container matColumnDef="razonSocial">
                <th mat-header-cell *matHeaderCellDef>Razón Social</th>
                <td mat-cell *matCellDef="let cliente">
                  <div class="razon-social-cell">
                    <strong>{{ cliente.razonSocial }}</strong>
                    @if (cliente.nombreFantasia) {
                      <span class="nombre-fantasia">{{ cliente.nombreFantasia }}</span>
                    }
                  </div>
                </td>
              </ng-container>

              <!-- Condición IVA -->
              <ng-container matColumnDef="condicionIva">
                <th mat-header-cell *matHeaderCellDef>Condición IVA</th>
                <td mat-cell *matCellDef="let cliente">
                  <mat-chip [class]="'condicion-chip condicion-' + cliente.condicionIva.toLowerCase()">
                    {{ getCondicionIvaLabel(cliente.condicionIva) }}
                  </mat-chip>
                </td>
              </ng-container>

              <!-- Contacto -->
              <ng-container matColumnDef="contacto">
                <th mat-header-cell *matHeaderCellDef>Contacto</th>
                <td mat-cell *matCellDef="let cliente">
                  <div class="contacto-cell">
                    @if (cliente.email) {
                      <div class="contact-item">
                        <mat-icon>email</mat-icon>
                        <span>{{ cliente.email }}</span>
                      </div>
                    }
                    @if (cliente.telefono) {
                      <div class="contact-item">
                        <mat-icon>phone</mat-icon>
                        <span>{{ cliente.telefono }}</span>
                      </div>
                    }
                    @if (!cliente.email && !cliente.telefono) {
                      <span class="no-data">Sin contacto</span>
                    }
                  </div>
                </td>
              </ng-container>

              <!-- Estado -->
              <ng-container matColumnDef="estado">
                <th mat-header-cell *matHeaderCellDef>Estado</th>
                <td mat-cell *matCellDef="let cliente">
                  <mat-chip [class]="cliente.isActive ? 'status-active' : 'status-inactive'">
                    <mat-icon>{{ cliente.isActive ? 'check_circle' : 'cancel' }}</mat-icon>
                    {{ cliente.isActive ? 'Activo' : 'Inactivo' }}
                  </mat-chip>
                </td>
              </ng-container>

              <!-- Acciones -->
              <ng-container matColumnDef="acciones">
                <th mat-header-cell *matHeaderCellDef>Acciones</th>
                <td mat-cell *matCellDef="let cliente">
                  <button mat-icon-button [matMenuTriggerFor]="menu" 
                          [matTooltip]="'Acciones'">
                    <mat-icon>more_vert</mat-icon>
                  </button>
                  <mat-menu #menu="matMenu">
                    <button mat-menu-item (click)="onView(cliente)">
                      <mat-icon>visibility</mat-icon>
                      <span>Ver Detalle</span>
                    </button>
                    <button mat-menu-item (click)="onEdit(cliente)">
                      <mat-icon>edit</mat-icon>
                      <span>Editar</span>
                    </button>
                    <button mat-menu-item (click)="onToggleActive(cliente)">
                      <mat-icon>{{ cliente.isActive ? 'block' : 'check_circle' }}</mat-icon>
                      <span>{{ cliente.isActive ? 'Desactivar' : 'Activar' }}</span>
                    </button>
                    <mat-divider></mat-divider>
                    <button mat-menu-item (click)="onDelete(cliente)" class="delete-action">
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
      grid-template-columns: 2fr 1fr 1fr 1fr auto;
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

    .clientes-table {
      width: 100%;
    }

    .table-row {
      cursor: pointer;
      transition: background-color 0.2s;
    }

    .table-row:hover {
      background-color: rgba(0,0,0,0.02);
    }

    .documento-cell {
      display: flex;
      flex-direction: column;
      gap: 2px;
    }

    .tipo-doc {
      font-size: 11px;
      color: #999;
      font-weight: 500;
    }

    .numero-doc {
      font-family: monospace;
      font-size: 13px;
    }

    .razon-social-cell {
      display: flex;
      flex-direction: column;
      gap: 2px;
    }

    .nombre-fantasia {
      font-size: 12px;
      color: #666;
      font-style: italic;
    }

    .condicion-chip {
      font-size: 11px;
      font-weight: 500;
      min-height: 24px;
    }

    .condicion-ri { background: #e3f2fd; color: #1976d2; }
    .condicion-mt { background: #f3e5f5; color: #7b1fa2; }
    .condicion-ex { background: #e8f5e9; color: #388e3c; }
    .condicion-cf { background: #fff3e0; color: #f57c00; }
    .condicion-ni { background: #fce4ec; color: #c2185b; }

    .contacto-cell {
      display: flex;
      flex-direction: column;
      gap: 4px;
      font-size: 12px;
    }

    .contact-item {
      display: flex;
      align-items: center;
      gap: 4px;
    }

    .contact-item mat-icon {
      font-size: 14px;
      width: 14px;
      height: 14px;
      color: #999;
    }

    .no-data {
      color: #999;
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
export class ClienteListComponent implements OnInit {
  private clienteService = inject(ClienteService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(MatDialog);

  clientes = signal<Cliente[]>([]);
  loading = signal(false);
  pagination = signal<PaginationInfo>({
    page: 1,
    pageSize: 20,
    totalPages: 0,
    totalCount: 0
  });

  // Controles de filtros
  searchControl = new FormControl('');
  tipoDocumentoControl = new FormControl<TipoDocumento | null>(null);
  condicionIvaControl = new FormControl<CondicionIva | null>(null);
  isActiveControl = new FormControl<boolean | null>(null);

  displayedColumns = ['documento', 'razonSocial', 'condicionIva', 'contacto', 'estado', 'acciones'];

  tiposDocumento = Object.entries(TIPO_DOCUMENTO_LABELS).map(([value, label]) => ({ value, label }));
  condicionesIva = Object.entries(CONDICION_IVA_LABELS).map(([value, label]) => ({ value, label }));

  ngOnInit(): void {
    this.loadClientes();
    this.setupFilterListeners();
  }

  private setupFilterListeners(): void {
    merge(
      this.searchControl.valueChanges.pipe(debounceTime(400)),
      this.tipoDocumentoControl.valueChanges,
      this.condicionIvaControl.valueChanges,
      this.isActiveControl.valueChanges
    ).subscribe(() => this.loadClientes());
  }

  loadClientes(page = 1): void {
    this.loading.set(true);

    const params = {
      search: this.searchControl.value || undefined,
      tipoDocumento: this.tipoDocumentoControl.value || undefined,
      condicionIva: this.condicionIvaControl.value || undefined,
      isActive: this.isActiveControl.value ?? undefined,
      page,
      pageSize: this.pagination().pageSize
    };

    this.clienteService.getAll(params).subscribe({
      next: (response) => {
        this.clientes.set(response.data);
        this.pagination.set(response.pagination);
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);
        this.snackBar.open('Error al cargar clientes', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onPageChange(event: PageEvent): void {
    this.pagination.update(p => ({ ...p, pageSize: event.pageSize }));
    this.loadClientes(event.pageIndex + 1);
  }

  onView(cliente: Cliente): void {
    this.router.navigate(['/clientes', cliente.id]);
  }

  onEdit(cliente: Cliente): void {
    this.router.navigate(['/clientes', cliente.id, 'editar']);
  }

  onToggleActive(cliente: Cliente): void {
    this.clienteService.toggleActive(cliente.id).subscribe({
      next: () => {
        this.snackBar.open(
          `Cliente ${cliente.isActive ? 'desactivado' : 'activado'} exitosamente`,
          'Cerrar',
          { duration: 3000 }
        );
        this.loadClientes(this.pagination().page);
      },
      error: () => {
        this.snackBar.open('Error al cambiar estado del cliente', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onDelete(cliente: Cliente): void {
    // TODO: Implementar diálogo de confirmación
    const confirmDelete = confirm(`¿Estás seguro de eliminar a ${cliente.razonSocial}?`);
    if (confirmDelete) {
      this.clienteService.delete(cliente.id).subscribe({
        next: () => {
          this.snackBar.open('Cliente eliminado exitosamente', 'Cerrar', { duration: 3000 });
          this.loadClientes(this.pagination().page);
        },
        error: () => {
          this.snackBar.open('Error al eliminar cliente', 'Cerrar', {
            duration: 3000,
            panelClass: ['error-snackbar']
          });
        }
      });
    }
  }

  clearFilters(): void {
    this.searchControl.setValue('');
    this.tipoDocumentoControl.setValue(null);
    this.condicionIvaControl.setValue(null);
    this.isActiveControl.setValue(null);
  }

  clearSearch(): void {
    this.searchControl.setValue('');
  }

  hasActiveFilters(): boolean {
    return !!(
      this.searchControl.value ||
      this.tipoDocumentoControl.value ||
      this.condicionIvaControl.value ||
      this.isActiveControl.value !== null
    );
  }

  formatDocumento(cliente: Cliente): string {
    if (cliente.tipoDocumento === 'CUIT' || cliente.tipoDocumento === 'CUIL') {
      const cleaned = cliente.numeroDocumento.replace(/\D/g, '');
      if (cleaned.length === 11) {
        return `${cleaned.substring(0, 2)}-${cleaned.substring(2, 10)}-${cleaned.substring(10)}`;
      }
    }
    return cliente.numeroDocumento;
  }

  getCondicionIvaLabel(condicion: CondicionIva): string {
    return CONDICION_IVA_LABELS[condicion] || condicion;
  }
}
