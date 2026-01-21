// ============================================
// ARCHIVO: src/app/features/clientes/components/cliente-detail/cliente-detail.component.ts
// Vista de detalle completo del Cliente
// ============================================

import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatMenuModule } from '@angular/material/menu';
import { ClienteService } from '../../services/cliente.service';
import { Cliente, CONDICION_IVA_LABELS } from '../../models/cliente.model';
import { CuitFormatPipe } from '../../../../shared/pipes/cuit-format.pipe';

@Component({
  selector: 'app-cliente-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatSnackBarModule,
    MatMenuModule,
    CuitFormatPipe
  ],
  template: `
    <div class="page-container">
      @if (loading()) {
        <div class="loading-container">
          <mat-spinner diameter="50"></mat-spinner>
          <p>Cargando cliente...</p>
        </div>
      } @else if (cliente()) {
        <div class="page-header">
          <div class="header-title">
            <button mat-icon-button routerLink="/clientes" class="back-button">
              <mat-icon>arrow_back</mat-icon>
            </button>
            <div class="title-content">
              <div class="title-row">
                <h1>{{ cliente()!.razonSocial }}</h1>
                <mat-chip [class]="cliente()!.isActive ? 'status-active' : 'status-inactive'">
                  <mat-icon>{{ cliente()!.isActive ? 'check_circle' : 'cancel' }}</mat-icon>
                  {{ cliente()!.isActive ? 'Activo' : 'Inactivo' }}
                </mat-chip>
              </div>
              @if (cliente()!.nombreFantasia) {
                <p class="subtitle">{{ cliente()!.nombreFantasia }}</p>
              }
            </div>
          </div>
          <div class="header-actions">
            <button mat-raised-button color="primary" 
                    [routerLink]="['/clientes', cliente()!.id, 'editar']">
              <mat-icon>edit</mat-icon>
              Editar
            </button>
            <button mat-button [matMenuTriggerFor]="menu">
              <mat-icon>more_vert</mat-icon>
            </button>
            <mat-menu #menu="matMenu">
              <button mat-menu-item (click)="onToggleActive()">
                <mat-icon>{{ cliente()!.isActive ? 'block' : 'check_circle' }}</mat-icon>
                <span>{{ cliente()!.isActive ? 'Desactivar' : 'Activar' }}</span>
              </button>
              <mat-divider></mat-divider>
              <button mat-menu-item (click)="onDelete()" class="delete-action">
                <mat-icon>delete</mat-icon>
                <span>Eliminar</span>
              </button>
            </mat-menu>
          </div>
        </div>

        <div class="content-grid">
          <!-- Datos Fiscales -->
          <mat-card>
            <mat-card-header>
              <mat-card-title>
                <mat-icon>receipt</mat-icon>
                Datos Fiscales
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div class="info-grid">
                <div class="info-item">
                  <span class="label">Tipo Documento</span>
                  <span class="value">{{ cliente()!.tipoDocumento }}</span>
                </div>
                <div class="info-item">
                  <span class="label">Número</span>
                  <span class="value">{{ formatDocumento(cliente()!) }}</span>
                </div>
                <div class="info-item full-width">
                  <span class="label">Condición IVA</span>
                  <mat-chip [class]="'condicion-chip condicion-' + cliente()!.condicionIva.toLowerCase()">
                    {{ getCondicionIvaLabel(cliente()!.condicionIva) }}
                  </mat-chip>
                </div>
                @if (cliente()!.descuentoPct) {
                  <div class="info-item full-width">
                    <span class="label">Descuento</span>
                    <span class="value highlight">{{ cliente()!.descuentoPct }}%</span>
                  </div>
                }
              </div>
            </mat-card-content>
          </mat-card>

          <!-- Domicilio -->
          <mat-card>
            <mat-card-header>
              <mat-card-title>
                <mat-icon>location_on</mat-icon>
                Domicilio
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              @if (cliente()!.domicilio || cliente()!.localidad) {
                <div class="info-grid">
                  @if (cliente()!.domicilio) {
                    <div class="info-item full-width">
                      <span class="label">Dirección</span>
                      <span class="value">{{ cliente()!.domicilio }}</span>
                    </div>
                  }
                  @if (cliente()!.localidad) {
                    <div class="info-item">
                      <span class="label">Localidad</span>
                      <span class="value">{{ cliente()!.localidad }}</span>
                    </div>
                  }
                  @if (cliente()!.provincia) {
                    <div class="info-item">
                      <span class="label">Provincia</span>
                      <span class="value">{{ cliente()!.provincia }}</span>
                    </div>
                  }
                  @if (cliente()!.codigoPostal) {
                    <div class="info-item">
                      <span class="label">Código Postal</span>
                      <span class="value">{{ cliente()!.codigoPostal }}</span>
                    </div>
                  }
                </div>
              } @else {
                <p class="no-data">No hay información de domicilio</p>
              }
            </mat-card-content>
          </mat-card>

          <!-- Contacto -->
          <mat-card>
            <mat-card-header>
              <mat-card-title>
                <mat-icon>contact_mail</mat-icon>
                Datos de Contacto
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              @if (cliente()!.email || cliente()!.telefono) {
                <div class="info-grid">
                  @if (cliente()!.email) {
                    <div class="info-item full-width">
                      <span class="label">Email</span>
                      <a [href]="'mailto:' + cliente()!.email" class="value link">
                        <mat-icon>email</mat-icon>
                        {{ cliente()!.email }}
                      </a>
                    </div>
                  }
                  @if (cliente()!.telefono) {
                    <div class="info-item full-width">
                      <span class="label">Teléfono</span>
                      <a [href]="'tel:' + cliente()!.telefono" class="value link">
                        <mat-icon>phone</mat-icon>
                        {{ cliente()!.telefono }}
                      </a>
                    </div>
                  }
                </div>
              } @else {
                <p class="no-data">No hay información de contacto</p>
              }
            </mat-card-content>
          </mat-card>

          <!-- Notas -->
          @if (cliente()!.notas) {
            <mat-card class="full-width">
              <mat-card-header>
                <mat-card-title>
                  <mat-icon>notes</mat-icon>
                  Notas
                </mat-card-title>
              </mat-card-header>
              <mat-card-content>
                <p class="notas">{{ cliente()!.notas }}</p>
              </mat-card-content>
            </mat-card>
          }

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
                  <span class="value">{{ cliente()!.createdAt | date:'dd/MM/yyyy HH:mm' }}</span>
                </div>
                @if (cliente()!.updatedAt) {
                  <div class="info-item">
                    <span class="label">Última Actualización</span>
                    <span class="value">{{ cliente()!.updatedAt | date:'dd/MM/yyyy HH:mm' }}</span>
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
              <h3>Cliente no encontrado</h3>
              <p>El cliente solicitado no existe o fue eliminado</p>
              <button mat-raised-button color="primary" routerLink="/clientes">
                Volver a Clientes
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
      font-weight: 500;
    }

    .status-inactive {
      background: #ffebee;
      color: #c62828;
      font-weight: 500;
    }

    .header-actions {
      display: flex;
      gap: 8px;
    }

    .content-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
      gap: 20px;
    }

    .full-width {
      grid-column: 1 / -1;
    }

    mat-card-header {
      margin-bottom: 20px;
    }

    mat-card-title {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 18px;
      font-weight: 500;
      color: #333;
    }

    mat-card-title mat-icon {
      color: #673ab7;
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

    .info-item.full-width {
      grid-column: 1 / -1;
    }

    .label {
      font-size: 12px;
      color: #999;
      font-weight: 500;
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }

    .value {
      font-size: 15px;
      color: #333;
      font-weight: 400;
    }

    .value.highlight {
      color: #673ab7;
      font-weight: 600;
      font-size: 16px;
    }

    .value.link {
      display: flex;
      align-items: center;
      gap: 4px;
      color: #673ab7;
      text-decoration: none;
      transition: color 0.2s;
    }

    .value.link:hover {
      color: #512da8;
      text-decoration: underline;
    }

    .value.link mat-icon {
      font-size: 16px;
      width: 16px;
      height: 16px;
    }

    .condicion-chip {
      width: fit-content;
      font-size: 12px;
      font-weight: 500;
      min-height: 28px;
    }

    .condicion-ri { background: #e3f2fd; color: #1976d2; }
    .condicion-mt { background: #f3e5f5; color: #7b1fa2; }
    .condicion-ex { background: #e8f5e9; color: #388e3c; }
    .condicion-cf { background: #fff3e0; color: #f57c00; }
    .condicion-ni { background: #fce4ec; color: #c2185b; }

    .notas {
      margin: 0;
      color: #666;
      line-height: 1.6;
      white-space: pre-wrap;
    }

    .no-data {
      margin: 0;
      color: #999;
      font-style: italic;
      text-align: center;
      padding: 20px 0;
    }

    .delete-action {
      color: #f44336;
    }

    @media (max-width: 768px) {
      .content-grid {
        grid-template-columns: 1fr;
      }

      .info-grid {
        grid-template-columns: 1fr;
      }

      .header-actions {
        width: 100%;
        justify-content: stretch;
      }

      .header-actions button {
        flex: 1;
      }
    }
  `]
})
export class ClienteDetailComponent implements OnInit {
  private clienteService = inject(ClienteService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private snackBar = inject(MatSnackBar);

  cliente = signal<Cliente | null>(null);
  loading = signal(false);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadCliente(id);
    }
  }

  loadCliente(id: string): void {
    this.loading.set(true);
    this.clienteService.getById(id).subscribe({
      next: (cliente) => {
        this.cliente.set(cliente);
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);
        this.snackBar.open('Error al cargar el cliente', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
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

  getCondicionIvaLabel(condicion: string): string {
    return CONDICION_IVA_LABELS[condicion as keyof typeof CONDICION_IVA_LABELS] || condicion;
  }

  onToggleActive(): void {
    if (!this.cliente()) return;

    this.clienteService.toggleActive(this.cliente()!.id).subscribe({
      next: () => {
        const message = this.cliente()!.isActive 
          ? 'Cliente desactivado exitosamente'
          : 'Cliente activado exitosamente';
        
        this.snackBar.open(message, 'Cerrar', { duration: 3000 });
        this.loadCliente(this.cliente()!.id);
      },
      error: () => {
        this.snackBar.open('Error al cambiar estado del cliente', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onDelete(): void {
    if (!this.cliente()) return;

    const confirmDelete = confirm(
      `¿Estás seguro de eliminar a ${this.cliente()!.razonSocial}? Esta acción no se puede deshacer.`
    );

    if (confirmDelete) {
      this.clienteService.delete(this.cliente()!.id).subscribe({
        next: () => {
          this.snackBar.open('Cliente eliminado exitosamente', 'Cerrar', { duration: 3000 });
          this.router.navigate(['/clientes']);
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
}
