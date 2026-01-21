// ============================================
// ARCHIVO: src/app/features/clientes/models/cliente.model.ts
// Modelos completos de Cliente
// ============================================

export interface Cliente {
  id: string;
  tipoDocumento: TipoDocumento;
  numeroDocumento: string;
  razonSocial: string;
  nombreFantasia?: string;
  condicionIva: CondicionIva;
  domicilio?: string;
  localidad?: string;
  provincia?: string;
  codigoPostal?: string;
  email?: string;
  telefono?: string;
  descuentoPct?: number;
  notas?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export type TipoDocumento = 'CUIT' | 'CUIL' | 'DNI' | 'PASAPORTE' | 'OTRO';

export type CondicionIva = 
  | 'RI'  // Responsable Inscripto
  | 'MT'  // Monotributista  
  | 'EX'  // Exento
  | 'CF'  // Consumidor Final
  | 'NI'; // No Inscripto

export interface CreateClienteRequest {
  tipoDocumento: TipoDocumento;
  numeroDocumento: string;
  razonSocial: string;
  nombreFantasia?: string;
  condicionIva: CondicionIva;
  domicilio?: string;
  localidad?: string;
  provincia?: string;
  codigoPostal?: string;
  email?: string;
  telefono?: string;
  descuentoPct?: number;
  notas?: string;
}

export interface UpdateClienteRequest extends CreateClienteRequest {}

export interface ClienteFilterParams {
  search?: string;
  tipoDocumento?: TipoDocumento;
  condicionIva?: CondicionIva;
  isActive?: boolean;
  page?: number;
  pageSize?: number;
}

export const TIPO_DOCUMENTO_LABELS: Record<TipoDocumento, string> = {
  'CUIT': 'CUIT',
  'CUIL': 'CUIL',
  'DNI': 'DNI',
  'PASAPORTE': 'Pasaporte',
  'OTRO': 'Otro'
};

export const CONDICION_IVA_LABELS: Record<CondicionIva, string> = {
  'RI': 'Responsable Inscripto',
  'MT': 'Monotributista',
  'EX': 'Exento',
  'CF': 'Consumidor Final',
  'NI': 'No Inscripto'
};

export const PROVINCIAS_ARGENTINA = [
  'Buenos Aires',
  'CABA',
  'Catamarca',
  'Chaco',
  'Chubut',
  'Córdoba',
  'Corrientes',
  'Entre Ríos',
  'Formosa',
  'Jujuy',
  'La Pampa',
  'La Rioja',
  'Mendoza',
  'Misiones',
  'Neuquén',
  'Río Negro',
  'Salta',
  'San Juan',
  'San Luis',
  'Santa Cruz',
  'Santa Fe',
  'Santiago del Estero',
  'Tierra del Fuego',
  'Tucumán'
];
