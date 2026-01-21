// ============================================
// ARCHIVO: src/app/core/models/user.model.ts
// Modelos de usuario y autenticación
// ============================================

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

export interface RegisterResponse {
  message: string;
  requiresEmailVerification: boolean;
}

export interface RefreshTokenRequest {
  refreshToken: string;
}

export interface RefreshTokenResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ResetPasswordRequest {
  token: string;
  newPassword: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface VerifyEmailRequest {
  token: string;
}
