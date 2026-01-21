// ============================================
// ARCHIVO: src/app/features/dashboard/dashboard.routes.ts
// Rutas del módulo Dashboard
// ============================================

import { Routes } from '@angular/router';

export const DASHBOARD_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/dashboard.component')
      .then(m => m.DashboardComponent)
  }
];
