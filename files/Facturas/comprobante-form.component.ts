// ============================================
// ARCHIVO: src/app/features/comprobantes/components/comprobante-form/comprobante-form.component.ts
// Formulario de emisión de comprobantes - COMPONENTE MÁS COMPLEJO DEL SISTEMA
// ============================================

import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, FormArray, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatStepperModule } from '@angular/material/stepper';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatChipsModule } from '@angular/material/chip';
import { Observable, of } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, map } from 'rxjs/operators';
import { ComprobanteService } from '../../services/comprobante.service';
import { ClienteService } from '../../../clientes/services/cliente.service';
import { ProductoService } from '../../../productos/services/producto.service';
import { PuntoVentaService } from '../../../puntos-venta/services/punto-venta.service';
import { 
  getTipoComprobanteByCondicionIva,
  discriminaIva,
  TipoComprobante 
} from '../../models/comprobante.model';
import { Cliente } from '../../../clientes/models/cliente.model';
import { Producto } from '../../../productos/models/producto.model';
import { PuntoVenta } from '../../../puntos-venta/models/punto-venta.model';

interface LineaTotales {
  subtotal: number;
  montoIva: number;
  total: number;
}

@Component({
  selector: 'app-comprobante-form',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatAutocompleteModule,
    MatCheckboxModule,
    MatDividerModule,
    MatProgressSpinnerModule,
    MatStepperModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatChipsModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div class="header-title">
          <h1>Nueva Factura</h1>
          <p class="subtitle">Emitir comprobante electrónico</p>
        </div>
        <button mat-button routerLink="/comprobantes" class="back-button">
          <mat-icon>arrow_back</mat-icon>
          Volver
        </button>
      </div>

      <form [formGroup]="comprobanteForm" (ngSubmit)="onSubmit()">
        
        <!-- Cabecera -->
        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>info</mat-icon>
              Información General
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="form-grid">
              
              <!-- Punto de Venta -->
              <mat-form-field appearance="outline">
                <mat-label>Punto de Venta *</mat-label>
                <mat-select formControlName="puntoVentaId">
                  @for (pv of puntosVenta(); track pv.id) {
                    <mat-option [value]="pv.id">
                      {{ pv.numero.toString().padStart(4, '0') }}
                      @if (pv.nombre) {
                        - {{ pv.nombre }}
                      }
                      @if (pv.isDefault) {
                        <mat-chip class="default-chip">Predeterminado</mat-chip>
                      }
                    </mat-option>
                  }
                </mat-select>
                <mat-icon matPrefix>store</mat-icon>
                @if (comprobanteForm.get('puntoVentaId')?.hasError('required') && comprobanteForm.get('puntoVentaId')?.touched) {
                  <mat-error>Debe seleccionar un punto de venta</mat-error>
                }
              </mat-form-field>

              <!-- Fecha -->
              <mat-form-field appearance="outline">
                <mat-label>Fecha *</mat-label>
                <input matInput [matDatepicker]="picker" formControlName="fecha">
                <mat-datepicker-toggle matSuffix [for]="picker"></mat-datepicker-toggle>
                <mat-datepicker #picker></mat-datepicker>
                <mat-icon matPrefix>calendar_today</mat-icon>
              </mat-form-field>

              <!-- Moneda (opcional) -->
              <mat-form-field appearance="outline">
                <mat-label>Moneda</mat-label>
                <mat-select formControlName="monedaId">
                  <mat-option value="">ARS (Pesos)</mat-option>
                  <mat-option value="usd">USD (Dólares)</mat-option>
                </mat-select>
                <mat-icon matPrefix>attach_money</mat-icon>
              </mat-form-field>

              <!-- Tipo de Cambio (si USD) -->
              @if (comprobanteForm.get('monedaId')?.value) {
                <mat-form-field appearance="outline">
                  <mat-label>Tipo de Cambio</mat-label>
                  <input matInput type="number" formControlName="tipoCambio" 
                         step="0.01" min="0">
                  <mat-icon matPrefix>currency_exchange</mat-icon>
                </mat-form-field>
              }
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Cliente -->
        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>person</mat-icon>
              Cliente
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            
            <!-- Selector: Cliente Existente u Ocasional -->
            <div class="cliente-selector">
              <button type="button" mat-raised-button 
                      [color]="!usarClienteOcasional() ? 'primary' : ''"
                      (click)="usarClienteOcasional.set(false)">
                <mat-icon>people</mat-icon>
                Cliente Existente
              </button>
              <button type="button" mat-raised-button 
                      [color]="usarClienteOcasional() ? 'primary' : ''"
                      (click)="usarClienteOcasional.set(true)">
                <mat-icon>person_add</mat-icon>
                Cliente Ocasional
              </button>
            </div>

            @if (!usarClienteOcasional()) {
              <!-- Buscar Cliente Existente -->
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Buscar Cliente</mat-label>
                <input matInput 
                       [formControl]="clienteSearchControl"
                       [matAutocomplete]="autoCliente"
                       placeholder="Razón social, CUIT, DNI...">
                <mat-icon matPrefix>search</mat-icon>
                @if (clienteSearchControl.value && typeof clienteSearchControl.value === 'object') {
                  <button mat-icon-button matSuffix (click)="clearCliente()" type="button">
                    <mat-icon>close</mat-icon>
                  </button>
                }
                <mat-autocomplete #autoCliente="matAutocomplete"
                                  [displayWith]="displayCliente"
                                  (optionSelected)="onClienteSelected($event.option.value)">
                  @for (cliente of clientesFiltrados$ | async; track cliente.id) {
                    <mat-option [value]="cliente">
                      <div class="cliente-option">
                        <strong>{{ cliente.razonSocial }}</strong>
                        <span class="cliente-doc">{{ cliente.numeroDocumento }}</span>
                      </div>
                    </mat-option>
                  }
                </mat-autocomplete>
              </mat-form-field>

              @if (clienteSeleccionado()) {
                <div class="cliente-info">
                  <mat-icon>check_circle</mat-icon>
                  <div>
                    <strong>{{ clienteSeleccionado()!.razonSocial }}</strong>
                    <p>{{ clienteSeleccionado()!.numeroDocumento }} - {{ clienteSeleccionado()!.condicionIva }}</p>
                  </div>
                  <mat-chip [class]="'tipo-chip tipo-' + tipoComprobanteCalculado().toLowerCase()">
                    {{ tipoComprobanteCalculado() }}
                  </mat-chip>
                </div>
              }
            } @else {
              <!-- Cliente Ocasional -->
              <div formGroupName="clienteOcasional" class="form-grid">
                <mat-form-field appearance="outline">
                  <mat-label>Tipo de Documento *</mat-label>
                  <mat-select formControlName="tipoDocumento">
                    <mat-option value="CUIT">CUIT</mat-option>
                    <mat-option value="CUIL">CUIL</mat-option>
                    <mat-option value="DNI">DNI</mat-option>
                  </mat-select>
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Número de Documento *</mat-label>
                  <input matInput formControlName="numeroDocumento" 
                         placeholder="20-12345678-9">
                </mat-form-field>

                <mat-form-field appearance="outline" class="col-2">
                  <mat-label>Razón Social *</mat-label>
                  <input matInput formControlName="razonSocial" 
                         placeholder="Nombre completo o razón social">
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Condición IVA *</mat-label>
                  <mat-select formControlName="condicionIva"
                              (selectionChange)="onCondicionIvaChange()">
                    <mat-option value="RI">Responsable Inscripto</mat-option>
                    <mat-option value="MT">Monotributista</mat-option>
                    <mat-option value="EX">Exento</mat-option>
                    <mat-option value="CF">Consumidor Final</mat-option>
                    <mat-option value="NI">No Inscripto</mat-option>
                  </mat-select>
                </mat-form-field>

                <mat-form-field appearance="outline" class="col-2">
                  <mat-label>Domicilio</mat-label>
                  <input matInput formControlName="domicilio">
                </mat-form-field>

                <div class="col-2">
                  <mat-checkbox formControlName="guardarCliente">
                    Guardar cliente en el catálogo
                  </mat-checkbox>
                </div>
              </div>
            }
          </mat-card-content>
        </mat-card>

        <!-- Líneas de Detalle -->
        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>list</mat-icon>
              Líneas de Detalle
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            
            <div formArrayName="detalles" class="detalles-container">
              @for (linea of detallesArray.controls; track i; let i = $index) {
                <div [formGroupName]="i" class="linea-detalle">
                  <div class="linea-header">
                    <span class="linea-numero">{{ i + 1 }}</span>
                    <button mat-icon-button type="button" 
                            (click)="eliminarLinea(i)"
                            [disabled]="detallesArray.length === 1"
                            matTooltip="Eliminar línea">
                      <mat-icon>delete</mat-icon>
                    </button>
                  </div>

                  <div class="linea-fields">
                    <!-- Buscar Producto o descripción manual -->
                    <mat-form-field appearance="outline" class="producto-field">
                      <mat-label>Producto / Descripción *</mat-label>
                      <input matInput 
                             [formControl]="getProductoSearchControl(i)"
                             [matAutocomplete]="autoProducto"
                             placeholder="Buscar producto o escribir descripción...">
                      <mat-icon matPrefix>search</mat-icon>
                      <mat-autocomplete #autoProducto="matAutocomplete"
                                        [displayWith]="displayProducto"
                                        (optionSelected)="onProductoSelected($event.option.value, i)">
                        @for (producto of productosFiltrados$ | async; track producto.id) {
                          <mat-option [value]="producto">
                            <div class="producto-option">
                              <strong>{{ producto.descripcion }}</strong>
                              @if (producto.codigo) {
                                <span class="producto-codigo">{{ producto.codigo }}</span>
                              }
                              <span class="producto-precio">{{ formatCurrency(producto.precioUnitario) }}</span>
                            </div>
                          </mat-option>
                        }
                      </mat-autocomplete>
                    </mat-form-field>

                    <!-- Cantidad -->
                    <mat-form-field appearance="outline" class="cantidad-field">
                      <mat-label>Cantidad *</mat-label>
                      <input matInput type="number" formControlName="cantidad" 
                             step="0.01" min="0.01">
                      <mat-icon matPrefix>numbers</mat-icon>
                    </mat-form-field>

                    <!-- Unidad de Medida -->
                    <mat-form-field appearance="outline" class="unidad-field">
                      <mat-label>Unidad *</mat-label>
                      <mat-select formControlName="unidadMedida">
                        <mat-option value="UN">Unidad</mat-option>
                        <mat-option value="KG">Kilogramo</mat-option>
                        <mat-option value="LT">Litro</mat-option>
                        <mat-option value="MT">Metro</mat-option>
                        <mat-option value="M2">Metro²</mat-option>
                        <mat-option value="M3">Metro³</mat-option>
                        <mat-option value="HS">Hora</mat-option>
                        <mat-option value="DI">Día</mat-option>
                        <mat-option value="MES">Mes</mat-option>
                      </mat-select>
                    </mat-form-field>

                    <!-- Precio Unitario -->
                    <mat-form-field appearance="outline" class="precio-field">
                      <mat-label>Precio Unit. *</mat-label>
                      <input matInput type="number" formControlName="precioUnitario" 
                             step="0.01" min="0">
                      <span matPrefix>$&nbsp;</span>
                    </mat-form-field>

                    <!-- Descuento % -->
                    <mat-form-field appearance="outline" class="descuento-field">
                      <mat-label>Desc. %</mat-label>
                      <input matInput type="number" formControlName="descuentoPct" 
                             step="0.01" min="0" max="100">
                      <mat-icon matPrefix>percent</mat-icon>
                    </mat-form-field>

                    <!-- IVA % -->
                    <mat-form-field appearance="outline" class="iva-field">
                      <mat-label>IVA % *</mat-label>
                      <mat-select formControlName="alicuotaIva">
                        <mat-option [value]="0">0% (Exento)</mat-option>
                        <mat-option [value]="10.5">10.5%</mat-option>
                        <mat-option [value]="21">21%</mat-option>
                        <mat-option [value]="27">27%</mat-option>
                      </mat-select>
                    </mat-form-field>

                    <!-- Totales de la línea (readonly) -->
                    <div class="linea-totales">
                      <div class="total-item">
                        <span class="label">Subtotal:</span>
                        <span class="value">{{ formatCurrency(getLineaTotal(i).subtotal) }}</span>
                      </div>
                      @if (discriminaIvaCalculado()) {
                        <div class="total-item">
                          <span class="label">IVA:</span>
                          <span class="value">{{ formatCurrency(getLineaTotal(i).montoIva) }}</span>
                        </div>
                      }
                      <div class="total-item total-final">
                        <span class="label">Total:</span>
                        <span class="value">{{ formatCurrency(getLineaTotal(i).total) }}</span>
                      </div>
                    </div>
                  </div>
                </div>
              }
            </div>

            <button type="button" mat-raised-button 
                    (click)="agregarLinea()" 
                    class="add-line-button">
              <mat-icon>add</mat-icon>
              Agregar Línea
            </button>
          </mat-card-content>
        </mat-card>

        <!-- Totales y Observaciones -->
        <mat-card class="form-section">
          <mat-card-content>
            <div class="totales-observaciones">
              
              <!-- Observaciones -->
              <mat-form-field appearance="outline" class="observaciones-field">
                <mat-label>Observaciones</mat-label>
                <textarea matInput formControlName="observaciones" 
                          rows="4" 
                          placeholder="Notas adicionales (opcional)"></textarea>
                <mat-icon matPrefix>note</mat-icon>
              </mat-form-field>

              <!-- Totales -->
              <div class="totales-panel">
                <h3>Totales del Comprobante</h3>
                <div class="totales-grid">
                  <div class="total-row">
                    <span class="label">Subtotal:</span>
                    <span class="value">{{ formatCurrency(totalesComprobante().subtotal) }}</span>
                  </div>
                  @if (discriminaIvaCalculado()) {
                    <div class="total-row iva-row">
                      <span class="label">IVA (21%):</span>
                      <span class="value">{{ formatCurrency(totalesComprobante().totalIva) }}</span>
                    </div>
                  }
                  <mat-divider></mat-divider>
                  <div class="total-row total-final">
                    <span class="label">TOTAL:</span>
                    <span class="value">{{ formatCurrency(totalesComprobante().total) }}</span>
                  </div>
                </div>

                @if (tipoComprobanteCalculado()) {
                  <div class="tipo-comprobante-badge">
                    <mat-chip [class]="'tipo-chip tipo-' + tipoComprobanteCalculado().toLowerCase()">
                      Se emitirá: {{ getTipoLabel(tipoComprobanteCalculado()) }}
                    </mat-chip>
                  </div>
                }
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Errores de validación -->
        @if (errorMessages().length > 0) {
          <mat-card class="error-card">
            <mat-card-content>
              <div class="error-list">
                <mat-icon>error_outline</mat-icon>
                <div>
                  <h4>Errores de validación:</h4>
                  <ul>
                    @for (error of errorMessages(); track error) {
                      <li>{{ error }}</li>
                    }
                  </ul>
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        }

        <!-- Botones de acción -->
        <div class="form-actions">
          <button type="button" mat-button routerLink="/comprobantes" 
                  [disabled]="submitting()">
            Cancelar
          </button>
          <button type="submit" mat-raised-button color="primary" 
                  [disabled]="submitting() || comprobanteForm.invalid">
            @if (submitting()) {
              <mat-spinner diameter="20" class="button-spinner"></mat-spinner>
              <span>{{ progressMessage() }}</span>
            } @else {
              <mat-icon>receipt</mat-icon>
              <span>Emitir Comprobante</span>
            }
          </button>
        </div>

      </form>
    </div>
  `,
  styles: [`
    .page-container {
      max-width: 1400px;
      margin: 0 auto;
      padding-bottom: 40px;
    }

    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 24px;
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

    .form-section {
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

    .form-grid {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 16px;
    }

    .col-2 {
      grid-column: span 2;
    }

    .full-width {
      width: 100%;
    }

    /* Cliente */
    .cliente-selector {
      display: flex;
      gap: 16px;
      margin-bottom: 24px;
    }

    .cliente-option {
      display: flex;
      flex-direction: column;
    }

    .cliente-doc {
      font-size: 12px;
      color: #666;
    }

    .cliente-info {
      display: flex;
      align-items: center;
      gap: 16px;
      padding: 16px;
      background: #e8f5e9;
      border-radius: 8px;
      margin-top: 16px;
    }

    .cliente-info mat-icon {
      color: #2e7d32;
    }

    .cliente-info strong {
      display: block;
      margin-bottom: 4px;
    }

    .cliente-info p {
      margin: 0;
      font-size: 13px;
      color: #666;
    }

    /* Líneas de Detalle */
    .detalles-container {
      display: flex;
      flex-direction: column;
      gap: 20px;
    }

    .linea-detalle {
      border: 1px solid #e0e0e0;
      border-radius: 8px;
      padding: 16px;
      background: #fafafa;
    }

    .linea-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 16px;
    }

    .linea-numero {
      font-size: 14px;
      font-weight: 700;
      color: #666;
      background: #fff;
      padding: 4px 12px;
      border-radius: 12px;
      border: 1px solid #e0e0e0;
    }

    .linea-fields {
      display: grid;
      grid-template-columns: 2fr 0.8fr 0.8fr 1fr 0.8fr 0.8fr;
      gap: 12px;
      align-items: start;
    }

    .producto-field {
      grid-column: 1 / 7;
    }

    .linea-totales {
      grid-column: 1 / 7;
      display: flex;
      justify-content: flex-end;
      gap: 24px;
      padding: 12px 16px;
      background: #fff;
      border-radius: 4px;
      margin-top: 8px;
    }

    .total-item {
      display: flex;
      flex-direction: column;
      align-items: flex-end;
    }

    .total-item .label {
      font-size: 11px;
      color: #666;
      text-transform: uppercase;
    }

    .total-item .value {
      font-size: 16px;
      font-weight: 600;
      color: #333;
    }

    .total-item.total-final .value {
      font-size: 20px;
      color: #2e7d32;
    }

    .producto-option {
      display: flex;
      gap: 12px;
      align-items: center;
    }

    .producto-codigo {
      font-size: 11px;
      color: #999;
      font-family: monospace;
    }

    .producto-precio {
      margin-left: auto;
      font-weight: 600;
      color: #2e7d32;
    }

    .add-line-button {
      margin-top: 16px;
      width: 100%;
    }

    /* Totales y Observaciones */
    .totales-observaciones {
      display: grid;
      grid-template-columns: 1fr 400px;
      gap: 24px;
    }

    .observaciones-field {
      width: 100%;
    }

    .totales-panel {
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
      padding: 24px;
      border-radius: 8px;
    }

    .totales-panel h3 {
      margin: 0 0 16px;
      font-size: 16px;
      font-weight: 500;
    }

    .totales-grid {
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

    .tipo-comprobante-badge {
      margin-top: 16px;
      text-align: center;
    }

    .tipo-chip {
      background: rgba(255,255,255,0.2) !important;
      color: white !important;
      font-weight: 600;
    }

    /* Error Card */
    .error-card {
      background: #ffebee;
      margin-bottom: 24px;
    }

    .error-list {
      display: flex;
      gap: 16px;
      color: #c62828;
    }

    .error-list mat-icon {
      font-size: 32px;
      width: 32px;
      height: 32px;
    }

    .error-list h4 {
      margin: 0 0 8px;
      font-size: 16px;
    }

    .error-list ul {
      margin: 0;
      padding-left: 20px;
    }

    .error-list li {
      margin-bottom: 4px;
    }

    /* Form Actions */
    .form-actions {
      display: flex;
      justify-content: flex-end;
      gap: 16px;
      margin-top: 24px;
    }

    .form-actions button {
      min-width: 140px;
    }

    .button-spinner {
      display: inline-block;
      margin-right: 8px;
    }

    .default-chip {
      font-size: 10px;
      min-height: 18px;
      padding: 0 6px;
      margin-left: 8px;
    }

    @media (max-width: 1200px) {
      .linea-fields {
        grid-template-columns: 1fr;
      }

      .producto-field,
      .linea-totales {
        grid-column: 1 / 2;
      }

      .totales-observaciones {
        grid-template-columns: 1fr;
      }
    }

    @media (max-width: 768px) {
      .form-grid {
        grid-template-columns: 1fr;
      }

      .col-2 {
        grid-column: 1;
      }
    }
  `]
})
export class ComprobanteFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private comprobanteService = inject(ComprobanteService);
  private clienteService = inject(ClienteService);
  private productoService = inject(ProductoService);
  private puntoVentaService = inject(PuntoVentaService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  comprobanteForm: FormGroup;
  clienteSearchControl = new FormControl('');
  productoSearchControls: FormControl[] = [];
  
  puntosVenta = signal<PuntoVenta[]>([]);
  clienteSeleccionado = signal<Cliente | null>(null);
  usarClienteOcasional = signal(false);
  submitting = signal(false);
  errorMessages = signal<string[]>([]);
  progressMessage = signal('Emitiendo...');

  clientesFiltrados$: Observable<Cliente[]>;
  productosFiltrados$: Observable<Producto[]> = of([]);

  tipoComprobanteCalculado = computed(() => {
    if (this.clienteSeleccionado()) {
      return getTipoComprobanteByCondicionIva(this.clienteSeleccionado()!.condicionIva);
    }
    const ocasional = this.comprobanteForm.get('clienteOcasional');
    if (ocasional?.get('condicionIva')?.value) {
      return getTipoComprobanteByCondicionIva(ocasional.get('condicionIva')!.value);
    }
    return 'FC' as TipoComprobante;
  });

  discriminaIvaCalculado = computed(() => {
    return discriminaIva(this.tipoComprobanteCalculado());
  });

  totalesComprobante = computed(() => {
    const detalles = this.detallesArray.controls.map((_, i) => this.getLineaTotal(i));
    return this.comprobanteService.calcularTotalesComprobante(detalles);
  });

  constructor() {
    this.comprobanteForm = this.fb.group({
      puntoVentaId: ['', Validators.required],
      clienteId: [''],
      clienteOcasional: this.fb.group({
        tipoDocumento: ['CUIT'],
        numeroDocumento: ['', Validators.required],
        razonSocial: ['', Validators.required],
        condicionIva: ['RI', Validators.required],
        domicilio: [''],
        guardarCliente: [false]
      }),
      fecha: [new Date(), Validators.required],
      monedaId: [''],
      tipoCambio: [1, [Validators.required, Validators.min(0)]],
      observaciones: [''],
      detalles: this.fb.array([], Validators.minLength(1))
    });

    this.clientesFiltrados$ = this.clienteSearchControl.valueChanges.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(term => 
        typeof term === 'string' && term.length >= 2
          ? this.clienteService.search(term, 10)
          : of([])
      )
    );

    // Agregar primera línea por defecto
    this.agregarLinea();
  }

  ngOnInit(): void {
    this.loadPuntosVenta();
  }

  loadPuntosVenta(): void {
    this.puntoVentaService.getAll().subscribe({
      next: (pvs) => {
        this.puntosVenta.set(pvs);
        // Seleccionar automáticamente el predeterminado
        const defaultPv = pvs.find(pv => pv.isDefault);
        if (defaultPv) {
          this.comprobanteForm.patchValue({ puntoVentaId: defaultPv.id });
        }
      }
    });
  }

  get detallesArray(): FormArray {
    return this.comprobanteForm.get('detalles') as FormArray;
  }

  agregarLinea(): void {
    const linea = this.fb.group({
      productoId: [null],
      descripcion: ['', Validators.required],
      cantidad: [1, [Validators.required, Validators.min(0.01)]],
      unidadMedida: ['UN', Validators.required],
      precioUnitario: [0, [Validators.required, Validators.min(0)]],
      descuentoPct: [0, [Validators.min(0), Validators.max(100)]],
      alicuotaIva: [21, Validators.required]
    });

    // Crear control de búsqueda para esta línea
    const searchControl = new FormControl('');
    this.productoSearchControls.push(searchControl);

    // Suscribir a cambios para recalcular
    linea.valueChanges.pipe(debounceTime(300)).subscribe(() => {
      // Trigger recalculation
      this.comprobanteForm.updateValueAndValidity();
    });

    this.detallesArray.push(linea);
  }

  eliminarLinea(index: number): void {
    if (this.detallesArray.length > 1) {
      this.detallesArray.removeAt(index);
      this.productoSearchControls.splice(index, 1);
    }
  }

  getProductoSearchControl(index: number): FormControl {
    return this.productoSearchControls[index] || new FormControl('');
  }

  onProductoSelected(producto: Producto, lineaIndex: number): void {
    const linea = this.detallesArray.at(lineaIndex);
    linea.patchValue({
      productoId: producto.id,
      descripcion: producto.descripcion,
      unidadMedida: producto.unidadMedida,
      precioUnitario: producto.precioUnitario,
      alicuotaIva: producto.alicuotaIva,
      descuentoPct: producto.descuentoPct || 0
    });

    // Actualizar el control de búsqueda
    this.productoSearchControls[lineaIndex].setValue(producto.descripcion);
  }

  onClienteSelected(cliente: Cliente): void {
    this.clienteSeleccionado.set(cliente);
    this.comprobanteForm.patchValue({ clienteId: cliente.id });
  }

  clearCliente(): void {
    this.clienteSeleccionado.set(null);
    this.clienteSearchControl.setValue('');
    this.comprobanteForm.patchValue({ clienteId: '' });
  }

  onCondicionIvaChange(): void {
    // Trigger recalculation when condición IVA changes
    this.comprobanteForm.updateValueAndValidity();
  }

  getLineaTotal(index: number): LineaTotales {
    const linea = this.detallesArray.at(index).value;
    return this.comprobanteService.calcularTotalesDetalle({
      cantidad: linea.cantidad || 0,
      precioUnitario: linea.precioUnitario || 0,
      descuentoPct: linea.descuentoPct || 0,
      alicuotaIva: linea.alicuotaIva || 0,
      discriminaIva: this.discriminaIvaCalculado()
    });
  }

  onSubmit(): void {
    this.errorMessages.set([]);

    // Validar
    const errors = this.validarFormulario();
    if (errors.length > 0) {
      this.errorMessages.set(errors);
      this.comprobanteForm.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.progressMessage.set('Validando datos...');

    const request = this.construirRequest();

    setTimeout(() => {
      this.progressMessage.set('Enviando a ARCA...');
    }, 500);

    this.comprobanteService.emitir(request).subscribe({
      next: (response) => {
        this.progressMessage.set('Generando PDF...');
        setTimeout(() => {
          this.submitting.set(false);
          this.snackBar.open(
            `Comprobante emitido: ${response.numeroFormateado} - CAE: ${response.cae}`,
            'Cerrar',
            { duration: 5000, panelClass: ['success-snackbar'] }
          );
          this.router.navigate(['/comprobantes', response.id]);
        }, 1000);
      },
      error: (error) => {
        this.submitting.set(false);
        const message = error.error?.error?.message || 
                       error.error?.message || 
                       'Error al emitir el comprobante';
        this.errorMessages.set([message]);
        this.snackBar.open(message, 'Cerrar', {
          duration: 5000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  private validarFormulario(): string[] {
    const errors: string[] = [];

    if (!this.comprobanteForm.get('puntoVentaId')?.value) {
      errors.push('Debe seleccionar un punto de venta');
    }

    if (!this.clienteSeleccionado() && !this.usarClienteOcasional()) {
      errors.push('Debe seleccionar un cliente');
    }

    if (this.usarClienteOcasional()) {
      const ocasional = this.comprobanteForm.get('clienteOcasional');
      if (!ocasional?.get('numeroDocumento')?.value) {
        errors.push('Cliente ocasional: Debe ingresar el número de documento');
      }
      if (!ocasional?.get('razonSocial')?.value) {
        errors.push('Cliente ocasional: Debe ingresar la razón social');
      }
    }

    if (this.detallesArray.length === 0) {
      errors.push('Debe agregar al menos una línea de detalle');
    }

    this.detallesArray.controls.forEach((linea, i) => {
      const val = linea.value;
      if (!val.descripcion) {
        errors.push(`Línea ${i + 1}: Debe ingresar una descripción`);
      }
      if (val.cantidad <= 0) {
        errors.push(`Línea ${i + 1}: La cantidad debe ser mayor a 0`);
      }
      if (val.precioUnitario < 0) {
        errors.push(`Línea ${i + 1}: El precio no puede ser negativo`);
      }
    });

    return errors;
  }

  private construirRequest(): any {
    const form = this.comprobanteForm.value;
    
    const request: any = {
      puntoVentaId: form.puntoVentaId,
      fecha: form.fecha.toISOString(),
      tipoCambio: form.tipoCambio || 1,
      observaciones: form.observaciones,
      detalles: form.detalles.map((d: any) => ({
        productoId: d.productoId,
        descripcion: d.descripcion,
        cantidad: d.cantidad,
        unidadMedida: d.unidadMedida,
        precioUnitario: d.precioUnitario,
        descuentoPct: d.descuentoPct,
        alicuotaIva: d.alicuotaIva
      }))
    };

    if (form.monedaId) {
      request.monedaId = form.monedaId;
    }

    if (this.clienteSeleccionado()) {
      request.clienteId = this.clienteSeleccionado()!.id;
    } else if (this.usarClienteOcasional()) {
      request.clienteOcasional = form.clienteOcasional;
    }

    return request;
  }

  displayCliente(cliente: Cliente | null): string {
    return cliente ? cliente.razonSocial : '';
  }

  displayProducto(producto: Producto | null): string {
    return producto ? producto.descripcion : '';
  }

  getTipoLabel(tipo: TipoComprobante): string {
    const labels: Record<TipoComprobante, string> = {
      'FA': 'Factura A',
      'FB': 'Factura B',
      'FC': 'Factura C',
      'NCA': 'Nota Crédito A',
      'NCB': 'Nota Crédito B',
      'NCC': 'Nota Crédito C',
      'NDA': 'Nota Débito A',
      'NDB': 'Nota Débito B',
      'NDC': 'Nota Débito C',
      'RX': 'Remito X'
    };
    return labels[tipo] || tipo;
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('es-AR', {
      style: 'currency',
      currency: 'ARS'
    }).format(amount);
  }
}
