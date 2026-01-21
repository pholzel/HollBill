// ============================================
// ARCHIVO: src/app/features/productos/productos.routes.ts
// Rutas del módulo de Productos
// ============================================

import { Routes } from '@angular/router';

export const PRODUCTOS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/producto-list/producto-list.component')
      .then(m => m.ProductoListComponent)
  },
  {
    path: 'nuevo',
    loadComponent: () => import('./components/producto-form/producto-form.component')
      .then(m => m.ProductoFormComponent)
  },
  {
    path: ':id/editar',  // ⚠️ IMPORTANTE: Antes de ':id'
    loadComponent: () => import('./components/producto-form/producto-form.component')
      .then(m => m.ProductoFormComponent)
  },
  {
    path: ':id',
    loadComponent: () => import('./components/producto-detail/producto-detail.component')
      .then(m => m.ProductoDetailComponent)
  }
];
