// ============================================
// ARCHIVO: src/app/features/comprobantes/comprobantes.routes.ts
// Rutas del módulo de Comprobantes
// ============================================

import { Routes } from '@angular/router';

export const COMPROBANTES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/comprobante-list/comprobante-list.component')
      .then(m => m.ComprobanteListComponent)
  },
  {
    path: 'nuevo',
    loadComponent: () => import('./components/comprobante-form/comprobante-form.component')
      .then(m => m.ComprobanteFormComponent)
  },
  {
    path: ':id',
    loadComponent: () => import('./components/comprobante-detail/comprobante-detail.component')
      .then(m => m.ComprobanteDetailComponent)
  }
];
