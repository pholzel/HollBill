# HolBill - Sistema de Facturación Electrónica

<div align="center">

**Sistema de Facturación Electrónica para Argentina**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-18+-DD0031?logo=angular)](https://angular.io/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-15+-4169E1?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Tests](https://img.shields.io/badge/Tests-361%20passing-success)](tests/)
[![License](https://img.shields.io/badge/License-Proprietary-red)](LICENSE)

</div>

## 📋 Descripción

HolBill es un sistema de facturación electrónica diseñado para simplificar el proceso de emisión de comprobantes fiscales para contribuyentes argentinos (Monotributistas y Responsables Inscriptos) que actualmente utilizan la interfaz web de ARCA (ex AFIP).

### Características principales

- ✅ **Emisión de comprobantes** - Facturas A, B, C, Notas de Crédito/Débito, Remitos
- ✅ **Integración con ARCA** - Obtención automática de CAE
- ✅ **Gestión de clientes y productos** - ABM completo con importación CSV/Excel
- ✅ **Multi-tenant** - Arquitectura preparada para múltiples empresas
- ✅ **Sistema de descuentos** - Por cliente, producto o cantidad
- ✅ **Generación de PDF** - Con código QR según normativa ARCA
- ✅ **Reportes** - Dashboard y facturación mensual
- ✅ **Modelo Freemium** - Plan gratuito con límites configurables

## 🏗️ Arquitectura

El proyecto sigue **Clean Architecture** con las siguientes capas:

```
HolBill/
├── src/
│   ├── HolBill.Api/              # Capa de presentación (Controllers, Middlewares)
│   ├── HolBill.Application/      # Capa de aplicación (Services, DTOs, Validators)
│   ├── HolBill.Domain/           # Capa de dominio (Entities, Enums, Interfaces)
│   └── HolBill.Infrastructure/   # Capa de infraestructura (EF, Repositories, External)
├── tests/
│   ├── HolBill.UnitTests/        # Tests unitarios (238 tests)
│   └── HolBill.IntegrationTests/ # Tests de integración (~123 tests)
├── scripts/                       # Scripts de automatización
├── docker-compose.yml            # Orquestación de contenedores
└── Dockerfile                    # Imagen Docker multi-stage
```

## 🛠️ Stack Tecnológico

### Backend
| Componente | Tecnología |
|------------|------------|
| Framework | .NET 8.0 LTS |
| Lenguaje | C# 12 |
| ORM | Entity Framework Core 8 |
| Base de datos | PostgreSQL 15+ |
| Autenticación | JWT Bearer |
| Validación | FluentValidation 11 |
| Logging | Serilog |
| Documentación | Swagger / OpenAPI |
| PDF | QuestPDF |
| QR Code | QRCoder |

### Frontend (En desarrollo)
| Componente | Tecnología |
|------------|------------|
| Framework | Angular 18+ |
| UI Components | Angular Material |
| Estado | Signals + Services |
| i18n | @ngx-translate/core |

## 🚀 Inicio Rápido

### Prerrequisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 15+](https://www.postgresql.org/download/) o [Docker](https://www.docker.com/)
- [Node.js 20+](https://nodejs.org/) (para frontend)

### Opción 1: Con Docker (Recomendado)

```bash
# Clonar el repositorio
git clone https://github.com/holsoft/holbill.git
cd holbill

# Copiar archivo de configuración
cp .env.example .env
# Editar .env con tus configuraciones

# Iniciar todos los servicios (API + PostgreSQL + pgAdmin)
docker-compose --profile dev up -d

# La API estará disponible en:
# - API: http://localhost:5000
# - Swagger: http://localhost:5000/swagger
# - pgAdmin: http://localhost:5050
# - Health Check: http://localhost:5000/health
```

### Opción 2: Script de Setup

```bash
# Dar permisos al script
chmod +x scripts/setup.sh

# Ver comandos disponibles
./scripts/setup.sh

# Setup completo
./scripts/setup.sh setup

# Iniciar PostgreSQL con Docker
./scripts/setup.sh docker-db

# Ejecutar migraciones
./scripts/setup.sh migrate

# Ejecutar tests
./scripts/setup.sh test

# Iniciar la API
./scripts/setup.sh start
```

### Opción 3: Configuración Manual

```bash
# Restaurar paquetes
dotnet restore

# Instalar herramientas EF
dotnet tool install --global dotnet-ef

# Ejecutar migraciones
dotnet ef database update -s src/HolBill.Api -p src/HolBill.Infrastructure

# Ejecutar la API
dotnet run --project src/HolBill.Api

# Ejecutar tests
dotnet test
```

## 🐳 Docker

### Servicios disponibles

| Servicio | Puerto | Descripción |
|----------|--------|-------------|
| `api` | 5000 | API REST HolBill |
| `postgres` | 5432 | Base de datos PostgreSQL |
| `pgadmin` | 5050 | Interfaz web para PostgreSQL (perfil dev) |
| `redis` | 6379 | Cache (perfil cache) |

### Comandos Docker

```bash
# Solo base de datos
docker-compose up -d postgres

# API + Base de datos
docker-compose up -d

# Incluir pgAdmin (desarrollo)
docker-compose --profile dev up -d

# Incluir Redis (cache)
docker-compose --profile cache up -d

# Ver logs
docker-compose logs -f api

# Detener servicios
docker-compose down

# Limpiar volúmenes
docker-compose down -v
```

## 📚 API Endpoints

### Autenticación
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/v1/auth/register` | Registro de usuario |
| POST | `/v1/auth/login` | Login |
| POST | `/v1/auth/refresh` | Renovar token |
| POST | `/v1/auth/verify-email` | Verificar email |
| POST | `/v1/auth/forgot-password` | Solicitar recuperación |
| POST | `/v1/auth/reset-password` | Restablecer contraseña |

### Clientes
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/v1/clientes` | Listar clientes (paginado) |
| GET | `/v1/clientes/{id}` | Obtener cliente |
| POST | `/v1/clientes` | Crear cliente |
| PUT | `/v1/clientes/{id}` | Actualizar cliente |
| PATCH | `/v1/clientes/{id}/toggle-active` | Activar/Desactivar |
| DELETE | `/v1/clientes/{id}` | Eliminar cliente |

### Productos
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/v1/productos` | Listar productos |
| GET | `/v1/productos/{id}` | Obtener producto |
| POST | `/v1/productos` | Crear producto |
| PUT | `/v1/productos/{id}` | Actualizar producto |
| DELETE | `/v1/productos/{id}` | Eliminar producto |
| GET | `/v1/productos/{id}/descuentos` | Listar descuentos cantidad |
| POST | `/v1/productos/{id}/descuentos` | Crear descuento |
| DELETE | `/v1/productos/{id}/descuentos/{did}` | Eliminar descuento |

### Comprobantes
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/v1/comprobantes` | Listar comprobantes |
| GET | `/v1/comprobantes/{id}` | Obtener comprobante |
| POST | `/v1/comprobantes` | Emitir comprobante |
| POST | `/v1/comprobantes/borrador` | Crear borrador |
| GET | `/v1/comprobantes/{id}/pdf` | Descargar PDF |
| POST | `/v1/comprobantes/{id}/enviar-email` | Enviar por email |
| DELETE | `/v1/comprobantes/{id}` | Eliminar borrador |

### Reportes
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/v1/reportes/dashboard` | Dashboard |
| GET | `/v1/reportes/facturacion-mensual` | Facturación mensual |

### Configuración
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/v1/me` | Perfil usuario |
| PUT | `/v1/me` | Actualizar perfil |
| PUT | `/v1/me/password` | Cambiar contraseña |
| GET | `/v1/tenant` | Datos fiscales |
| PUT | `/v1/tenant` | Actualizar tenant |
| GET | `/v1/puntos-venta` | Listar puntos venta |
| POST | `/v1/puntos-venta` | Crear punto venta |
| PUT | `/v1/puntos-venta/{id}` | Actualizar punto venta |
| DELETE | `/v1/puntos-venta/{id}` | Eliminar punto venta |

### Usuarios (Solo OWNER)
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/v1/users` | Listar usuarios del tenant |
| GET | `/v1/users/{id}` | Obtener usuario |
| POST | `/v1/users` | Crear usuario |
| PUT | `/v1/users/{id}` | Actualizar usuario |
| DELETE | `/v1/users/{id}` | Eliminar usuario |

### Importación
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/v1/import/clientes/preview` | Preview importación clientes |
| POST | `/v1/import/clientes/confirm` | Confirmar importación |
| POST | `/v1/import/productos/preview` | Preview importación productos |
| POST | `/v1/import/productos/confirm` | Confirmar importación |
| GET | `/v1/import/plantillas/clientes` | Descargar plantilla clientes |
| GET | `/v1/import/plantillas/productos` | Descargar plantilla productos |

### Catálogos
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/v1/catalogos/monedas` | Catálogo monedas |
| GET | `/v1/catalogos/condiciones-iva` | Catálogo condiciones IVA |
| GET | `/v1/catalogos/tipos-documento` | Catálogo tipos documento |
| GET | `/v1/catalogos/unidades-medida` | Catálogo unidades |
| GET | `/v1/catalogos/alicuotas-iva` | Catálogo alícuotas |
| GET | `/v1/catalogos/tipos-comprobante` | Catálogo tipos comprobante |

## 🧪 Tests

```bash
# Ejecutar todos los tests
dotnet test

# Solo tests unitarios
dotnet test tests/HolBill.UnitTests

# Solo tests de integración
dotnet test tests/HolBill.IntegrationTests

# Con verbose output
dotnet test --verbosity normal

# Con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Resumen de Tests

| Categoría | Tests | Estado |
|-----------|-------|--------|
| **Unit Tests - Services** | 102 | ✅ |
| **Unit Tests - Validators** | 136 | ✅ |
| **Integration Tests** | ~123 | ✅ |
| **Total** | **~361** | ✅ |

#### Cobertura de Integration Tests
- AuthController (15 tests)
- ClientesController (15 tests)
- ProductosController (18 tests)
- ComprobantesController (18 tests)
- ReportesController (6 tests)
- TenantController (7 tests)
- PuntoVentaController (18 tests)
- CatalogosController (15 tests)
- ImportController (13 tests)
- MeController (11 tests)
- UsersController (21 tests)

## 🔧 Configuración

### Variables de Entorno

Ver `.env.example` para todas las variables disponibles:

```bash
# Base de datos
POSTGRES_USER=holbill
POSTGRES_PASSWORD=your_secure_password
POSTGRES_DB=holbill
POSTGRES_PORT=5432

# JWT
JWT_SECRET=YourSuperSecretKeyMinimum32Characters!
JWT_ISSUER=HolBill
JWT_AUDIENCE=HolBillApp
JWT_ACCESS_EXPIRATION_MINUTES=60
JWT_REFRESH_EXPIRATION_DAYS=7

# ARCA (Homologación por defecto)
ARCA_WSAA_URL=https://wsaahomo.afip.gov.ar/ws/services/LoginCms
ARCA_WSFE_URL=https://wswhomo.afip.gov.ar/wsfev1/service.asmx
ARCA_IS_PRODUCTION=false

# Email
SMTP_HOST=smtp.gmail.com
SMTP_PORT=587
```

### Planes y Límites

| Plan | Clientes | Productos | Facturas/Mes | Usuarios | Descuentos |
|------|----------|-----------|--------------|----------|------------|
| FREE | 30 | 50 | 30 | 1 | ❌ |
| PRO | 500 | 500 | Ilimitado | 5 | ✅ |
| ENTERPRISE | Ilimitado | Ilimitado | Ilimitado | Ilimitado | ✅ |

## 🔐 Seguridad

- **Autenticación**: JWT con Access Token (1h) + Refresh Token (7d)
- **Contraseñas**: Hashing con Argon2id
- **Multi-tenancy**: Filtrado automático por TenantId en todas las consultas
- **Rate Limiting**: 1000 req/min global, 5 intentos/5min en login
- **HTTPS**: Obligatorio en producción
- **Headers**: HSTS, CSP, X-Frame-Options, X-Content-Type-Options
- **Validación**: Múltiples capas (Frontend, API, Application, Database)
- **Cifrado**: AES-256-GCM para certificados ARCA

## 📁 Estructura Detallada

```
src/
├── HolBill.Domain/           # 32 archivos
│   ├── Entities/             # Tenant, User, Cliente, Producto, Comprobante...
│   ├── Enums/                # CondicionIva, TipoComprobante, EstadoComprobante...
│   ├── Exceptions/           # DomainException, NotFoundException...
│   └── Repositories/         # IRepository<T>, IUnitOfWork
│
├── HolBill.Application/      # 33 archivos
│   ├── Services/             # 11 servicios de aplicación
│   ├── DTOs/                 # Request/Response por módulo
│   ├── Validators/           # FluentValidation validators
│   ├── Mappings/             # AutoMapper profiles
│   └── Interfaces/           # Servicios externos
│
├── HolBill.Infrastructure/   # 62 archivos
│   ├── Data/                 # DbContext, Configurations, Repositories
│   ├── Services/             # ARCA, Email, PDF, Storage, QR
│   ├── Identity/             # JWT, PasswordHasher, CurrentUserService
│   └── Configuration/        # Settings classes
│
└── HolBill.Api/              # 19 archivos
    ├── Controllers/          # 12 REST controllers
    ├── Middlewares/          # Exception, Logging, SecurityHeaders
    ├── Extensions/           # DI configuration
    └── Filters/              # Validation filter
```

## 📄 Documentación Técnica

| Documento | Descripción |
|-----------|-------------|
| [Documento de Visión](docs/HolBill_Documento_de_Vision_v1_0.pdf) | Alcance y objetivos del proyecto |
| [Arquitectura del Sistema](docs/HolBill_Arquitectura_del_Sistema_v1_0.pdf) | Diseño arquitectónico |
| [Diseño Funcional](docs/HolBill_Diseno_Funcional_Detallado_v1_0.pdf) | Pantallas y flujos |
| [Modelo de Datos](docs/HolBill_Modelo_de_Datos_v1_0.pdf) | Entidades y relaciones |
| [Especificación APIs](docs/HolBill_Especificacion_APIs_v1_0.pdf) | Contratos de API |
| [Diseño Backend](docs/HolBill_Diseno_Tecnico_Backend_v1_0.pdf) | Implementación .NET |
| [Diseño Frontend](docs/HolBill_Diseno_Tecnico_Frontend_v1_0.pdf) | Implementación Angular |
| [Integración ARCA](docs/HolBill_Integracion_ARCA_v1_0.pdf) | WebServices ARCA |
| [Diseño de Seguridad](docs/HolBill_Diseno_Seguridad_v1_0.pdf) | Controles de seguridad |

## 🗺️ Roadmap

### MVP (En desarrollo)
- [x] Backend API completo (100%)
- [x] Tests unitarios (238 tests)
- [x] Tests de integración (~123 tests)
- [x] Docker containerización
- [ ] Frontend Angular
- [ ] Integración real con ARCA
- [ ] Deploy a producción

### Post-MVP
- [ ] Panel de administración (BackOffice)
- [ ] Múltiples puntos de venta (planes pagos)
- [ ] Pasarela de pago (Mercado Pago)
- [ ] App móvil (.NET MAUI)

### Futuro
- [ ] Expansión internacional
- [ ] Integraciones contables
- [ ] API pública para terceros

## 📝 Licencia

Copyright © 2025 HolSoft. Todos los derechos reservados.

---

<div align="center">

**HolBill** - Facturación electrónica simple para Argentina 🇦🇷

Desarrollado con ❤️ por **HolSoft**

</div>
