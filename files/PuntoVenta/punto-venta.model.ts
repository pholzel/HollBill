// ============================================
// ARCHIVO: src/app/features/puntos-venta/models/punto-venta.model.ts
// Modelo para Puntos de Venta
// ============================================

export interface PuntoVenta {
  id: string;
  numero: number;
  nombre?: string;
  domicilio?: string;
  isDefault: boolean;
  isActive: boolean;
  createdAt?: string;
  updatedAt?: string;
}

export interface CreatePuntoVentaRequest {
  numero: number;
  nombre?: string;
  domicilio?: string;
  isDefault: boolean;
}

export interface UpdatePuntoVentaRequest {
  nombre?: string;
  domicilio?: string;
  isActive?: boolean;
  isDefault: boolean;
}

// Límites de planes
export const PLAN_LIMITS = {
  FREE: {
    maxPuntosVenta: 1,
    name: 'Plan Gratuito'
  },
  PAID: {
    maxPuntosVenta: 99999,
    name: 'Plan Pago'
  }
};
