# ============================================
# SCRIPT: scripts/generar-core.ps1
# Genera todos los archivos del módulo Core
# ============================================

Write-Host "→ Generando módulo Core..." -ForegroundColor Cyan

# ============================================
# MODELOS
# ============================================

# api-response.model.ts
$apiResponseModel = @'
export interface ApiResponse<T> {
  data: T;
  message?: string;
  success: boolean;
}

export interface PaginatedResponse<T> {
  data: T[];
  pagination: PaginationInfo;
}

export interface PaginationInfo {
  page: number;
  pageSize: number;
  totalPages: number;
  totalCount: number;
  hasPreviousPage?: boolean;
  hasNextPage?: boolean;
}

export interface ErrorResponse {
  error: ErrorDetail;
}

export interface ErrorDetail {
  code: string;
  message: string;
  details?: FieldError[];
}

export interface FieldError {
  field: string;
  message: string;
}
'@
Set-Content -Path "src/app/core/models/api-response.model.ts" -Value $apiResponseModel

# user.model.ts
$userModel = @'
export interface User {
  id: string;
  email: string;
  nombre: string;
  rol: UserRole;
  tenantId: string;
  isActive: boolean;
  emailVerified: boolean;
  createdAt: string;
}

export type UserRole = 'OWNER' | 'ADMIN' | 'USER' | 'READONLY';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  user: User;
}

export interface RegisterRequest {
  email: string;
  password: string;
  nombre: string;
  tenant: TenantRegistrationRequest;
}

export interface TenantRegistrationRequest {
  cuit: string;
  razonSocial: string;
  condicionIva: string;
  domicilio: string;
  nombreFantasia?: string;
  localidad: string;
  provincia: string;
  codigoPostal: string;
  email: string;
  telefono: string;
  fechaInicioActividades: string;
}
'@
Set-Content -Path "src/app/core/models/user.model.ts" -Value $userModel

# ============================================
# SERVICIOS
# ============================================

# storage.service.ts
$storageService = @'
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class StorageService {
  
  setItem(key: string, value: any): void {
    try {
      const serialized = typeof value === 'string' ? value : JSON.stringify(value);
      localStorage.setItem(key, serialized);
    } catch (error) {
      console.error('Error saving to localStorage:', error);
    }
  }

  getItem<T>(key: string): T | null {
    try {
      const item = localStorage.getItem(key);
      if (!item) return null;
      
      try {
        return JSON.parse(item) as T;
      } catch {
        return item as T;
      }
    } catch (error) {
      console.error('Error reading from localStorage:', error);
      return null;
    }
  }

  removeItem(key: string): void {
    try {
      localStorage.removeItem(key);
    } catch (error) {
      console.error('Error removing from localStorage:', error);
    }
  }

  clear(): void {
    try {
      localStorage.clear();
    } catch (error) {
      console.error('Error clearing localStorage:', error);
    }
  }
}
'@
Set-Content -Path "src/app/core/services/storage.service.ts" -Value $storageService

# api.service.ts
$apiService = @'
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;

  get<T>(path: string, params?: any): Observable<T> {
    const httpParams = this.buildParams(params);
    return this.http.get<T>(`${this.baseUrl}${path}`, { params: httpParams });
  }

  post<T>(path: string, body: any = {}): Observable<T> {
    return this.http.post<T>(`${this.baseUrl}${path}`, body);
  }

  put<T>(path: string, body: any = {}): Observable<T> {
    return this.http.put<T>(`${this.baseUrl}${path}`, body);
  }

  patch<T>(path: string, body: any = {}): Observable<T> {
    return this.http.patch<T>(`${this.baseUrl}${path}`, body);
  }

  delete<T>(path: string): Observable<T> {
    return this.http.delete<T>(`${this.baseUrl}${path}`);
  }

  upload<T>(path: string, formData: FormData): Observable<T> {
    return this.http.post<T>(`${this.baseUrl}${path}`, formData);
  }

  download(path: string, params?: any): Observable<Blob> {
    const httpParams = this.buildParams(params);
    return this.http.get(`${this.baseUrl}${path}`, {
      params: httpParams,
      responseType: 'blob'
    });
  }

  private buildParams(params?: any): HttpParams {
    let httpParams = new HttpParams();
    
    if (params) {
      Object.keys(params).forEach(key => {
        const value = params[key];
        if (value !== null && value !== undefined && value !== '') {
          if (Array.isArray(value)) {
            value.forEach(item => {
              httpParams = httpParams.append(key, item.toString());
            });
          } else {
            httpParams = httpParams.set(key, value.toString());
          }
        }
      });
    }
    
    return httpParams;
  }
}
'@
Set-Content -Path "src/app/core/services/api.service.ts" -Value $apiService

