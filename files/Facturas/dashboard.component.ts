// ============================================
// ARCHIVO: src/app/features/dashboard/components/dashboard.component.ts
// Componente principal del Dashboard
// ============================================

import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { DashboardService } from '../services/dashboard.service';
import { DashboardData } from '../models/dashboard.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTableModule,
    MatTooltipModule
  ],
  template: `
    <div class="dashboard-container">
      <div class="dashboard-header">
        <h1>Dashboard</h1>
        <p class="subtitle">Resumen de actividad y facturación</p>
      </div>

      @if (loading()) {
        <div class="loading-container">
          <mat-spinner diameter="50"></mat-spinner>
          <p>Cargando datos...</p>
        </div>
      } @else if (data()) {
        
        <!-- Métricas Principales -->
        <div class="metrics-grid">
          
          <!-- Total Facturado -->
          <mat-card class="metric-card facturado-card">
            <mat-card-content>
              <div class="metric-icon">
                <mat-icon>attach_money</mat-icon>
              </div>
              <div class="metric-info">
                <h3>Total Facturado</h3>
                <p class="metric-value">{{ formatCurrency(data()!.totalFacturado) }}</p>
                <div class="metric-trend" [class.positive]="data()!.comparativaAnterior > 0" 
                     [class.negative]="data()!.comparativaAnterior < 0">
                  <mat-icon>{{ getTrendIcon() }}</mat-icon>
                  <span>{{ formatPercent(data()!.comparativaAnterior) }}</span>
                  <span class="trend-label">vs mes anterior</span>
                </div>
              </div>
            </mat-card-content>
          </mat-card>

          <!-- Cantidad de Comprobantes -->
          <mat-card class="metric-card comprobantes-card">
            <mat-card-content>
              <div class="metric-icon">
                <mat-icon>receipt_long</mat-icon>
              </div>
              <div class="metric-info">
                <h3>Comprobantes Emitidos</h3>
                <p class="metric-value">{{ data()!.cantidadComprobantes }}</p>
                <p class="metric-subtitle">en el mes actual</p>
              </div>
            </mat-card-content>
          </mat-card>

          <!-- Promedio por Comprobante -->
          <mat-card class="metric-card promedio-card">
            <mat-card-content>
              <div class="metric-icon">
                <mat-icon>trending_up</mat-icon>
              </div>
              <div class="metric-info">
                <h3>Promedio por Factura</h3>
                <p class="metric-value">{{ formatCurrency(getPromedio()) }}</p>
                <p class="metric-subtitle">ticket promedio</p>
              </div>
            </mat-card-content>
          </mat-card>

          <!-- Acceso Rápido -->
          <mat-card class="metric-card acciones-card">
            <mat-card-content>
              <div class="acciones-rapidas">
                <h3>Acciones Rápidas</h3>
                <button mat-raised-button color="primary" routerLink="/comprobantes/nuevo" class="action-btn">
                  <mat-icon>add</mat-icon>
                  Nueva Factura
                </button>
                <button mat-raised-button routerLink="/comprobantes" class="action-btn">
                  <mat-icon>receipt_long</mat-icon>
                  Ver Facturas
                </button>
              </div>
            </mat-card-content>
          </mat-card>
        </div>

        <!-- Gráfico de Facturación Mensual -->
        @if (data()!.facturacionMensual && data()!.facturacionMensual.length > 0) {
          <mat-card class="chart-card">
            <mat-card-header>
              <mat-card-title>
                <mat-icon>bar_chart</mat-icon>
                Facturación Mensual
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div class="chart-container">
                <div class="bar-chart">
                  @for (item of data()!.facturacionMensual; track item.mes) {
                    <div class="bar-item">
                      <div class="bar-wrapper">
                        <div class="bar" 
                             [style.height.%]="getBarHeight(item.total)"
                             [matTooltip]="formatCurrency(item.total)">
                        </div>
                      </div>
                      <div class="bar-label">{{ item.mes }}</div>
                      <div class="bar-value">{{ formatShortCurrency(item.total) }}</div>
                    </div>
                  }
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        }

        <!-- Últimos Comprobantes -->
        @if (data()!.ultimosComprobantes && data()!.ultimosComprobantes.length > 0) {
          <mat-card class="recent-card">
            <mat-card-header>
              <mat-card-title>
                <mat-icon>history</mat-icon>
                Últimos Comprobantes
              </mat-card-title>
              <button mat-button routerLink="/comprobantes" class="ver-todos-btn">
                Ver Todos
                <mat-icon>arrow_forward</mat-icon>
              </button>
            </mat-card-header>
            <mat-card-content>
              <div class="recent-list">
                @for (comp of data()!.ultimosComprobantes; track comp.id) {
                  <div class="recent-item" [routerLink]="['/comprobantes', comp.id]">
                    <div class="recent-info">
                      <span class="recent-numero">{{ comp.numeroFormateado }}</span>
                      <span class="recent-cliente">{{ comp.clienteRazonSocial }}</span>
                      <span class="recent-fecha">{{ comp.fecha | date:'dd/MM/yyyy' }}</span>
                    </div>
                    <div class="recent-total">{{ formatCurrency(comp.total) }}</div>
                  </div>
                }
              </div>
            </mat-card-content>
          </mat-card>
        }

      }
    </div>
  `,
  styles: [`
    .dashboard-container {
      max-width: 1400px;
      margin: 0 auto;
    }

    .dashboard-header {
      margin-bottom: 32px;
    }

    .dashboard-header h1 {
      margin: 0 0 4px;
      font-size: 32px;
      font-weight: 500;
    }

    .subtitle {
      margin: 0;
      color: #666;
      font-size: 14px;
    }

    .loading-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 80px 20px;
    }

    .loading-container p {
      margin: 16px 0 0;
      color: #666;
    }

    /* Métricas */
    .metrics-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
      gap: 20px;
      margin-bottom: 24px;
    }

    .metric-card mat-card-content {
      display: flex;
      gap: 20px;
      align-items: center;
      padding: 24px !important;
    }

    .metric-icon {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 64px;
      height: 64px;
      border-radius: 50%;
      flex-shrink: 0;
    }

    .metric-icon mat-icon {
      font-size: 32px;
      width: 32px;
      height: 32px;
    }

    .facturado-card .metric-icon {
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
    }

    .comprobantes-card .metric-icon {
      background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
      color: white;
    }

    .promedio-card .metric-icon {
      background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
      color: white;
    }

    .acciones-card {
      background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
      color: white;
    }

    .metric-info {
      flex: 1;
    }

    .metric-info h3 {
      margin: 0 0 8px;
      font-size: 14px;
      color: #666;
      text-transform: uppercase;
      font-weight: 500;
    }

    .metric-value {
      margin: 0 0 8px;
      font-size: 32px;
      font-weight: 700;
      color: #333;
    }

    .metric-subtitle {
      margin: 0;
      font-size: 12px;
      color: #999;
    }

    .metric-trend {
      display: flex;
      align-items: center;
      gap: 4px;
      font-size: 13px;
      font-weight: 600;
    }

    .metric-trend.positive {
      color: #2e7d32;
    }

    .metric-trend.negative {
      color: #c62828;
    }

    .metric-trend mat-icon {
      font-size: 18px;
      width: 18px;
      height: 18px;
    }

    .trend-label {
      font-size: 11px;
      font-weight: 400;
      color: #666;
      margin-left: 4px;
    }

    /* Acciones Rápidas */
    .acciones-rapidas {
      width: 100%;
    }

    .acciones-rapidas h3 {
      margin: 0 0 16px;
      font-size: 14px;
      text-transform: uppercase;
      font-weight: 500;
    }

    .action-btn {
      width: 100%;
      margin-bottom: 12px;
      height: 48px;
      font-size: 15px;
    }

    .action-btn:last-child {
      margin-bottom: 0;
    }

    /* Gráfico */
    .chart-card {
      margin-bottom: 24px;
    }

    mat-card-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 20px;
    }

    mat-card-title {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 18px;
    }

    .ver-todos-btn {
      margin-left: auto;
    }

    .chart-container {
      padding: 20px 0;
    }

    .bar-chart {
      display: flex;
      justify-content: space-around;
      align-items: flex-end;
      height: 300px;
      padding: 0 20px;
    }

    .bar-item {
      display: flex;
      flex-direction: column;
      align-items: center;
      flex: 1;
      max-width: 80px;
    }

    .bar-wrapper {
      width: 100%;
      height: 240px;
      display: flex;
      align-items: flex-end;
      margin-bottom: 8px;
    }

    .bar {
      width: 100%;
      background: linear-gradient(180deg, #667eea 0%, #764ba2 100%);
      border-radius: 4px 4px 0 0;
      transition: all 0.3s ease;
      cursor: pointer;
      min-height: 4px;
    }

    .bar:hover {
      opacity: 0.8;
      transform: translateY(-4px);
    }

    .bar-label {
      font-size: 12px;
      color: #666;
      margin-bottom: 4px;
    }

    .bar-value {
      font-size: 13px;
      font-weight: 600;
      color: #333;
    }

    /* Últimos Comprobantes */
    .recent-card {
      margin-bottom: 24px;
    }

    .recent-list {
      display: flex;
      flex-direction: column;
      gap: 12px;
    }

    .recent-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 16px;
      background: #f5f5f5;
      border-radius: 8px;
      cursor: pointer;
      transition: all 0.2s;
    }

    .recent-item:hover {
      background: #eeeeee;
      transform: translateX(4px);
    }

    .recent-info {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .recent-numero {
      font-weight: 700;
      font-family: monospace;
      color: #333;
    }

    .recent-cliente {
      font-size: 14px;
      color: #666;
    }

    .recent-fecha {
      font-size: 12px;
      color: #999;
    }

    .recent-total {
      font-size: 18px;
      font-weight: 700;
      color: #2e7d32;
    }

    @media (max-width: 768px) {
      .metrics-grid {
        grid-template-columns: 1fr;
      }

      .bar-chart {
        overflow-x: auto;
        justify-content: flex-start;
        gap: 16px;
      }

      .bar-item {
        flex-shrink: 0;
      }
    }
  `]
})
export class DashboardComponent implements OnInit {
  private dashboardService = inject(DashboardService);

