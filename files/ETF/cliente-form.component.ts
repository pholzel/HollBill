// ============================================
// ARCHIVO: src/app/features/clientes/components/cliente-form/cliente-form.component.ts
// Formulario completo de Cliente (Crear/Editar)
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
import { ClienteService } from '../../services/cliente.service';
import { 
  TIPO_DOCUMENTO_LABELS, 
  CONDICION_IVA_LABELS,
  PROVINCIAS_ARGENTINA 
} from '../../models/cliente.model';

@Component({
  selector: 'app-cliente-form',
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
          <button mat-icon-button routerLink="/clientes" class="back-button">
            <mat-icon>arrow_back</mat-icon>
          </button>
          <div>
            <h1>{{ isEditMode() ? 'Editar Cliente' : 'Nuevo Cliente' }}</h1>
            <p class="subtitle">{{ isEditMode() ? 'Modifica los datos del cliente' : 'Completa los datos del cliente' }}</p>
          </div>
        </div>
      </div>

      <form [formGroup]="clienteForm" (ngSubmit)="onSubmit()">
        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>Datos Fiscales</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="form-grid">
              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Tipo de Documento</mat-label>
                <mat-select formControlName="tipoDocumento">
                  @for (tipo of tiposDocumento; track tipo.value) {
                    <mat-option [value]="tipo.value">{{ tipo.label }}</mat-option>
                  }
                </mat-select>
                <mat-icon matPrefix>badge</mat-icon>
                @if (clienteForm.get('tipoDocumento')?.hasError('required') && clienteForm.get('tipoDocumento')?.touched) {
                  <mat-error>El tipo de documento es requerido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Número de Documento</mat-label>
                <input matInput formControlName="numeroDocumento" 
                       [placeholder]="getDocumentoPlaceholder()"
                       (input)="formatDocumento($event)">
                <mat-icon matPrefix>tag</mat-icon>
                @if (clienteForm.get('numeroDocumento')?.hasError('required') && clienteForm.get('numeroDocumento')?.touched) {
                  <mat-error>El número de documento es requerido</mat-error>
                }
                @if (clienteForm.get('numeroDocumento')?.hasError('pattern')) {
                  <mat-error>Formato de documento inválido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-2">
                <mat-label>Razón Social *</mat-label>
                <input matInput formControlName="razonSocial" 
                       placeholder="Empresa S.R.L.">
                <mat-icon matPrefix>business</mat-icon>
                @if (clienteForm.get('razonSocial')?.hasError('required') && clienteForm.get('razonSocial')?.touched) {
                  <mat-error>La razón social es requerida</mat-error>
                }
                @if (clienteForm.get('razonSocial')?.hasError('minlength')) {
                  <mat-error>Mínimo 3 caracteres</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-2">
                <mat-label>Nombre Fantasía</mat-label>
                <input matInput formControlName="nombreFantasia" 
                       placeholder="Mi Empresa (opcional)">
                <mat-icon matPrefix>store</mat-icon>
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Condición IVA</mat-label>
                <mat-select formControlName="condicionIva">
                  @for (condicion of condicionesIva; track condicion.value) {
                    <mat-option [value]="condicion.value">{{ condicion.label }}</mat-option>
                  }
                </mat-select>
                <mat-icon matPrefix>receipt</mat-icon>
                @if (clienteForm.get('condicionIva')?.hasError('required') && clienteForm.get('condicionIva')?.touched) {
                  <mat-error>La condición IVA es requerida</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Descuento (%)</mat-label>
                <input matInput type="number" formControlName="descuentoPct" 
                       min="0" max="100" step="0.01" placeholder="0.00">
                <mat-icon matPrefix>percent</mat-icon>
                @if (clienteForm.get('descuentoPct')?.hasError('min')) {
                  <mat-error>El descuento no puede ser negativo</mat-error>
                }
                @if (clienteForm.get('descuentoPct')?.hasError('max')) {
                  <mat-error>El descuento no puede superar 100%</mat-error>
                }
              </mat-form-field>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>Domicilio</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="form-grid">
              <mat-form-field appearance="outline" class="col-2">
                <mat-label>Domicilio</mat-label>
                <input matInput formControlName="domicilio" 
                       placeholder="Calle 123, Piso 4, Depto B">
                <mat-icon matPrefix>home</mat-icon>
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Localidad</mat-label>
                <input matInput formControlName="localidad" 
                       placeholder="Ciudad">
                <mat-icon matPrefix>location_city</mat-icon>
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Provincia</mat-label>
                <mat-select formControlName="provincia">
                  <mat-option [value]="null">Seleccionar provincia</mat-option>
                  @for (prov of provincias; track prov) {
                    <mat-option [value]="prov">{{ prov }}</mat-option>
                  }
                </mat-select>
                <mat-icon matPrefix>map</mat-icon>
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Código Postal</mat-label>
                <input matInput formControlName="codigoPostal" 
                       placeholder="1234">
                <mat-icon matPrefix>markunread_mailbox</mat-icon>
              </mat-form-field>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="form-section">
          <mat-card-header>
            <mat-card-title>Datos de Contacto</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="form-grid">
              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Email</mat-label>
                <input matInput type="email" formControlName="email" 
                       placeholder="contacto@ejemplo.com">
                <mat-icon matPrefix>email</mat-icon>
                @if (clienteForm.get('email')?.hasError('email')) {
                  <mat-error>Email inválido</mat-error>
                }
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-1">
                <mat-label>Teléfono</mat-label>
                <input matInput formControlName="telefono" 
                       placeholder="+54 11 1234-5678">
                <mat-icon matPrefix>phone</mat-icon>
              </mat-form-field>

              <mat-form-field appearance="outline" class="col-2">
                <mat-label>Notas</mat-label>
                <textarea matInput formControlName="notas" rows="3"
                          placeholder="Observaciones adicionales..."></textarea>
                <mat-icon matPrefix>notes</mat-icon>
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
          <button mat-button type="button" routerLink="/clientes" [disabled]="loading()">
            Cancelar
          </button>
          <button mat-raised-button color="primary" type="submit" 
                  [disabled]="loading() || clienteForm.invalid">
            @if (loading()) {
              <mat-spinner diameter="20" class="button-spinner"></mat-spinner>
              <span>{{ isEditMode() ? 'Actualizando...' : 'Guardando...' }}</span>
            } @else {
              <mat-icon>{{ isEditMode() ? 'save' : 'add' }}</mat-icon>
              <span>{{ isEditMode() ? 'Actualizar Cliente' : 'Crear Cliente' }}</span>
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

    .back-button {
      margin-left: -8px;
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

    .form-grid {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 16px;
    }

    .col-1 {
      grid-column: span 1;
    }

    .col-2 {
      grid-column: span 2;
    }

    .error-card {
      margin-bottom: 24px;
      background: #ffebee;
    }

    .error-message {
      display: flex;
      align-items: center;
      gap: 8px;
      color: #f44336;
    }

    .form-actions {
      display: flex;
      justify-content: flex-end;
      gap: 12px;
      padding: 24px 0;
    }

    .form-actions button {
      min-width: 160px;
      height: 48px;
      font-size: 16px;
    }

    .button-spinner {
      display: inline-block;
      margin-right: 8px;
    }

    mat-card-header {
      margin-bottom: 20px;
    }

    mat-card-title {
      font-size: 18px;
      font-weight: 500;
      color: #333;
    }

    @media (max-width: 768px) {
      .form-grid {
        grid-template-columns: 1fr;
      }

      .col-1, .col-2 {
        grid-column: span 1;
      }

      .form-actions {
        flex-direction: column-reverse;
      }

      .form-actions button {
        width: 100%;
      }
    }
  `]
})
export class ClienteFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private clienteService = inject(ClienteService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private snackBar = inject(MatSnackBar);

  clienteForm: FormGroup;
  clienteId = signal<string | null>(null);
  isEditMode = computed(() => !!this.clienteId());
  loading = signal(false);
  errorMessage = signal('');

  tiposDocumento = Object.entries(TIPO_DOCUMENTO_LABELS).map(([value, label]) => ({ value, label }));
  condicionesIva = Object.entries(CONDICION_IVA_LABELS).map(([value, label]) => ({ value, label }));
  provincias = PROVINCIAS_ARGENTINA;

  constructor() {
    this.clienteForm = this.fb.group({
      tipoDocumento: ['CUIT', Validators.required],
      numeroDocumento: ['', [Validators.required, Validators.pattern(/^[\d-]+$/)]],
      razonSocial: ['', [Validators.required, Validators.minLength(3)]],
      nombreFantasia: [''],
      condicionIva: ['RI', Validators.required],
      domicilio: [''],
      localidad: [''],
      provincia: [null],
      codigoPostal: [''],
      email: ['', Validators.email],
      telefono: [''],
      descuentoPct: [0, [Validators.min(0), Validators.max(100)]],
      notas: ['']
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.clienteId.set(id);
      this.loadCliente(id);
    }
  }

  loadCliente(id: string): void {
    this.loading.set(true);
    this.clienteService.getById(id).subscribe({
      next: (cliente) => {
        this.clienteForm.patchValue({
          tipoDocumento: cliente.tipoDocumento,
          numeroDocumento: cliente.numeroDocumento,
          razonSocial: cliente.razonSocial,
          nombreFantasia: cliente.nombreFantasia,
          condicionIva: cliente.condicionIva,
          domicilio: cliente.domicilio,
          localidad: cliente.localidad,
          provincia: cliente.provincia,
          codigoPostal: cliente.codigoPostal,
          email: cliente.email,
          telefono: cliente.telefono,
          descuentoPct: cliente.descuentoPct || 0,
          notas: cliente.notas
        });
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);
        this.errorMessage.set('Error al cargar el cliente');
        this.snackBar.open('Error al cargar el cliente', 'Cerrar', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  formatDocumento(event: Event): void {
    const input = event.target as HTMLInputElement;
    const tipoDoc = this.clienteForm.get('tipoDocumento')?.value;
    let value = input.value.replace(/\D/g, '');
    
    if (tipoDoc === 'CUIT' || tipoDoc === 'CUIL') {
      if (value.length > 2 && value.length <= 10) {
        value = value.substring(0, 2) + '-' + value.substring(2);
      } else if (value.length > 10) {
        value = value.substring(0, 2) + '-' + value.substring(2, 10) + '-' + value.substring(10, 11);
      }
    }
    
    this.clienteForm.patchValue({ numeroDocumento: value }, { emitEvent: false });
  }

  getDocumentoPlaceholder(): string {
    const tipoDoc = this.clienteForm.get('tipoDocumento')?.value;
    switch (tipoDoc) {
      case 'CUIT':
      case 'CUIL':
        return '20-12345678-9';
      case 'DNI':
        return '12345678';
      case 'PASAPORTE':
        return 'ABC123456';
      default:
        return 'Número de documento';
    }
  }

  onSubmit(): void {
    if (this.clienteForm.invalid) {
      Object.keys(this.clienteForm.controls).forEach(key => {
        this.clienteForm.get(key)?.markAsTouched();
      });
      this.errorMessage.set('Por favor completa todos los campos requeridos correctamente');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    const formData = {
      ...this.clienteForm.value,
      descuentoPct: this.clienteForm.value.descuentoPct || 0
    };

    const request = this.isEditMode()
      ? this.clienteService.update(this.clienteId()!, formData)
      : this.clienteService.create(formData);

    request.subscribe({
      next: (cliente) => {
        this.loading.set(false);
        const message = this.isEditMode() 
          ? 'Cliente actualizado exitosamente'
          : 'Cliente creado exitosamente';
        
        this.snackBar.open(message, 'Cerrar', {
          duration: 3000,
          panelClass: ['success-snackbar']
        });

        this.router.navigate(['/clientes', cliente.id]);
      },
      error: (error) => {
        this.loading.set(false);
        const message = error.error?.error?.message || 
                       error.error?.message ||
                       'Error al guardar el cliente';
        this.errorMessage.set(message);

        this.snackBar.open(message, 'Cerrar', {
          duration: 5000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }
}
