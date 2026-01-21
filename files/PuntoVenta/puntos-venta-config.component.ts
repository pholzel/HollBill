// ============================================
// ARCHIVO: src/app/features/puntos-venta/components/puntos-venta-config/puntos-venta-config.component.ts
// Componente de configuración de Puntos de Venta
// ============================================

import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { PuntoVentaService } from '../../services/punto-venta.service';
import { PuntoVenta, PLAN_LIMITS } from '../../models/punto-venta.model';

@Component({
  selector: 'app-puntos-venta-config',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatExpansionModule,
    MatDividerModule,
    MatTooltipModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <div class="header-title">
          <h1>Puntos de Venta</h1>
          <p class="subtitle">Configura los puntos de venta para emitir comprobantes</p>
        </div>
      </div>

      @if (loading()) {
        <div class="loading-container">
          <mat-spinner diameter="50"></mat-spinner>
          <p>Cargando configuración...</p>
        </div>
      } @else {
        
        <!-- Información del Plan -->
        <mat-card class="plan-info-card">
          <mat-card-content>
            <div class="plan-info">
              <div class="plan-icon">
                <mat-icon>info</mat-icon>
              </div>
              <div class="plan-details">
                <h3>{{ PLAN_LIMITS.FREE.name }}</h3>
                <p>Puedes tener hasta <strong>{{ PLAN_LIMITS.FREE.maxPuntosVenta }}</strong> punto de venta.</p>
                @if (canAddMore()) {
                  <p class="upgrade-hint">
                    <mat-icon>upgrade</mat-icon>
                    Actualiza a un plan pago para agregar más puntos de venta.
                  </p>
                }
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Lista de Puntos de Venta Existentes -->
        @if (puntosVenta().length > 0) {
          <mat-card>
            <mat-card-header>
              <mat-card-title>
                <mat-icon>store</mat-icon>
                Puntos de Venta Configurados
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div class="puntos-venta-list">
                @for (pv of puntosVenta(); track pv.id) {
                  <div class="punto-venta-item">
                    <div class="pv-header">
                      <div class="pv-numero">
                        <mat-icon>tag</mat-icon>
                        <span class="numero">{{ formatNumero(pv.numero) }}</span>
                      </div>
                      <div class="pv-badges">
                        @if (pv.isDefault) {
                          <mat-chip class="badge-default">
                            <mat-icon>star</mat-icon>
                            Predeterminado
                          </mat-chip>
                        }
                        <mat-chip [class]="pv.isActive ? 'badge-active' : 'badge-inactive'">
                          <mat-icon>{{ pv.isActive ? 'check_circle' : 'cancel' }}</mat-icon>
                          {{ pv.isActive ? 'Activo' : 'Inactivo' }}
                        </mat-chip>
                      </div>
                    </div>
                    
                    <div class="pv-details">
                      @if (pv.nombre) {
                        <div class="detail-item">
                          <mat-icon>label</mat-icon>
                          <span class="label">Nombre:</span>
                          <span class="value">{{ pv.nombre }}</span>
                        </div>
                      }
                      @if (pv.domicilio) {
                        <div class="detail-item">
                          <mat-icon>location_on</mat-icon>
                          <span class="label">Domicilio:</span>
                          <span class="value">{{ pv.domicilio }}</span>
                        </div>
                      }
                    </div>
                  </div>
                } @empty {
                  <div class="empty-state">
                    <mat-icon>info</mat-icon>
                    <p>No hay puntos de venta configurados</p>
                  </div>
                }
              </div>
            </mat-card-content>
          </mat-card>
        }

        <!-- Formulario para Nuevo Punto de Venta -->
        @if (canAddMore()) {
          <mat-card>
            <mat-card-header>
              <mat-card-title>
                <mat-icon>add_business</mat-icon>
                Agregar Punto de Venta
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <form [formGroup]="puntoVentaForm" (ngSubmit)="onSubmit()">
                <div class="form-grid">
                  <mat-form-field appearance="outline" class="col-1">
                    <mat-label>Número de Punto de Venta *</mat-label>
                    <input matInput type="number" formControlName="numero" 
                           min="1" max="99999" placeholder="1">
                    <mat-icon matPrefix>tag</mat-icon>
                    <mat-hint>Número entre 1 y 99999</mat-hint>
                    @if (puntoVentaForm.get('numero')?.hasError('required') && puntoVentaForm.get('numero')?.touched) {
                      <mat-error>El número es requerido</mat-error>
                    }
                    @if (puntoVentaForm.get('numero')?.hasError('min')) {
                      <mat-error>El número debe ser mayor a 0</mat-error>
                    }
                    @if (puntoVentaForm.get('numero')?.hasError('max')) {
                      <mat-error>El número debe ser menor a 100000</mat-error>
                    }
                  </mat-form-field>

                  <mat-form-field appearance="outline" class="col-1">
                    <mat-label>Nombre</mat-label>
                    <input matInput formControlName="nombre" 
                           placeholder="Ej: Sucursal Centro">
                    <mat-icon matPrefix>label</mat-icon>
                    <mat-hint>Nombre descriptivo (opcional)</mat-hint>
                  </mat-form-field>

                  <mat-form-field appearance="outline" class="col-2">
                    <mat-label>Domicilio</mat-label>
                    <input matInput formControlName="domicilio" 
                           placeholder="Ej: Av. Corrientes 1234, CABA">
                    <mat-icon matPrefix>location_on</mat-icon>
                    <mat-hint>Dirección del punto de venta (opcional)</mat-hint>
                  </mat-form-field>
                </div>

                @if (errorMessage()) {
                  <div class="error-message">
                    <mat-icon>error_outline</mat-icon>
                    <span>{{ errorMessage() }}</span>
                  </div>
                }

                <div class="form-actions">
                  <button mat-button type="button" (click)="resetForm()" 
                          [disabled]="submitting()">
                    Limpiar
                  </button>
                  <button mat-raised-button color="primary" type="submit" 
                          [disabled]="submitting() || puntoVentaForm.invalid">
                    @if (submitting()) {
                      <mat-spinner diameter="20" class="button-spinner"></mat-spinner>
                      <span>Creando...</span>
                    } @else {
                      <mat-icon>add</mat-icon>
                      <span>Crear Punto de Venta</span>
                    }
                  </button>
                </div>
              </form>
            </mat-card-content>
          </mat-card>
        } @else {
          <mat-card class="limit-reached-card">
            <mat-card-content>
              <div class="limit-reached">
                <mat-icon>block</mat-icon>
                <h3>Límite Alcanzado</h3>
                <p>Has alcanzado el límite de puntos de venta para tu plan actual.</p>
                <button mat-raised-button color="accent">
                  <mat-icon>upgrade</mat-icon>
                  Actualizar Plan
                </button>
              </div>
            </mat-card-content>
          </mat-card>
        }

        <!-- Información Adicional -->
        <mat-card class="info-card">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>help_outline</mat-icon>
              Información Importante
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <ul class="info-list">
              <li>
                <mat-icon>check_circle</mat-icon>
                <span>El punto de venta debe estar habilitado en ARCA para emitir comprobantes electrónicos.</span>
              </li>
              <li>
                <mat-icon>check_circle</mat-icon>
                <span>El número debe coincidir con el autorizado por ARCA.</span>
              </li>
              <li>
                <mat-icon>check_circle</mat-icon>
                <span>Solo puede haber un punto de venta predeterminado.</span>
              </li>
              <li>
                <mat-icon>check_circle</mat-icon>
                <span>En el plan gratuito estás limitado a 1 punto de venta.</span>
              </li>
            </ul>
          </mat-card-content>
        </mat-card>
      }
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

    mat-card {
      margin-bottom: 24px;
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

    /* Plan Info */
    .plan-info-card {
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
    }

    .plan-info {
      display: flex;
      align-items: center;
      gap: 20px;
    }

    .plan-icon {
      font-size: 48px;
      width: 48px;
      height: 48px;
      display: flex;
      align-items: center;
      justify-content: center;
      background: rgba(255,255,255,0.2);
      border-radius: 50%;
    }

    .plan-icon mat-icon {
      font-size: 32px;
      width: 32px;
      height: 32px;
    }

    .plan-details h3 {
      margin: 0 0 8px;
      font-size: 20px;
      font-weight: 500;
    }

    .plan-details p {
      margin: 0;
      opacity: 0.95;
    }

    .upgrade-hint {
      display: flex;
      align-items: center;
      gap: 8px;
      margin-top: 8px !important;
      font-size: 14px;
    }

    .upgrade-hint mat-icon {
      font-size: 18px;
      width: 18px;
      height: 18px;
    }

    /* Lista de Puntos de Venta */
    .puntos-venta-list {
      display: flex;
      flex-direction: column;
      gap: 16px;
    }

    .punto-venta-item {
      border: 1px solid #e0e0e0;
      border-radius: 8px;
      padding: 16px;
      transition: all 0.2s;
    }

    .punto-venta-item:hover {
      box-shadow: 0 2px 8px rgba(0,0,0,0.1);
    }

    .pv-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 12px;
    }

    .pv-numero {
      display: flex;
      align-items: center;
      gap: 8px;
    }

    .pv-numero mat-icon {
      color: #666;
    }

    .numero {
      font-size: 20px;
      font-weight: 700;
      font-family: monospace;
      color: #333;
    }

    .pv-badges {
      display: flex;
      gap: 8px;
    }

    .badge-default {
      background: #fff3e0;
      color: #f57c00;
    }

    .badge-active {
      background: #e8f5e9;
      color: #2e7d32;
    }

    .badge-inactive {
      background: #ffebee;
      color: #c62828;
    }

    .pv-details {
      display: flex;
      flex-direction: column;
      gap: 8px;
    }

    .detail-item {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 14px;
    }

    .detail-item mat-icon {
      font-size: 18px;
      width: 18px;
      height: 18px;
      color: #999;
    }

    .detail-item .label {
      color: #666;
      font-weight: 500;
    }

    .detail-item .value {
      color: #333;
    }

    .empty-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      padding: 40px;
      text-align: center;
      color: #999;
    }

    .empty-state mat-icon {
      font-size: 48px;
      width: 48px;
      height: 48px;
      margin-bottom: 16px;
    }

    /* Formulario */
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

    .error-message {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 12px;
      background: #ffebee;
      color: #c62828;
      border-radius: 4px;
      margin-bottom: 16px;
    }

    .error-message mat-icon {
      color: #c62828;
    }

    .form-actions {
      display: flex;
      justify-content: flex-end;
      gap: 16px;
      margin-top: 16px;
    }

    .form-actions button {
      min-width: 120px;
    }

    .button-spinner {
      display: inline-block;
      margin-right: 8px;
    }

    /* Límite Alcanzado */
    .limit-reached-card {
      background: #fff3e0;
    }

    .limit-reached {
      display: flex;
      flex-direction: column;
      align-items: center;
      text-align: center;
      padding: 20px;
    }

    .limit-reached mat-icon {
      font-size: 64px;
      width: 64px;
      height: 64px;
      color: #f57c00;
      margin-bottom: 16px;
    }

    .limit-reached h3 {
      margin: 0 0 8px;
      font-size: 20px;
      color: #333;
    }

    .limit-reached p {
      margin: 0 0 24px;
      color: #666;
    }

    /* Info Card */
    .info-card {
      background: #e3f2fd;
    }

    .info-list {
      list-style: none;
      padding: 0;
      margin: 0;
    }

    .info-list li {
      display: flex;
      align-items: flex-start;
      gap: 12px;
      margin-bottom: 12px;
      color: #1976d2;
    }

    .info-list li:last-child {
      margin-bottom: 0;
    }

    .info-list mat-icon {
      flex-shrink: 0;
      margin-top: 2px;
    }

    @media (max-width: 768px) {
      .form-grid {
        grid-template-columns: 1fr;
      }

      .col-1, .col-2 {
        grid-column: span 1;
      }

      .pv-header {
        flex-direction: column;
        align-items: flex-start;
        gap: 12px;
      }
    }
  `]
})
export class PuntosVentaConfigComponent implements OnInit {
  private fb = inject(FormBuilder);
  private puntoVentaService = inject(PuntoVentaService);
  private snackBar = inject(MatSnackBar);

  puntosVenta = signal<PuntoVenta[]>([]);
  loading = signal(false);
  submitting = signal(false);
  errorMessage = signal('');

  puntoVentaForm: FormGroup;
  PLAN_LIMITS = PLAN_LIMITS;

  canAddMore = computed(() => {
    return this.puntosVenta().length < PLAN_LIMITS.FREE.maxPuntosVenta;
  });

  constructor() {
    this.puntoVentaForm = this.fb.group({
      numero: [1, [Validators.required, Validators.min(1), Validators.max(99999)]],
      nombre: [''],
      domicilio: ['']
    });
  }

  ngOnInit(): void {
    this.loadPuntosVenta();
  }

  loadPuntosVenta(): void {
    this.loading.set(true);
    this.puntoVentaService.getAll().subscribe({
      next: (puntosVenta) => {
        this.puntosVenta.set(puntosVenta);
        this.loading.set(false);
        
        // Si ya hay un punto de venta, sugerir el siguiente número
        if (puntosVenta.length > 0) {
          const maxNumero = Math.max(...puntosVenta.map(pv => pv.numero));
          this.puntoVentaForm.patchValue({ numero: maxNumero + 1 });
        }
      },
      error: (error) => {
        this.loading.set(false);
        this.snackBar.open('Error al cargar puntos de venta', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onSubmit(): void {
    if (this.puntoVentaForm.invalid) {
      Object.keys(this.puntoVentaForm.controls).forEach(key => {
        this.puntoVentaForm.get(key)?.markAsTouched();
      });
      this.errorMessage.set('Por favor completa los campos requeridos correctamente');
      return;
    }

    if (!this.canAddMore()) {
      this.errorMessage.set('Has alcanzado el límite de puntos de venta para tu plan');
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set('');

    const formData = {
      ...this.puntoVentaForm.value,
      isDefault: this.puntosVenta().length === 0 // Primer punto es predeterminado
    };

    this.puntoVentaService.create(formData).subscribe({
      next: (nuevoPv) => {
        this.submitting.set(false);
        this.snackBar.open('Punto de venta creado exitosamente', 'Cerrar', {
          duration: 3000,
          panelClass: ['success-snackbar']
        });
        this.loadPuntosVenta();
        this.resetForm();
      },
      error: (error) => {
        this.submitting.set(false);
        const message = error.error?.error?.message || 
                       error.error?.message ||
                       'Error al crear el punto de venta';
        this.errorMessage.set(message);

        this.snackBar.open(message, 'Cerrar', {
          duration: 5000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  resetForm(): void {
    this.puntoVentaForm.reset({
      numero: this.puntosVenta().length + 1,
      nombre: '',
      domicilio: ''
    });
    this.errorMessage.set('');
  }

  formatNumero(numero: number): string {
    return numero.toString().padStart(4, '0');
  }
}
