# ============================================
# SCRIPT: scripts/generar-layout.ps1
# Genera componentes de layout
# ============================================

Write-Host "→ Generando componentes de layout..." -ForegroundColor Cyan

# main-layout.component.ts
$mainLayout = @'
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { HeaderComponent } from '../header/header.component';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatSidenavModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatListModule,
    SidebarComponent,
    HeaderComponent
  ],
  template: `
    <mat-sidenav-container class="sidenav-container">
      <mat-sidenav #drawer mode="side" opened class="sidenav">
        <app-sidebar></app-sidebar>
      </mat-sidenav>

      <mat-sidenav-content>
        <app-header (menuToggle)="drawer.toggle()"></app-header>
        <main class="main-content">
          <router-outlet></router-outlet>
        </main>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `,
  styles: [`
    .sidenav-container {
      height: 100vh;
    }

    .sidenav {
      width: 250px;
    }

    .main-content {
      padding: 20px;
      min-height: calc(100vh - 64px);
    }
  `]
})
export class MainLayoutComponent {}
'@
Set-Content -Path "src/app/layout/main-layout/main-layout.component.ts" -Value $mainLayout

# sidebar.component.ts
$sidebar = @'
import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../core/services/auth.service';

interface MenuItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule, MatListModule, MatIconModule],
  template: `
    <div class="sidebar-header">
      <h2>HolBill</h2>
      <p>{{ currentUser()?.nombre }}</p>
    </div>

    <mat-nav-list>
      @for (item of menuItems; track item.route) {
        <a mat-list-item [routerLink]="item.route" routerLinkActive="active">
          <mat-icon matListItemIcon>{{ item.icon }}</mat-icon>
          <span matListItemTitle>{{ item.label }}</span>
        </a>
      }
    </mat-nav-list>
  `,
  styles: [`
    .sidebar-header {
      padding: 20px;
      background: #3f51b5;
      color: white;
    }

    .sidebar-header h2 {
      margin: 0;
      font-size: 24px;
    }

    .sidebar-header p {
      margin: 5px 0 0;
      font-size: 14px;
      opacity: 0.8;
    }

    .active {
      background: rgba(0,0,0,0.04);
    }
  `]
})
export class SidebarComponent {
  private authService = inject(AuthService);
  currentUser = this.authService.currentUser;

  menuItems: MenuItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
    { label: 'Nueva Factura', icon: 'receipt', route: '/comprobantes/nuevo' },
    { label: 'Facturas', icon: 'receipt_long', route: '/comprobantes' },
    { label: 'Clientes', icon: 'people', route: '/clientes' },
    { label: 'Productos', icon: 'inventory_2', route: '/productos' },
    { label: 'Reportes', icon: 'analytics', route: '/reportes' },
    { label: 'Configuración', icon: 'settings', route: '/configuracion' }
  ];
}
'@
Set-Content -Path "src/app/layout/sidebar/sidebar.component.ts" -Value $sidebar

# header.component.ts
$header = @'
import { Component, inject, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatMenuModule } from '@angular/material/menu';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [
    CommonModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatMenuModule
  ],
  template: `
    <mat-toolbar color="primary">
      <button mat-icon-button (click)="menuToggle.emit()">
        <mat-icon>menu</mat-icon>
      </button>

      <span class="spacer"></span>

      <button mat-icon-button [matMenuTriggerFor]="userMenu">
        <mat-icon>account_circle</mat-icon>
      </button>

      <mat-menu #userMenu="matMenu">
        <button mat-menu-item disabled>
          <mat-icon>person</mat-icon>
          <span>{{ currentUser()?.nombre }}</span>
        </button>
        <mat-divider></mat-divider>
        <button mat-menu-item (click)="onLogout()">
          <mat-icon>exit_to_app</mat-icon>
          <span>Cerrar Sesión</span>
        </button>
      </mat-menu>
    </mat-toolbar>
  `,
  styles: [`
    .spacer {
      flex: 1 1 auto;
    }
  `]
})
export class HeaderComponent {
  private authService = inject(AuthService);
  
  menuToggle = output<void>();
  currentUser = this.authService.currentUser;

  onLogout(): void {
    this.authService.logout();
  }
}
'@
Set-Content -Path "src/app/layout/header/header.component.ts" -Value $header

Write-Host "  ✓ Layout generado" -ForegroundColor Green
