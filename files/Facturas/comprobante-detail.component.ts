// ============================================
// ARCHIVO: src/app/features/comprobantes/components/comprobante-detail/comprobante-detail.component.ts
// Vista de detalle del comprobante emitido
// ============================================

import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule, ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chip';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { ComprobanteService } from '../../services/comprobante.service';
import { 
  Comprobante,
  TIPO_COMPROBANTE_LABELS,
  ESTADO_COMPROBANTE_LABELS,
  discriminaIva
} from '../../models/comprobante.model';

@Component({
  selector: 'app-comprobante-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatDividerModule,
    MatProgressSpinnerModule,
    MatTableModule,
    MatTooltipModule,
    MatSnackBarModule,
    MatDialogModule
  ],
  template: `
    <div class="page-container">
      @if (loading()) {
        <div class="loading-container">
          <mat-spinner diameter="50"></mat-spinner>
          <p>Cargando comprobante...</p>
        </div>
      } @else if (comprobante()) {
        <!-- Header -->
        <div class="page-header">
          <div class="header-info">
            <div class="numero-grande">
              {{ comprobante()!.numeroFormateado }}
            </div>
            <div class="badges">
              <mat-chip [class]="'tipo-chip tipo-' + getTipoClass()">
                {{ getTipoLabel() }}
              </mat-chip>
              <mat-chip [class]="'estado-chip estado-' + comprobante()!.estado.toLowerCase()">
                <mat-icon>{{ getEstadoIcon() }}</mat-icon>
                {{ getEstadoLabel() }}
              </mat-chip>
            </div>
          </div>
          <div class="header-actions">
            @if (comprobante()!.estado === 'EMITIDA' || comprobante()!.estado === 'ENVIADA') {
              <button mat-raised-button color="primary" (click)="descargarPdf()">
                <mat-icon>picture_as_pdf</mat-icon>
                Descargar PDF
              </button>
              <button mat-raised-button (click)="enviarEmail()">
                <mat-icon>email</mat-icon>
                Enviar por Email
              </button>
            }
            <button mat-button routerLink="/comprobantes">
              <mat-icon>arrow_back</mat-icon>
              Volver
            </button>
          </div>
        </div>

        <!-- Información General -->
        <mat-card class="info-card">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>info</mat-icon>
              Información General
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="info-grid">
              <div class="info-item">
                <mat-icon>calendar_today</mat-icon>
                <div>
                  <span class="label">Fecha de Emisión</span>
                  <span class="value">{{ comprobante()!.fecha | date:'dd/MM/yyyy' }}</span>
                </div>
              </div>

              <div class="info-item">
                <mat-icon>store</mat-icon>
                <div>
                  <span class="label">Punto de Venta</span>
                  <span class="value">{{ formatPuntoVenta() }}</span>
                </div>
              </div>

              <div class="info-item">
                <mat-icon>attach_money</mat-icon>
                <div>
                  <span class="label">Moneda</span>
                  <span class="value">
                    {{ comprobante()!.moneda.codigo }}
                    @if (comprobante()!.tipoCambio !== 1) {
                      (TC: {{ comprobante()!.tipoCambio }})
                    }
                  </span>
                </div>
              </div>

              @if (comprobante()!.cae) {
                <div class="info-item cae-item">
                  <mat-icon>verified</mat-icon>
                  <div>
                    <span class="label">CAE</span>
                    <span class="value cae-value">{{ comprobante()!.cae }}</span>
                  </div>
                </div>

                <div class="info-item">
                  <mat-icon>event</mat-icon>
                  <div>
                    <span class="label">Vencimiento CAE</span>
                    <span class="value">{{ comprobante()!.caeVencimiento | date:'dd/MM/yyyy' }}</span>
                  </div>
                </div>
              }
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Datos del Cliente -->
        <mat-card class="info-card">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>person</mat-icon>
              Cliente
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="cliente-info">
              <div class="cliente-header">
                <h3>{{ comprobante()!.cliente.razonSocial }}</h3>
                <mat-chip class="condicion-chip">
                  {{ comprobante()!.cliente.condicionIva }}
                </mat-chip>
              </div>
              <div class="cliente-details">
                <div class="detail-row">
                  <mat-icon>badge</mat-icon>
                  <span>{{ comprobante()!.cliente.tipoDocumento }}: {{ comprobante()!.cliente.numeroDocumento }}</span>
                </div>
                @if (comprobante()!.cliente.domicilio) {
                  <div class="detail-row">
                    <mat-icon>location_on</mat-icon>
                    <span>{{ comprobante()!.cliente.domicilio }}</span>
                  </div>
                }
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Detalle de Items -->
        <mat-card class="detalle-card">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>list</mat-icon>
              Detalle del Comprobante
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="table-container">
              <table mat-table [dataSource]="comprobante()!.detalles" class="detalle-table">
                
                <!-- Descripción -->
                <ng-container matColumnDef="descripcion">
                  <th mat-header-cell *matHeaderCellDef>Descripción</th>
                  <td mat-cell *matCellDef="let item">
                    <div class="item-desc">
                      <strong>{{ item.descripcion }}</strong>
                      @if (item.codigo) {
                        <span class="item-code">{{ item.codigo }}</span>
                      }
                    </div>
                  </td>
                </ng-container>

                <!-- Cantidad -->
                <ng-container matColumnDef="cantidad">
                  <th mat-header-cell *matHeaderCellDef>Cantidad</th>
                  <td mat-cell *matCellDef="let item">
                    {{ item.cantidad }} {{ item.unidadMedida }}
                  </td>
                </ng-container>

                <!-- Precio Unitario -->
                <ng-container matColumnDef="precio">
                  <th mat-header-cell *matHeaderCellDef>P. Unitario</th>
                  <td mat-cell *matCellDef="let item">
                    {{ formatCurrency(item.precioUnitario) }}
                  </td>
                </ng-container>

                <!-- Descuento -->
                <ng-container matColumnDef="descuento">
                  <th mat-header-cell *matHeaderCellDef>Desc.</th>
                  <td mat-cell *matCellDef="let item">
                    @if (item.descuentoPct > 0) {
                      <span class="descuento">{{ item.descuentoPct }}%</span>
                    } @else {
                      <span class="no-data">-</span>
                    }
                  </td>
                </ng-container>

                <!-- Subtotal -->
                <ng-container matColumnDef="subtotal">
                  <th mat-header-cell *matHeaderCellDef>Subtotal</th>
                  <td mat-cell *matCellDef="let item">
                    {{ formatCurrency(item.subtotal) }}
                  </td>
                </ng-container>

                <!-- IVA -->
                @if (discriminaIvaComp()) {
                  <ng-container matColumnDef="iva">
                    <th mat-header-cell *matHeaderCellDef>IVA</th>
                    <td mat-cell *matCellDef="let item">
                      <div class="iva-cell">
                        <span class="iva-alicuota">{{ item.alicuotaIva }}%</span>
                        <span class="iva-monto">{{ formatCurrency(item.montoIva) }}</span>
                      </div>
                    </td>
                  </ng-container>
                }

                <!-- Total -->
                <ng-container matColumnDef="total">
                  <th mat-header-cell *matHeaderCellDef>Total</th>
                  <td mat-cell *matCellDef="let item">
                    <strong>{{ formatCurrency(item.total) }}</strong>
                  </td>
                </ng-container>

                <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
                <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
              </table>
            </div>

            <!-- Totales -->
            <div class="totales-section">
              <div class="totales-grid">
                <div class="total-row">
                  <span class="label">Subtotal:</span>
                  <span class="value">{{ formatCurrency(comprobante()!.subtotal) }}</span>
                </div>
                @if (discriminaIvaComp()) {
                  <div class="total-row iva-row">
                    <span class="label">IVA (21%):</span>
                    <span class="value">{{ formatCurrency(comprobante()!.totalIva) }}</span>
                  </div>
                }
                <mat-divider></mat-divider>
                <div class="total-row total-final">
                  <span class="label">TOTAL:</span>
                  <span class="value">{{ formatCurrency(comprobante()!.total) }}</span>
                </div>
              </div>
            </div>

            <!-- Observaciones -->
            @if (comprobante()!.observaciones) {
              <mat-divider></mat-divider>
              <div class="observaciones-section">
                <h4>
                  <mat-icon>note</mat-icon>
                  Observaciones
                </h4>
                <p>{{ comprobante()!.observaciones }}</p>
              </div>
            }
          </mat-card-content>
        </mat-card>

        <!-- Información ARCA (si está emitida) -->
        @if (comprobante()!.cae) {
          <mat-card class="arca-card">
            <mat-card-header>
              <mat-card-title>
                <mat-icon>verified_user</mat-icon>
                Información de ARCA
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div class="arca-info">
                <div class="arca-item">
                  <span class="label">Código de Autorización Electrónico (CAE):</span>
                  <span class="value cae-display">{{ comprobante()!.cae }}</span>
                </div>
                <div class="arca-item">
                  <span class="label">Fecha de Vencimiento:</span>
                  <span class="value">{{ comprobante()!.caeVencimiento | date:'dd/MM/yyyy' }}</span>
                </div>
                <div class="arca-item">
                  <span class="label">Comprobante Electrónico Original:</span>
                  <span class="value">
                    <mat-icon class="check-icon">check_circle</mat-icon>
                    Válido ante ARCA
                  </span>
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        }

        <!-- Error (si hay) -->
        @if (comprobante()!.estado === 'ERROR' && comprobante()!.errorMensaje) {
          <mat-card class="error-card">
            <mat-card-content>
              <div class="error-info">
                <mat-icon>error</mat-icon>
                <div>
                  <h4>Error al emitir el comprobante</h4>
                  <p>{{ comprobante()!.errorMensaje }}</p>
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        }

      } @else {
        <div class="empty-state">
          <mat-icon>error_outline</mat-icon>
          <h3>Comprobante no encontrado</h3>
          <button mat-raised-button color="primary" routerLink="/comprobantes">
            Volver al Listado
          </button>
        </div>
      }
    </div>
  `,
  styles: [`
    .page-container {
      max-width: 1200px;
      margin: 0 auto;
      padding-bottom: 40px;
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
      margin: 0 0 24px;
    }

    /* Header */
    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 24px;
      gap: 24px;
    }

    .header-info {
      flex: 1;
    }

    .numero-grande {
      font-size: 32px;
      font-weight: 700;
      font-family: monospace;
      color: #333;
      margin-bottom: 12px;
    }

    .badges {
      display: flex;
      gap: 8px;
      flex-wrap: wrap;
    }

    .tipo-chip {
      font-size: 12px;
      font-weight: 600;
    }

    .tipo-fa, .tipo-nca, .tipo-nda { background: #e3f2fd; color: #1976d2; }
    .tipo-fb, .tipo-ncb, .tipo-ndb { background: #f3e5f5; color: #7b1fa2; }
    .tipo-fc, .tipo-ncc, .tipo-ndc { background: #fff3e0; color: #f57c00; }

    .estado-chip {
      font-size: 12px;
    }

    .estado-borrador { background: #fff3e0; color: #f57c00; }
    .estado-emitida { background: #e8f5e9; color: #2e7d32; }
    .estado-enviada { background: #e3f2fd; color: #1976d2; }
    .estado-error { background: #ffebee; color: #c62828; }

    .header-actions {
      display: flex;
      gap: 12px;
      flex-wrap: wrap;
    }

    /* Cards */
    .info-card, .detalle-card, .arca-card, .error-card {
      margin-bottom: 24px;
    }

    mat-card-header {
      margin-bottom: 20px;
    }

    mat-card-title {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 18px;
    }

    /* Info Grid */
    .info-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      gap: 24px;
    }

    .info-item {
      display: flex;
      gap: 12px;
      align-items: flex-start;
    }

    .info-item mat-icon {
      color: #666;
      margin-top: 4px;
    }

    .info-item .label {
      display: block;
      font-size: 12px;
      color: #666;
      text-transform: uppercase;
      margin-bottom: 4px;
    }

    .info-item .value {
      display: block;
      font-size: 16px;
      font-weight: 600;
      color: #333;
    }

    .cae-item {
      grid-column: 1 / -1;
    }

    .cae-value {
      font-family: monospace;
      font-size: 18px;
      color: #2e7d32;
    }

    /* Cliente */
    .cliente-info {
      background: #f5f5f5;
      padding: 20px;
      border-radius: 8px;
    }

    .cliente-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 16px;
    }

    .cliente-header h3 {
      margin: 0;
      font-size: 20px;
      color: #333;
    }

    .condicion-chip {
      background: #e3f2fd;
      color: #1976d2;
      font-weight: 600;
    }

    .cliente-details {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .detail-row {
      display: flex;
      align-items: center;
      gap: 8px;
      color: #666;
    }

    .detail-row mat-icon {
      font-size: 18px;
      width: 18px;
      height: 18px;
    }

    /* Tabla Detalle */
    .table-container {
      overflow-x: auto;
      margin-bottom: 24px;
    }

    .detalle-table {
      width: 100%;
    }

    .item-desc {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .item-code {
      font-size: 11px;
      color: #999;
      font-family: monospace;
    }

    .descuento {
      color: #2e7d32;
      font-weight: 600;
    }

    .no-data {
      color: #999;
    }

    .iva-cell {
      display: flex;
      flex-direction: column;
      gap: 2px;
    }

    .iva-alicuota {
      font-size: 11px;
      color: #666;
    }

    .iva-monto {
      font-weight: 600;
    }

    /* Totales */
    .totales-section {
      display: flex;
      justify-content: flex-end;
      padding: 20px;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      border-radius: 8px;
      color: white;
    }

    .totales-grid {
      min-width: 400px;
      display: flex;
      flex-direction: column;
      gap: 12px;
    }

    .total-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
    }

    .total-row .label {
      font-size: 14px;
      opacity: 0.9;
    }

    .total-row .value {
      font-size: 18px;
      font-weight: 600;
    }

    .total-row.total-final {
      margin-top: 8px;
      padding-top: 16px;
    }

    .total-row.total-final .label {
      font-size: 18px;
      font-weight: 600;
    }

    .total-row.total-final .value {
      font-size: 32px;
      font-weight: 700;
    }

    /* Observaciones */
    .observaciones-section {
      margin-top: 20px;
      padding-top: 20px;
    }

    .observaciones-section h4 {
      display: flex;
      align-items: center;
      gap: 8px;
      margin: 0 0 12px;
      font-size: 14px;
      color: #666;
      text-transform: uppercase;
    }

    .observaciones-section p {
      margin: 0;
      color: #333;
      line-height: 1.6;
    }

    /* ARCA Card */
    .arca-card {
      background: #e8f5e9;
    }

    .arca-info {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }

    .arca-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
    }

    .arca-item .label {
      color: #666;
      font-size: 14px;
    }

    .arca-item .value {
      font-weight: 600;
      color: #333;
    }

    .cae-display {
      font-family: monospace;
      font-size: 20px;
      color: #2e7d32;
    }

    .check-icon {
      color: #2e7d32;
      vertical-align: middle;
      margin-right: 4px;
    }

    /* Error Card */
    .error-card {
      background: #ffebee;
    }

    .error-info {
      display: flex;
      gap: 16px;
      color: #c62828;
    }

    .error-info mat-icon {
      font-size: 32px;
      width: 32px;
      height: 32px;
    }

    .error-info h4 {
      margin: 0 0 8px;
      font-size: 16px;
    }

    .error-info p {
      margin: 0;
    }

    @media (max-width: 768px) {
      .page-header {
        flex-direction: column;
      }

      .header-actions {
        width: 100%;
      }

      .header-actions button {
        flex: 1;
      }

      .totales-grid {
        min-width: auto;
      }
    }
  `]
})
export class ComprobanteDetailComponent implements OnInit {
  private comprobanteService = inject(ComprobanteService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  comprobante = signal<Comprobante | null>(null);
  loading = signal(true);

  displayedColumns: string[] = [];
  discriminaIvaComp = () => {
    const comp = this.comprobante();
    return comp ? discriminaIva(comp.tipoComprobante as any) : false;
  };

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadComprobante(id);
    }
  }

  loadComprobante(id: string): void {
    this.loading.set(true);
    this.comprobanteService.getById(id).subscribe({
      next: (comp) => {
        this.comprobante.set(comp);
        this.setupColumns();
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.snackBar.open('Error al cargar el comprobante', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  setupColumns(): void {
    this.displayedColumns = [
      'descripcion',
      'cantidad',
      'precio',
      'descuento',
      'subtotal'
    ];

    if (this.discriminaIvaComp()) {
      this.displayedColumns.push('iva');
    }

    this.displayedColumns.push('total');
  }

  descargarPdf(): void {
    const id = this.comprobante()?.id;
    if (!id) return;

    this.comprobanteService.getPdf(id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `${this.comprobante()!.numeroFormateado}.pdf`;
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

  enviarEmail(): void {
    const id = this.comprobante()?.id;
    if (!id) return;

    const email = prompt('Email del destinatario:');
    if (email) {
      this.comprobanteService.enviarEmail(id, { email }).subscribe({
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

  getTipoLabel(): string {
    const tipo = this.comprobante()?.tipoComprobante;
    return tipo ? TIPO_COMPROBANTE_LABELS[tipo as any] || tipo : '';
  }

  getTipoClass(): string {
    return this.comprobante()?.tipoComprobante.toLowerCase() || '';
  }

  getEstadoLabel(): string {
    const estado = this.comprobante()?.estado;
    return estado ? ESTADO_COMPROBANTE_LABELS[estado as any] || estado : '';
  }

  getEstadoIcon(): string {
    const icons: Record<string, string> = {
      'BORRADOR': 'edit',
      'EMITIDA': 'check_circle',
      'ENVIADA': 'email',
      'ERROR': 'error'
    };
    return icons[this.comprobante()?.estado || ''] || 'help';
  }

  formatPuntoVenta(): string {
    const pv = this.comprobante()?.puntoVenta;
    return pv ? pv.numero.toString().padStart(4, '0') : '';
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('es-AR', {
      style: 'currency',
      currency: 'ARS'
    }).format(amount);
  }
}