# auth.service.ts
$authService = @'
import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { ApiService } from './api.service';
import { StorageService } from './storage.service';
import { User, LoginRequest, LoginResponse, RegisterRequest } from '../models/user.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private api = inject(ApiService);
  private storage = inject(StorageService);
  private router = inject(Router);

  currentUser = signal<User | null>(null);
  isAuthenticated = signal<boolean>(false);

  constructor() {
    this.loadUserFromStorage();
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.api.post<LoginResponse>('/auth/login', credentials).pipe(
      tap(response => this.handleAuthSuccess(response))
    );
  }

  register(data: RegisterRequest): Observable<any> {
    return this.api.post('/auth/register', data);
  }

  logout(): void {
    this.storage.removeItem(environment.tokenKey);
    this.storage.removeItem(environment.refreshTokenKey);
    this.storage.removeItem(environment.userKey);
    this.currentUser.set(null);
    this.isAuthenticated.set(false);
    this.router.navigate(['/auth/login']);
  }

  refreshToken(): Observable<any> {
    const refreshToken = this.storage.getItem(environment.refreshTokenKey);
    return this.api.post('/auth/refresh', { refreshToken }).pipe(
      tap(response => this.handleAuthSuccess(response))
    );
  }

  getToken(): string | null {
    return this.storage.getItem(environment.tokenKey);
  }

  private handleAuthSuccess(response: LoginResponse): void {
    this.storage.setItem(environment.tokenKey, response.accessToken);
    this.storage.setItem(environment.refreshTokenKey, response.refreshToken);
    this.storage.setItem(environment.userKey, response.user);
    this.currentUser.set(response.user);
    this.isAuthenticated.set(true);
  }

  private loadUserFromStorage(): void {
    const user = this.storage.getItem<User>(environment.userKey);
    const token = this.storage.getItem(environment.tokenKey);
    
    if (user && token) {
      this.currentUser.set(user);
      this.isAuthenticated.set(true);
    }
  }
}
'@
Set-Content -Path "src/app/core/services/auth.service.ts" -Value $authService

# ============================================
# GUARDS
# ============================================

# auth.guard.ts
$authGuard = @'
import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  router.navigate(['/auth/login'], { queryParams: { returnUrl: state.url } });
  return false;
};
'@
Set-Content -Path "src/app/core/guards/auth.guard.ts" -Value $authGuard

# ============================================
# INTERCEPTORS
# ============================================

# auth.interceptor.ts
$authInterceptor = @'
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  if (token && !req.url.includes('/auth/')) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(req);
};
'@
Set-Content -Path "src/app/core/interceptors/auth.interceptor.ts" -Value $authInterceptor

# error.interceptor.ts
$errorInterceptor = @'
import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const authService = inject(AuthService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        authService.logout();
        router.navigate(['/auth/login']);
      }

      console.error('HTTP Error:', error);
      return throwError(() => error);
    })
  );
};
'@
Set-Content -Path "src/app/core/interceptors/error.interceptor.ts" -Value $errorInterceptor

Write-Host "  ✓ Módulo Core generado" -ForegroundColor Green