  data = signal<DashboardData | null>(null);
  loading = signal(true);

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading.set(true);
    this.dashboardService.getDashboard().subscribe({
      next: (data) => {
        this.data.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  getPromedio(): number {
    const d = this.data();
    if (!d || d.cantidadComprobantes === 0) return 0;
    return d.totalFacturado / d.cantidadComprobantes;
  }

  getTrendIcon(): string {
    const comparativa = this.data()?.comparativaAnterior || 0;
    return comparativa > 0 ? 'trending_up' : 'trending_down';
  }

  getBarHeight(value: number): number {
    const d = this.data();
    if (!d || !d.facturacionMensual.length) return 0;
    const max = Math.max(...d.facturacionMensual.map(m => m.total));
    return (value / max) * 100;
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('es-AR', {
      style: 'currency',
      currency: 'ARS'
    }).format(amount);
  }

  formatShortCurrency(amount: number): string {
    if (amount >= 1000000) {
      return `$${(amount / 1000000).toFixed(1)}M`;
    }
    if (amount >= 1000) {
      return `$${(amount / 1000).toFixed(1)}K`;
    }
    return `$${amount.toFixed(0)}`;
  }

  formatPercent(value: number): string {
    return `${value > 0 ? '+' : ''}${value.toFixed(1)}%`;
  }
}
