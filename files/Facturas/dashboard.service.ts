// ============================================
// ARCHIVO: src/app/features/dashboard/services/dashboard.service.ts
// Servicio para Dashboard
// ============================================

import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';
import { DashboardData } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private api = inject(ApiService);
  private basePath = '/reportes';

  /**
   * Obtener datos del dashboard
   */
  getDashboard(): Observable<DashboardData> {
    return this.api.get<DashboardData>(`${this.basePath}/dashboard`);
  }
}
