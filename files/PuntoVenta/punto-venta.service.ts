// ============================================
// ARCHIVO: src/app/features/puntos-venta/services/punto-venta.service.ts
// Servicio para gestión de Puntos de Venta
// ============================================

import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';
import { 
  PuntoVenta, 
  CreatePuntoVentaRequest, 
  UpdatePuntoVentaRequest 
} from '../models/punto-venta.model';

@Injectable({
  providedIn: 'root'
})
export class PuntoVentaService {
  private api = inject(ApiService);
  private basePath = '/puntos-venta';

  /**
   * Obtener todos los puntos de venta del tenant
   */
  getAll(): Observable<PuntoVenta[]> {
    return this.api.get<PuntoVenta[]>(this.basePath);
  }

  /**
   * Crear nuevo punto de venta
   */
  create(data: CreatePuntoVentaRequest): Observable<PuntoVenta> {
    return this.api.post<PuntoVenta>(this.basePath, data);
  }

  /**
   * Actualizar punto de venta existente
   * Nota: Endpoint no implementado aún en backend
   */
  update(id: string, data: UpdatePuntoVentaRequest): Observable<PuntoVenta> {
    return this.api.put<PuntoVenta>(`${this.basePath}/${id}`, data);
  }

  /**
   * Obtener punto de venta por defecto
   */
  getDefault(): Observable<PuntoVenta | null> {
    return new Observable(observer => {
      this.getAll().subscribe({
        next: (puntosVenta) => {
          const defaultPv = puntosVenta.find(pv => pv.isDefault);
          observer.next(defaultPv || null);
          observer.complete();
        },
        error: (error) => observer.error(error)
      });
    });
  }
}
