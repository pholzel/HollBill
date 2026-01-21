// ============================================
// ARCHIVO: src/app/features/comprobantes/services/comprobante.service.ts
// Servicio completo para gestión de Comprobantes
// ============================================

import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';
import { 
  Comprobante,
  ComprobanteList,
  EmitirComprobanteRequest,
  ComprobanteEmitidoResponse,
  ComprobanteFilterParams,
  EnviarEmailRequest,
  EnviarEmailResponse
} from '../models/comprobante.model';
import { PaginatedResponse } from '../../../core/models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class ComprobanteService {
  private api = inject(ApiService);
  private basePath = '/comprobantes';

  /**
   * Obtener lista paginada de comprobantes con filtros
   */
  getAll(params?: ComprobanteFilterParams): Observable<PaginatedResponse<ComprobanteList>> {
    return this.api.get<PaginatedResponse<ComprobanteList>>(this.basePath, params);
  }

  /**
   * Obtener comprobante por ID
   */
  getById(id: string): Observable<Comprobante> {
    return this.api.get<Comprobante>(`${this.basePath}/${id}`);
  }

  /**
   * Emitir nuevo comprobante
   * Crea y emite un comprobante electrónico, comunicándose con ARCA para obtener el CAE
   */
  emitir(data: EmitirComprobanteRequest): Observable<ComprobanteEmitidoResponse> {
    return this.api.post<ComprobanteEmitidoResponse>(this.basePath, data);
  }

  /**
   * Descargar PDF del comprobante
   */
  getPdf(id: string): Observable<Blob> {
    return this.api.download(`${this.basePath}/${id}/pdf`);
  }

  /**
   * Enviar comprobante por email
   */
  enviarEmail(id: string, request?: EnviarEmailRequest): Observable<EnviarEmailResponse> {
    return this.api.post<EnviarEmailResponse>(
      `${this.basePath}/${id}/enviar-email`,
      request || {}
    );
  }

  /**
   * Eliminar comprobante borrador
   * Solo se pueden eliminar comprobantes en estado BORRADOR
   */
  delete(id: string): Observable<void> {
    return this.api.delete<void>(`${this.basePath}/${id}`);
  }

  /**
   * Calcular totales de un detalle
   */
  calcularTotalesDetalle(params: {
    cantidad: number;
    precioUnitario: number;
    descuentoPct: number;
    alicuotaIva: number;
    discriminaIva: boolean;
  }): {
    subtotal: number;
    montoIva: number;
    total: number;
  } {
    const { cantidad, precioUnitario, descuentoPct, alicuotaIva, discriminaIva } = params;

    // Calcular subtotal (cantidad * precio - descuento)
    const subtotalBruto = cantidad * precioUnitario;
    const montoDescuento = subtotalBruto * (descuentoPct / 100);
    const subtotal = subtotalBruto - montoDescuento;

    // Calcular IVA
    const montoIva = discriminaIva ? subtotal * (alicuotaIva / 100) : 0;

    // Calcular total
    const total = subtotal + montoIva;

    return {
      subtotal: Number(subtotal.toFixed(2)),
      montoIva: Number(montoIva.toFixed(2)),
      total: Number(total.toFixed(2))
    };
  }

  /**
   * Calcular totales del comprobante
   */
  calcularTotalesComprobante(detalles: Array<{
    subtotal: number;
    montoIva: number;
    total: number;
  }>): {
    subtotal: number;
    totalIva: number;
    total: number;
  } {
    const subtotal = detalles.reduce((sum, d) => sum + d.subtotal, 0);
    const totalIva = detalles.reduce((sum, d) => sum + d.montoIva, 0);
    const total = detalles.reduce((sum, d) => sum + d.total, 0);

    return {
      subtotal: Number(subtotal.toFixed(2)),
      totalIva: Number(totalIva.toFixed(2)),
      total: Number(total.toFixed(2))
    };
  }

  /**
   * Formatear número de comprobante
   */
  formatearNumero(puntoVenta: number, numero: number, tipo: string): string {
    const letra = tipo.charAt(tipo.length - 1);
    return `${letra} ${puntoVenta.toString().padStart(4, '0')}-${numero.toString().padStart(8, '0')}`;
  }
}
