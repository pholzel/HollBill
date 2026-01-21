# ============================================
# SCRIPT: scripts/generar-features.ps1
# Genera todos los módulos funcionales (features)
# ============================================

Write-Host "-> Generando módulos funcionales..." -ForegroundColor Cyan

# ============================================
# AUTH MODULE
# ============================================

# auth.routes.ts
$authRoutes = @'
import { Routes } from '@angular/router';

export const AUTH_ROUTES: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./components/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () => import('./components/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'forgot-password',
    loadComponent: () => import('./components/forgot-password/forgot-password.component').then(m => m.ForgotPasswordComponent)
  },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  }
];
'@
Set-Content -Path "src/app/features/auth/auth.routes.ts" -Value $authRoutes

# login.component.ts
$loginComponent = @'
import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule
  ],
  template: `
    <div class="login-container">
      <mat-card class="login-card">
        <mat-card-header>
          <mat-card-title>HolBill</mat-card-title>
          <mat-card-subtitle>Iniciar Sesión</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <form [formGroup]="loginForm" (ngSubmit)="onSubmit()">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Email</mat-label>
              <input matInput type="email" formControlName="email" autocomplete="email">
              <mat-icon matPrefix>email</mat-icon>
              <mat-error *ngIf="loginForm.get('email')?.hasError('required')">El email es requerido</mat-error>
              <mat-error *ngIf="loginForm.get('email')?.hasError('email')">Email inválido</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Contraseña</mat-label>
              <input matInput [type]="hidePassword() ? 'password' : 'text'" 
                     formControlName="password" autocomplete="current-password">
              <mat-icon matPrefix>lock</mat-icon>
              <button mat-icon-button matSuffix type="button" 
                      (click)="hidePassword.set(!hidePassword())">
                <mat-icon>{{hidePassword() ? 'visibility_off' : 'visibility'}}</mat-icon>
              </button>
              <mat-error *ngIf="loginForm.get('password')?.hasError('required')">La contraseña es requerida</mat-error>
            </mat-form-field>

            <div *ngIf="errorMessage()" class="error-message">{{ errorMessage() }}</div>

            <button mat-raised-button color="primary" type="submit" 
                    class="full-width" [disabled]="loading() || loginForm.invalid">
              {{ loading() ? 'Iniciando sesión...' : 'Iniciar Sesión' }}
            </button>
          </form>

          <div class="login-links">
            <a routerLink="/auth/forgot-password">¿Olvidaste tu contraseña?</a>
            <a routerLink="/auth/register">Crear cuenta</a>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .login-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 100vh;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    }

    .login-card {
      width: 400px;
      max-width: 90%;
    }

    .full-width {
      width: 100%;
      margin-bottom: 16px;
    }

    .error-message {
      color: #f44336;
      margin-bottom: 16px;
      padding: 8px;
      background: #ffebee;
      border-radius: 4px;
    }

    .login-links {
      display: flex;
      justify-content: space-between;
      margin-top: 16px;
    }
  `]
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  loginForm: FormGroup;
  loading = signal(false);
  errorMessage = signal('');
  hidePassword = signal(true);

  constructor() {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.loading.set(true);
      this.errorMessage.set('');

      this.authService.login(this.loginForm.value).subscribe({
        next: () => {
          this.router.navigate(['/dashboard']);
        },
        error: (error) => {
          this.loading.set(false);
          this.errorMessage.set(error.error?.error?.message || 'Error al iniciar sesión');
        }
      });
    }
  }
}
'@
Set-Content -Path "src/app/features/auth/components/login/login.component.ts" -Value $loginComponent

# register.component.ts (versión simplificada)
$registerComponent = @'
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, RouterModule, MatCardModule],
  template: `
    <div class="register-container">
      <mat-card>
        <mat-card-header>
          <mat-card-title>Registro</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <p>Formulario de registro (pendiente de implementación)</p>
          <a routerLink="/auth/login">Volver al login</a>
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
    }
  `]
})
export class RegisterComponent {}
'@
Set-Content -Path "src/app/features/auth/components/register/register.component.ts" -Value $registerComponent

Write-Host "OK: Módulos funcionales generados" -ForegroundColor Green

