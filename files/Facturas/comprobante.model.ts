// ============================================
// ARCHIVO: src/app/features/comprobantes/models/comprobante.model.ts
// Modelo completo para Comprobantes/Facturas
// ============================================

export interface Comprobante {
  id: string;
  tipoComprobante: TipoComprobante;
  numeroComprobante?: number;
  numeroFormateado: string;
  fecha: string;
  puntoVenta: PuntoVentaInfo;
  cliente: ClienteComprobante;
  detalles: ComprobanteDetalle[];
  subtotal: number;
  totalIva: number;
  total: number;
  moneda: MonedaInfo;
  tipoCambio: number;
  cae?: string;
  caeVencimiento?: string;
  estado: EstadoComprobante;
  errorMensaje?: string;
  pdfUrl?: string;
  observaciones?: string;
  createdAt: string;
}

export interface ComprobanteList {
  id: string;
  tipoComprobante: TipoComprobante;
  numeroComprobante?: number;
  numeroFormateado: string;
  fecha: string;
  clienteRazonSocial: string;
  total: number;
  estado: EstadoComprobante;
  cae?: string;
}

export interface ClienteComprobante {
  tipoDocumento: string;
  numeroDocumento: string;
  razonSocial: string;
  condicionIva: string;
  domicilio?: string;
}

export interface ComprobanteDetalle {
  id: string;
  orden: number;
  codigo?: string;
  descripcion: string;
  cantidad: number;
  unidadMedida: string;
  precioUnitario: number;
  descuentoPct: number;
  descuentoOrigen?: OrigenDescuento;
  subtotal: number;
  alicuotaIva: number;
  montoIva: number;
  total: number;
}

export interface PuntoVentaInfo {
  id: string;
  numero: number;
}

export interface MonedaInfo {
  id: string;
  codigo: string;
  nombre: string;
  simbolo: string;
  codigoArca: string;
  isDefault: boolean;
  isActive: boolean;
}

// Request para emitir comprobante
export interface EmitirComprobanteRequest {
  puntoVentaId: string;
  clienteId?: string;
  clienteOcasional?: ClienteOcasionalRequest;
  fecha: string;
  monedaId?: string;
  tipoCambio: number;
  observaciones?: string;
  detalles: EmitirDetalleRequest[];
  comprobanteRelId?: string; // Para NC/ND
  tipoComprobante?: TipoComprobante; // Solo para NC/ND
}

export interface ClienteOcasionalRequest {
  tipoDocumento: string;
  numeroDocumento: string;
  razonSocial: string;
  condicionIva: string;
  domicilio?: string;
  guardarCliente: boolean;
}

export interface EmitirDetalleRequest {
  productoId?: string;
  descripcion?: string;
  unidadMedida?: string;
  alicuotaIva?: number;
  cantidad: number;
  precioUnitario: number;
  descuentoPct?: number;
}

export interface ComprobanteEmitidoResponse {
  id: string;
  tipoComprobante: TipoComprobante;
  numeroComprobante: number;
  numeroFormateado: string;
  fecha: string;
  total: number;
  cae?: string;
  caeVencimiento?: string;
  estado: EstadoComprobante;
  pdfUrl?: string;
}

export interface ComprobanteFilterParams {
  clienteId?: string;
  tipo?: TipoComprobante;
  estado?: EstadoComprobante;
  fechaDesde?: string;
  fechaHasta?: string;
  page?: number;
  pageSize?: number;
}

export interface EnviarEmailRequest {
  email?: string;
  mensaje?: string;
}

export interface EnviarEmailResponse {
  success: boolean;
  message: string;
}

// Tipos y Enums
export type TipoComprobante = 
  | 'FA'  // Factura A
  | 'FB'  // Factura B
  | 'FC'  // Factura C
  | 'NCA' // Nota de Crédito A
  | 'NCB' // Nota de Crédito B
  | 'NCC' // Nota de Crédito C
  | 'NDA' // Nota de Débito A
  | 'NDB' // Nota de Débito B
  | 'NDC' // Nota de Débito C
  | 'RX'; // Remito X

export type EstadoComprobante =
  | 'BORRADOR'
  | 'EMITIDA'
  | 'ENVIADA'
  | 'ERROR';

export type OrigenDescuento = 
  | 'C' // Cliente
  | 'P' // Producto
  | 'Q' // Cantidad
  | 'M'; // Manual

// Labels para UI
export const TIPO_COMPROBANTE_LABELS: Record<TipoComprobante, string> = {
  'FA': 'Factura A',
  'FB': 'Factura B',
  'FC': 'Factura C',
  'NCA': 'Nota de Crédito A',
  'NCB': 'Nota de Crédito B',
  'NCC': 'Nota de Crédito C',
  'NDA': 'Nota de Débito A',
  'NDB': 'Nota de Débito B',
  'NDC': 'Nota de Débito C',
  'RX': 'Remito X'
};

export const ESTADO_COMPROBANTE_LABELS: Record<EstadoComprobante, string> = {
  'BORRADOR': 'Borrador',
  'EMITIDA': 'Emitida',
  'ENVIADA': 'Enviada',
  'ERROR': 'Error'
};

// Tipos de comprobante disponibles para emisión
export const TIPOS_FACTURA = [
  { value: 'FA', label: 'Factura A', icon: 'receipt', color: '#1976d2' },
  { value: 'FB', label: 'Factura B', icon: 'receipt', color: '#7b1fa2' },
  { value: 'FC', label: 'Factura C', icon: 'receipt', color: '#f57c00' }
];

export const TIPOS_NOTA_CREDITO = [
  { value: 'NCA', label: 'Nota de Crédito A', icon: 'receipt_long', color: '#388e3c' },
  { value: 'NCB', label: 'Nota de Crédito B', icon: 'receipt_long', color: '#388e3c' },
  { value: 'NCC', label: 'Nota de Crédito C', icon: 'receipt_long', color: '#388e3c' }
];

export const TIPOS_NOTA_DEBITO = [
  { value: 'NDA', label: 'Nota de Débito A', icon: 'receipt_long', color: '#c62828' },
  { value: 'NDB', label: 'Nota de Débito B', icon: 'receipt_long', color: '#c62828' },
  { value: 'NDC', label: 'Nota de Débito C', icon: 'receipt_long', color: '#c62828' }
];

// Helper: Determinar tipo de comprobante según condición IVA del cliente
export function getTipoComprobanteByCondicionIva(condicionIva: string): TipoComprobante {
  switch (condicionIva) {
    case 'RI': // Responsable Inscripto
      return 'FA';
    case 'MT': // Monotributista
    case 'EX': // Exento
      return 'FB';
    case 'CF': // Consumidor Final
    case 'NI': // No Inscripto
    default:
      return 'FC';
  }
}

// Helper: Verificar si discrimina IVA
export function discriminaIva(tipo: TipoComprobante): boolean {
  return tipo === 'FA' || tipo === 'NCA' || tipo === 'NDA';
}

// Helper: Verificar si es nota de crédito/débito
export function esNotaCreditoDebito(tipo: TipoComprobante): boolean {
  return ['NCA', 'NCB', 'NCC', 'NDA', 'NDB', 'NDC'].includes(tipo);
}
