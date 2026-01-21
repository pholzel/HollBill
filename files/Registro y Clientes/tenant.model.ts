// ============================================
// ARCHIVO: src/app/core/models/tenant.model.ts
// Modelos de tenant (empresa)
// ============================================

export interface Tenant {
  id: string;
  cuit: string;
  razonSocial: string;
  nombreFantasia?: string;
  condicionIva: string;
  domicilio: string;
  localidad: string;
  provincia: string;
  codigoPostal: string;
  email: string;
  telefono: string;
  fechaInicioActividades: string;
  logo?: string;
  planId: string;
  planNombre?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface TenantUpdateRequest {
  razonSocial: string;
  nombreFantasia?: string;
  domicilio: string;
  localidad: string;
  provincia: string;
  codigoPostal: string;
  email: string;
  telefono: string;
}

export interface TenantLimits {
  clientesMax: number;
  clientesActuales: number;
  productosMax: number;
  productosActuales: number;
  facturasMes: number;
  facturasMesActuales: number;
  puntosVentaMax: number;
  puntosVentaActuales: number;
  usuariosMax: number;
  usuariosActuales: number;
}

export interface Plan {
  id: string;
  nombre: string;
  descripcion?: string;
  precio: number;
  moneda: string;
  clientesMax: number;
  productosMax: number;
  facturasMes: number;
  puntosVentaMax: number;
  usuariosMax: number;
  tieneDescuentos: boolean;
  tieneImportacion: boolean;
  isActive: boolean;
}
