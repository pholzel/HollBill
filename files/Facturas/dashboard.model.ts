// ============================================
// ARCHIVO: src/app/features/dashboard/models/dashboard.model.ts
// Modelo de datos para Dashboard
// ============================================

export interface DashboardData {
  totalFacturado: number;
  cantidadComprobantes: number;
  comparativaAnterior: number;
  facturacionMensual: FacturacionMensual[];
  ultimosComprobantes: ComprobanteResumen[];
}

export interface FacturacionMensual {
  mes: string;
  total: number;
  cantidad: number;
}

export interface ComprobanteResumen {
  id: string;
  numeroFormateado: string;
  fecha: string;
  clienteRazonSocial: string;
  total: number;
  tipo: string;
}
