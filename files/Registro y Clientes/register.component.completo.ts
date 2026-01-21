// ========== src/app/features/auth/components/register/register.component.ts ==========
import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatStepperModule } from '@angular/material/stepper';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AuthService } from '../../../../core/services/auth.service';
import { RegisterRequest } from '../../../../core/models/user.model';

@Component({
  selector: 'app-register',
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
    MatStepperModule,
    MatSelectModule,
    MatProgressSpinnerModule,
    MatSnackBarModule
  ],
  template: `
    <div class="register-container">
      <mat-card class="register-card">
        <mat-card-header>
          <div class="logo-container">
            <mat-icon class="logo-icon">receipt_long</mat-icon>
            <h1>HolBill</h1>
          </div>
          <p class="subtitle">Crear Nueva Cuenta</p>
        </mat-card-header>

        <mat-card-content>
          <mat-stepper [linear]="true" #stepper>
            <!-- Paso 1: Datos de Usuario -->
            <mat-step [stepControl]="userForm">
              <form [formGroup]="userForm">
                <ng-template matStepLabel>Datos de Usuario</ng-template>
                
                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Nombre Completo</mat-label>
                  <input matInput formControlName="nombre" placeholder="Juan Pérez">
                  <mat-icon matPrefix>person</mat-icon>
                  @if (userForm.get('nombre')?.hasError('required') && userForm.get('nombre')?.touched) {
                    <mat-error>El nombre es requerido</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Email</mat-label>
                  <input matInput type="email" formControlName="email" placeholder="usuario@ejemplo.com">
                  <mat-icon matPrefix>email</mat-icon>
                  @if (userForm.get('email')?.hasError('required') && userForm.get('email')?.touched) {
                    <mat-error>El email es requerido</mat-error>
                  }
                  @if (userForm.get('email')?.hasError('email')) {
                    <mat-error>Email inválido</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Contraseña</mat-label>
                  <input matInput [type]="hidePassword() ? 'password' : 'text'" 
                         formControlName="password">
                  <mat-icon matPrefix>lock</mat-icon>
                  <button mat-icon-button matSuffix type="button" 
                          (click)="hidePassword.set(!hidePassword())" tabindex="-1">
                    <mat-icon>{{hidePassword() ? 'visibility_off' : 'visibility'}}</mat-icon>
                  </button>
                  @if (userForm.get('password')?.hasError('required') && userForm.get('password')?.touched) {
                    <mat-error>La contraseña es requerida</mat-error>
                  }
                  @if (userForm.get('password')?.hasError('minlength')) {
                    <mat-error>Mínimo 6 caracteres</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Confirmar Contraseña</mat-label>
                  <input matInput [type]="hidePassword() ? 'password' : 'text'" 
                         formControlName="confirmPassword">
                  <mat-icon matPrefix>lock</mat-icon>
                  @if (userForm.hasError('passwordMismatch') && userForm.get('confirmPassword')?.touched) {
                    <mat-error>Las contraseñas no coinciden</mat-error>
                  }
                </mat-form-field>

                <div class="button-row">
                  <button mat-button routerLink="/auth/login">Cancelar</button>
                  <button mat-raised-button color="primary" matStepperNext 
                          [disabled]="userForm.invalid">
                    Siguiente
                    <mat-icon>arrow_forward</mat-icon>
                  </button>
                </div>
              </form>
            </mat-step>

            <!-- Paso 2: Datos Fiscales -->
            <mat-step [stepControl]="tenantForm">
              <form [formGroup]="tenantForm">
                <ng-template matStepLabel>Datos de la Empresa</ng-template>
                
                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>CUIT</mat-label>
                  <input matInput formControlName="cuit" placeholder="20-12345678-9"
                         (input)="formatCuit($event)">
                  <mat-icon matPrefix>badge</mat-icon>
                  @if (tenantForm.get('cuit')?.hasError('required') && tenantForm.get('cuit')?.touched) {
                    <mat-error>El CUIT es requerido</mat-error>
                  }
                  @if (tenantForm.get('cuit')?.hasError('pattern')) {
                    <mat-error>CUIT inválido (formato: 20-12345678-9)</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Razón Social</mat-label>
                  <input matInput formControlName="razonSocial" placeholder="Mi Empresa S.A.">
                  <mat-icon matPrefix>business</mat-icon>
                  @if (tenantForm.get('razonSocial')?.hasError('required') && tenantForm.get('razonSocial')?.touched) {
                    <mat-error>La razón social es requerida</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Nombre Fantasía (Opcional)</mat-label>
                  <input matInput formControlName="nombreFantasia" placeholder="Mi Empresa">
                  <mat-icon matPrefix>store</mat-icon>
                </mat-form-field>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Condición IVA</mat-label>
                  <mat-select formControlName="condicionIva">
                    <mat-option value="RESPONSABLE_INSCRIPTO">Responsable Inscripto</mat-option>
                    <mat-option value="MONOTRIBUTO">Monotributo</mat-option>
                    <mat-option value="EXENTO">Exento</mat-option>
                    <mat-option value="NO_RESPONSABLE">No Responsable</mat-option>
                    <mat-option value="CONSUMIDOR_FINAL">Consumidor Final</mat-option>
                  </mat-select>
                  <mat-icon matPrefix>account_balance</mat-icon>
                  @if (tenantForm.get('condicionIva')?.hasError('required') && tenantForm.get('condicionIva')?.touched) {
                    <mat-error>La condición IVA es requerida</mat-error>
                  }
                </mat-form-field>

                <div class="button-row">
                  <button mat-button matStepperPrevious>
                    <mat-icon>arrow_back</mat-icon>
                    Anterior
                  </button>
                  <button mat-raised-button color="primary" matStepperNext 
                          [disabled]="tenantForm.invalid">
                    Siguiente
                    <mat-icon>arrow_forward</mat-icon>
                  </button>
                </div>
              </form>
            </mat-step>

            <!-- Paso 3: Domicilio -->
            <mat-step [stepControl]="addressForm">
              <form [formGroup]="addressForm">
                <ng-template matStepLabel>Domicilio Fiscal</ng-template>
                
                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Domicilio</mat-label>
                  <input matInput formControlName="domicilio" placeholder="Av. Corrientes 1234">
                  <mat-icon matPrefix>home</mat-icon>
                  @if (addressForm.get('domicilio')?.hasError('required') && addressForm.get('domicilio')?.touched) {
                    <mat-error>El domicilio es requerido</mat-error>
                  }
                </mat-form-field>

                <div class="two-columns">
                  <mat-form-field appearance="outline">
                    <mat-label>Localidad</mat-label>
                    <input matInput formControlName="localidad" placeholder="Buenos Aires">
                    <mat-icon matPrefix>location_city</mat-icon>
                    @if (addressForm.get('localidad')?.hasError('required') && addressForm.get('localidad')?.touched) {
                      <mat-error>Requerido</mat-error>
                    }
                  </mat-form-field>

                  <mat-form-field appearance="outline">
                    <mat-label>Provincia</mat-label>
                    <mat-select formControlName="provincia">
                      @for (prov of provincias; track prov) {
                        <mat-option [value]="prov">{{ prov }}</mat-option>
                      }
                    </mat-select>
                    <mat-icon matPrefix>map</mat-icon>
                    @if (addressForm.get('provincia')?.hasError('required') && addressForm.get('provincia')?.touched) {
                      <mat-error>Requerido</mat-error>
                    }
                  </mat-form-field>
                </div>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Código Postal</mat-label>
                  <input matInput formControlName="codigoPostal" placeholder="C1043">
                  <mat-icon matPrefix>markunread_mailbox</mat-icon>
                  @if (addressForm.get('codigoPostal')?.hasError('required') && addressForm.get('codigoPostal')?.touched) {
                    <mat-error>El código postal es requerido</mat-error>
                  }
                </mat-form-field>

                <div class="button-row">
                  <button mat-button matStepperPrevious>
                    <mat-icon>arrow_back</mat-icon>
                    Anterior
                  </button>
                  <button mat-raised-button color="primary" matStepperNext 
                          [disabled]="addressForm.invalid">
                    Siguiente
                    <mat-icon>arrow_forward</mat-icon>
                  </button>
                </div>
              </form>
            </mat-step>

            <!-- Paso 4: Contacto y Confirmación -->
            <mat-step>
              <form [formGroup]="contactForm">
                <ng-template matStepLabel>Contacto</ng-template>
                
                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Email de Contacto</mat-label>
                  <input matInput type="email" formControlName="email" placeholder="contacto@empresa.com">
                  <mat-icon matPrefix>email</mat-icon>
                  @if (contactForm.get('email')?.hasError('required') && contactForm.get('email')?.touched) {
                    <mat-error>El email es requerido</mat-error>
                  }
                  @if (contactForm.get('email')?.hasError('email')) {
                    <mat-error>Email inválido</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Teléfono</mat-label>
                  <input matInput formControlName="telefono" placeholder="+54 11 1234-5678">
                  <mat-icon matPrefix>phone</mat-icon>
                  @if (contactForm.get('telefono')?.hasError('required') && contactForm.get('telefono')?.touched) {
                    <mat-error>El teléfono es requerido</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline" class="full-width">
                  <mat-label>Fecha Inicio Actividades</mat-label>
                  <input matInput type="date" formControlName="fechaInicioActividades">
                  <mat-icon matPrefix>event</mat-icon>
                  @if (contactForm.get('fechaInicioActividades')?.hasError('required') && contactForm.get('fechaInicioActividades')?.touched) {
                    <mat-error>La fecha es requerida</mat-error>
                  }
                </mat-form-field>

                @if (errorMessage()) {
                  <div class="error-message">
                    <mat-icon>error_outline</mat-icon>
                    <span>{{ errorMessage() }}</span>
                  </div>
                }

                @if (successMessage()) {
                  <div class="success-message">
                    <mat-icon>check_circle</mat-icon>
                    <span>{{ successMessage() }}</span>
                  </div>
                }

                <div class="button-row">
                  <button mat-button matStepperPrevious [disabled]="loading()">
                    <mat-icon>arrow_back</mat-icon>
                    Anterior
                  </button>
                  <button mat-raised-button color="primary" (click)="onSubmit()" 
                          [disabled]="loading() || !isFormValid()">
                    @if (loading()) {
                      <mat-spinner diameter="20" class="button-spinner"></mat-spinner>
                      <span>Registrando...</span>
                    } @else {
                      <span>Crear Cuenta</span>
                    }
                  </button>
                </div>
              </form>
            </mat-step>
          </mat-stepper>

          <div class="login-link">
            <p>¿Ya tienes cuenta? <a routerLink="/auth/login">Inicia sesión aquí</a></p>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .register-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 100vh;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      padding: 20px;
    }

    .register-card {
      width: 700px;
      max-width: 100%;
    }

    .logo-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      width: 100%;
      margin-bottom: 8px;
    }

    .logo-icon {
      font-size: 48px;
      width: 48px;
      height: 48px;
      color: #673ab7;
    }

    .logo-container h1 {
      margin: 8px 0 0;
      font-size: 32px;
      font-weight: 700;
      color: #333;
    }

    .subtitle {
      text-align: center;
      color: #666;
      margin: 0;
      font-size: 14px;
    }

    .full-width {
      width: 100%;
      margin-bottom: 16px;
    }

    .two-columns {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 16px;
      margin-bottom: 16px;
    }

    .button-row {
      display: flex;
      justify-content: space-between;
      margin-top: 24px;
      gap: 12px;
    }

    .button-spinner {
      display: inline-block;
      margin-right: 8px;
    }

    .error-message {
      display: flex;
      align-items: center;
      gap: 8px;
      color: #f44336;
      margin-bottom: 16px;
      padding: 12px;
      background: #ffebee;
      border-radius: 4px;
      font-size: 14px;
    }

    .error-message mat-icon {
      font-size: 20px;
      width: 20px;
      height: 20px;
    }

    .success-message {
      display: flex;
      align-items: center;
      gap: 8px;
      color: #4caf50;
      margin-bottom: 16px;
      padding: 12px;
      background: #e8f5e9;
      border-radius: 4px;
      font-size: 14px;
    }

    .success-message mat-icon {
      font-size: 20px;
      width: 20px;
      height: 20px;
    }

    .login-link {
      text-align: center;
      margin-top: 24px;
      padding-top: 16px;
      border-top: 1px solid #e0e0e0;
    }

    .login-link p {
      margin: 0;
      color: #666;
      font-size: 14px;
    }

    .login-link a {
      color: #673ab7;
      text-decoration: none;
      font-weight: 500;
    }

    .login-link a:hover {
      text-decoration: underline;
    }

    mat-card-header {
      display: block;
      padding: 24px 24px 16px;
    }

    mat-card-content {
      padding: 0 24px 24px;
    }

    ::ng-deep .mat-stepper-horizontal {
      margin-top: 16px;
    }

    @media (max-width: 600px) {
      .two-columns {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class RegisterComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  loading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');
  hidePassword = signal(true);

  userForm: FormGroup;
  tenantForm: FormGroup;
  addressForm: FormGroup;
  contactForm: FormGroup;

  provincias = [
    'Buenos Aires', 'CABA', 'Catamarca', 'Chaco', 'Chubut', 'Córdoba',
    'Corrientes', 'Entre Ríos', 'Formosa', 'Jujuy', 'La Pampa', 'La Rioja',
    'Mendoza', 'Misiones', 'Neuquén', 'Río Negro', 'Salta', 'San Juan',
    'San Luis', 'Santa Cruz', 'Santa Fe', 'Santiago del Estero',
    'Tierra del Fuego', 'Tucumán'
  ];

  constructor() {
    this.userForm = this.fb.group({
      nombre: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', Validators.required]
    }, { validators: this.passwordMatchValidator });

    this.tenantForm = this.fb.group({
      cuit: ['', [Validators.required, Validators.pattern(/^\d{2}-\d{8}-\d{1}$/)]],
      razonSocial: ['', Validators.required],
      nombreFantasia: [''],
      condicionIva: ['', Validators.required]
    });

    this.addressForm = this.fb.group({
      domicilio: ['', Validators.required],
      localidad: ['', Validators.required],
      provincia: ['', Validators.required],
      codigoPostal: ['', Validators.required]
    });

    this.contactForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      telefono: ['', Validators.required],
      fechaInicioActividades: ['', Validators.required]
    });
  }

  passwordMatchValidator(group: FormGroup) {
    const password = group.get('password')?.value;
    const confirmPassword = group.get('confirmPassword')?.value;
    return password === confirmPassword ? null : { passwordMismatch: true };
  }

  formatCuit(event: any) {
    let value = event.target.value.replace(/\D/g, '');
    if (value.length > 11) {
      value = value.substring(0, 11);
    }
    if (value.length >= 2) {
      value = value.substring(0, 2) + '-' + value.substring(2);
    }
    if (value.length >= 12) {
      value = value.substring(0, 11) + '-' + value.substring(11);
    }
    event.target.value = value;
    this.tenantForm.patchValue({ cuit: value }, { emitEvent: false });
  }

  isFormValid(): boolean {
    return this.userForm.valid && 
           this.tenantForm.valid && 
           this.addressForm.valid && 
           this.contactForm.valid;
  }

  onSubmit(): void {
    if (!this.isFormValid()) {
      this.errorMessage.set('Por favor completa todos los campos requeridos');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    const registerData: RegisterRequest = {
      nombre: this.userForm.value.nombre,
      email: this.userForm.value.email,
      password: this.userForm.value.password,
      tenant: {
        cuit: this.tenantForm.value.cuit,
        razonSocial: this.tenantForm.value.razonSocial,
        nombreFantasia: this.tenantForm.value.nombreFantasia,
        condicionIva: this.tenantForm.value.condicionIva,
        domicilio: this.addressForm.value.domicilio,
        localidad: this.addressForm.value.localidad,
        provincia: this.addressForm.value.provincia,
        codigoPostal: this.addressForm.value.codigoPostal,
        email: this.contactForm.value.email,
        telefono: this.contactForm.value.telefono,
        fechaInicioActividades: this.contactForm.value.fechaInicioActividades
      }
    };

    this.authService.register(registerData).subscribe({
      next: (response) => {
        this.loading.set(false);
        this.successMessage.set('¡Cuenta creada exitosamente! Redirigiendo al login...');
        
        this.snackBar.open('¡Registro exitoso! Inicia sesión con tu cuenta', 'Cerrar', {
          duration: 5000,
          horizontalPosition: 'end',
          verticalPosition: 'top',
          panelClass: ['success-snackbar']
        });

        setTimeout(() => {
          this.router.navigate(['/auth/login']);
        }, 2000);
      },
      error: (error) => {
        this.loading.set(false);
        const message = error.error?.error?.message || 
                       error.error?.message ||
                       'Error al crear la cuenta. Por favor intenta nuevamente.';
        this.errorMessage.set(message);

        this.snackBar.open(message, 'Cerrar', {
          duration: 5000,
          horizontalPosition: 'end',
          verticalPosition: 'top',
          panelClass: ['error-snackbar']
        });
      }
    });
  }
}
