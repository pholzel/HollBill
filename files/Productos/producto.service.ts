// ============================================
// ARCHIVO: src/app/features/productos/services/producto.service.ts
// Servicio completo para gestión de Productos
// ============================================

import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';
import { 
  Producto, 
  CreateProductoRequest, 
  UpdateProductoRequest, 
  ProductoFilterParams,
  DescuentoCantidad,
  CreateDescuentoCantidadRequest
} from '../models/producto.model';
import { PaginatedResponse } from '../../../core/models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class ProductoService {
  private api = inject(ApiService);
  private basePath = '/productos';

  /**
   * Obtener lista paginada de productos con filtros
   */
  getAll(params?: ProductoFilterParams): Observable<PaginatedResponse<Producto>> {
    return this.api.get<PaginatedResponse<Producto>>(this.basePath, params);
  }

  /**
   * Obtener producto por ID
   */
  getById(id: string): Observable<Producto> {
    return this.api.get<Producto>(`${this.basePath}/${id}`);
  }

  /**
   * Crear nuevo producto
   */
  create(data: CreateProductoRequest): Observable<Producto> {
    return this.api.post<Producto>(this.basePath, data);
  }

  /**
   * Actualizar producto existente
   */
  update(id: string, data: UpdateProductoRequest): Observable<Producto> {
    return this.api.put<Producto>(`${this.basePath}/${id}`, data);
  }

  /**
   * Eliminar producto (soft delete)
   */
  delete(id: string): Observable<void> {
    return this.api.delete<void>(`${this.basePath}/${id}`);
  }

  /**
   * Buscar productos por término (para autocomplete)
   */
  search(term: string, limit: number = 10): Observable<Producto[]> {
    return this.api.get<Producto[]>(`${this.basePath}/search`, { 
      q: term, 
      limit 
    });
  }

  // ==================== Descuentos por Cantidad ====================

  /**
   * Obtener descuentos por cantidad de un producto
   */
  getDescuentos(productoId: string): Observable<DescuentoCantidad[]> {
    return this.api.get<DescuentoCantidad[]>(`${this.basePath}/${productoId}/descuentos`);
  }

  /**
   * Crear descuento por cantidad
   */
  createDescuento(
    productoId: string, 
    data: CreateDescuentoCantidadRequest
  ): Observable<DescuentoCantidad> {
    return this.api.post<DescuentoCantidad>(
      `${this.basePath}/${productoId}/descuentos`, 
      data
    );
  }

  /**
   * Eliminar descuento por cantidad
   */
  deleteDescuento(productoId: string, descuentoId: string): Observable<void> {
    return this.api.delete<void>(
      `${this.basePath}/${productoId}/descuentos/${descuentoId}`
    );
  }
}
