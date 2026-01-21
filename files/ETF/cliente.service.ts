// ============================================
// ARCHIVO: src/app/features/clientes/services/cliente.service.ts
// Servicio completo para gestión de Clientes
// ============================================

import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';
import { 
  Cliente, 
  CreateClienteRequest, 
  UpdateClienteRequest, 
  ClienteFilterParams 
} from '../models/cliente.model';
import { PaginatedResponse } from '../../../core/models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class ClienteService {
  private api = inject(ApiService);
  private basePath = '/clientes';

  /**
   * Obtener lista paginada de clientes con filtros
   */
  getAll(params?: ClienteFilterParams): Observable<PaginatedResponse<Cliente>> {
    return this.api.get<PaginatedResponse<Cliente>>(this.basePath, params);
  }

  /**
   * Obtener cliente por ID
   */
  getById(id: string): Observable<Cliente> {
    return this.api.get<Cliente>(`${this.basePath}/${id}`);
  }

  /**
   * Crear nuevo cliente
   */
  create(data: CreateClienteRequest): Observable<Cliente> {
    return this.api.post<Cliente>(this.basePath, data);
  }

  /**
   * Actualizar cliente existente
   */
  update(id: string, data: UpdateClienteRequest): Observable<Cliente> {
    return this.api.put<Cliente>(`${this.basePath}/${id}`, data);
  }

  /**
   * Activar/Desactivar cliente
   */
  toggleActive(id: string): Observable<{ id: string; isActive: boolean }> {
    return this.api.patch<{ id: string; isActive: boolean }>(
      `${this.basePath}/${id}/toggle-active`
    );
  }

  /**
   * Eliminar cliente (soft delete)
   */
  delete(id: string): Observable<void> {
    return this.api.delete<void>(`${this.basePath}/${id}`);
  }

  /**
   * Buscar clientes por término (para autocomplete)
   */
  search(term: string, limit: number = 10): Observable<Cliente[]> {
    return this.api.get<Cliente[]>(`${this.basePath}/search`, { 
      q: term, 
      limit 
    });
  }

  /**
   * Verificar si existe un cliente con el documento dado
   */
  existsByDocumento(tipoDocumento: string, numeroDocumento: string): Observable<boolean> {
    return this.api.get<boolean>(`${this.basePath}/exists`, {
      tipoDocumento,
      numeroDocumento
    });
  }
}