# ============================================
# SCRIPT: scripts/generar-features.ps1
# Genera todos los módulos funcionales (features)
# ============================================

Write-Host "-> Generando módulos funcionales..." -ForegroundColor Cyan

# ============================================
# AUTH MODULE
# ============================================

# forgot-password.component.ts (versión simplificada)
$forgotPasswordComponent = @'
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, RouterModule, MatCardModule],
  template: `
    <div class="forgot-password-container">
      <mat-card>
        <mat-card-header>
          <mat-card-title>Recuperar Contraseña</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <p>Formulario de recuperación (pendiente de implementación)</p>
          <a routerLink="/auth/login">Volver al login</a>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .forgot-password-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 100vh;
    }
  `]
})
export class ForgotPasswordComponent {}
'@
Set-Content -Path "src/app/features/auth/components/forgot-password/forgot-password.component.ts" -Value $forgotPasswordComponent

# ============================================
# DASHBOARD MODULE
# ============================================

$dashboardRoutes = @'
import { Routes } from '@angular/router';

export const DASHBOARD_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/dashboard.component').then(m => m.DashboardComponent)
  }
];
'@
Set-Content -Path "src/app/features/dashboard/dashboard.routes.ts" -Value $dashboardRoutes

$dashboardComponent = @'
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule],
  template: `
    <div class="dashboard-container">
      <h1>Dashboard</h1>
      <div class="dashboard-grid">
        <mat-card>
          <mat-card-header>
            <mat-card-title>Resumen</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <p>Bienvenido a HolBill</p>
          </mat-card-content>
        </mat-card>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-container {
      padding: 20px;
    }

    .dashboard-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
      gap: 20px;
      margin-top: 20px;
    }
  `]
})
export class DashboardComponent {}
'@
Set-Content -Path "src/app/features/dashboard/components/dashboard.component.ts" -Value $dashboardComponent

# ============================================
# CLIENTES MODULE (Plantilla base)
# ============================================

$clientesRoutes = @'
import { Routes } from '@angular/router';

export const CLIENTES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/cliente-list/cliente-list.component').then(m => m.ClienteListComponent)
  },
  {
    path: 'nuevo',
    loadComponent: () => import('./components/cliente-form/cliente-form.component').then(m => m.ClienteFormComponent)
  },
  {
    path: ':id',
    loadComponent: () => import('./components/cliente-detail/cliente-detail.component').then(m => m.ClienteDetailComponent)
  }
];
'@
Set-Content -Path "src/app/features/clientes/clientes.routes.ts" -Value $clientesRoutes

$clienteListComponent = @'
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-cliente-list',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule],
  template: `
    <div class="page-container">
      <h1>Clientes</h1>
      <mat-card>
        <mat-card-content>
          <p>Listado de clientes (pendiente de implementación completa)</p>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container {
      padding: 20px;
    }
  `]
})
export class ClienteListComponent {}
'@
Set-Content -Path "src/app/features/clientes/components/cliente-list/cliente-list.component.ts" -Value $clienteListComponent

$clienteFormComponent = @'
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-cliente-form',
  standalone: true,
  imports: [CommonModule, MatCardModule],
  template: `
    <div class="page-container">
      <h1>Formulario de Cliente</h1>
      <mat-card>
        <mat-card-content>
          <p>Formulario de cliente (pendiente de implementación completa)</p>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container {
      padding: 20px;
    }
  `]
})
export class ClienteFormComponent {}
'@
Set-Content -Path "src/app/features/clientes/components/cliente-form/cliente-form.component.ts" -Value $clienteFormComponent

$clienteDetailComponent = @'
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-cliente-detail',
  standalone: true,
  imports: [CommonModule, MatCardModule],
  template: `
    <div class="page-container">
      <h1>Detalle de Cliente</h1>
      <mat-card>
        <mat-card-content>
          <p>Detalle de cliente (pendiente de implementación completa)</p>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-container {
      padding: 20px;
    }
  `]
})
export class ClienteDetailComponent {}
'@
Set-Content -Path "src/app/features/clientes/components/cliente-detail/cliente-detail.component.ts" -Value $clienteDetailComponent

Write-Host "OK: Módulos funcionales generados" -ForegroundColor Green
