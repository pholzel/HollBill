// ============================================
// ARCHIVO: src/app/features/productos/models/producto.model.ts
// Modelo completo para Productos/Servicios
// ============================================

export interface Producto {
  id: string;
  codigo?: string;
  descripcion: string;
  tipo: TipoProducto;
  precioUnitario: number;
  monedaCodigo: string;
  unidadMedida: UnidadMedida;
  alicuotaIva: number;
  descuentoPct?: number;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export type TipoProducto = 'P' | 'S'; // P=Producto, S=Servicio

export type UnidadMedida = 
  | 'UN'  // Unidades
  | 'KG'  // Kilogramos
  | 'LT'  // Litros
  | 'MT'  // Metros
  | 'M2'  // Metros cuadrados
  | 'M3'  // Metros cúbicos
  | 'HS'  // Horas
  | 'DI'  // Días
  | 'MES' // Meses
  | 'AÑO'; // Años

export interface CreateProductoRequest {
  codigo?: string;
  descripcion: string;
  tipo: TipoProducto;
  precioUnitario: number;
  monedaId?: string;
  unidadMedida: UnidadMedida;
  alicuotaIva: number;
  descuentoPct?: number;
}

export interface UpdateProductoRequest extends CreateProductoRequest {}

export interface ProductoFilterParams {
  search?: string;
  tipo?: TipoProducto;
  isActive?: boolean;
  page?: number;
  pageSize?: number;
}

// Descuentos por cantidad
export interface DescuentoCantidad {
  id: string;
  productoId: string;
  cantidadMinima: number;
  descuentoPct: number;
}

export interface CreateDescuentoCantidadRequest {
  cantidadMinima: number;
  descuentoPct: number;
}

// Labels para UI
export const TIPO_PRODUCTO_LABELS: Record<TipoProducto, string> = {
  'P': 'Producto',
  'S': 'Servicio'
};

export const UNIDAD_MEDIDA_LABELS: Record<UnidadMedida, string> = {
  'UN': 'Unidades',
  'KG': 'Kilogramos',
  'LT': 'Litros',
  'MT': 'Metros',
  'M2': 'Metros cuadrados',
  'M3': 'Metros cúbicos',
  'HS': 'Horas',
  'DI': 'Días',
  'MES': 'Meses',
  'AÑO': 'Años'
};

export const ALICUOTAS_IVA = [
  { value: 0, label: '0% (Exento)' },
  { value: 10.5, label: '10,5%' },
  { value: 21, label: '21%' },
  { value: 27, label: '27%' }
];
