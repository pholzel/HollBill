// ============================================
// ARCHIVO: src/app/features/puntos-venta/puntos-venta.routes.ts
// Rutas del módulo de Puntos de Venta
// ============================================

import { Routes } from '@angular/router';

export const PUNTOS_VENTA_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/puntos-venta-config/puntos-venta-config.component')
      .then(m => m.PuntosVentaConfigComponent)
  }
];
