# HolBill - Documentación del Proyecto

Este directorio contiene la documentación completa del proyecto HolBill en formato Markdown, optimizada para ser leída por Claude Code.

## 📁 Estructura Recomendada

```
C:\Users\pholz\source\holsoft\repos\holbill\
├── docs\
│   ├── HolBill_Especificacion_APIs.md          ⭐ ESENCIAL
│   ├── HolBill_Diseno_Tecnico_Backend.md       ⭐ ESENCIAL
│   ├── HolBill_Modelo_de_Datos.md              ⭐ ESENCIAL
│   └── README.md                                (este archivo)
├── holbill-codigo.txt                           (código consolidado)
├── holbill-contexto-migracion.md               (contexto de migración)
├── src\
│   ├── HolBill.API\
│   ├── HolBill.Application\
│   ├── HolBill.Domain\
│   └── HolBill.Infrastructure\
└── holbill-web\
```

## 📚 Documentos Disponibles

### 1. **HolBill_Especificacion_APIs.md** ⭐
- **Contenido:** Especificación completa de todos los endpoints REST
- **Uso en Claude Code:** Consultar contratos de API al crear/modificar endpoints
- **Comandos útiles:**
  ```bash
  /ask "Lee docs/HolBill_Especificacion_APIs.md y confirma el formato de respuesta del endpoint /comprobantes"
  ```

### 2. **HolBill_Diseno_Tecnico_Backend.md** ⭐
- **Contenido:** Arquitectura, entidades, servicios, patrones de implementación
- **Uso en Claude Code:** Seguir patrones establecidos al agregar funcionalidad
- **Comandos útiles:**
  ```bash
  /ask "Lee docs/HolBill_Diseno_Tecnico_Backend.md y confirma el patrón para crear un nuevo servicio"
  ```

### 3. **HolBill_Modelo_de_Datos.md** ⭐
- **Contenido:** Estructura de base de datos, tablas, relaciones, índices
- **Uso en Claude Code:** Crear migrations y entender relaciones
- **Comandos útiles:**
  ```bash
  /ask "Lee docs/HolBill_Modelo_de_Datos.md y explica la relación entre Comprobante y ComprobanteRelId"
  ```

### 4. **holbill-contexto-migracion.md** ⭐⭐⭐
- **Contenido:** Contexto completo de la decisión de NO usar estado ANULADA
- **Uso en Claude Code:** Punto de partida para la implementación
- **Comandos útiles:**
  ```bash
  /ask "Lee holbill-contexto-migracion.md y genera el plan de implementación"
  ```

## 🚀 Uso en Claude Code

### Primer Inicio
```bash
# 1. Navegar al proyecto
cd C:\Users\pholz\source\holsoft\repos\holbill

# 2. Iniciar Claude Code
claude

# 3. Cargar contexto completo
/ask "Lee los siguientes documentos para familiarizarte con el proyecto:
1. holbill-contexto-migracion.md (prioridad máxima)
2. docs/HolBill_Especificacion_APIs.md
3. docs/HolBill_Diseno_Tecnico_Backend.md
4. docs/HolBill_Modelo_de_Datos.md
5. holbill-codigo.txt

Una vez leídos, confirma que entiendes:
- Por qué NO usamos estado ANULADA
- Qué es SituacionFiscal
- Las 7 fases de implementación"
```

### Durante Implementación

**Verificar patrones:**
```bash
/ask "Según docs/HolBill_Diseno_Tecnico_Backend.md, ¿estoy siguiendo el patrón correcto para agregar el campo SaldoPendiente?"
```

**Validar endpoints:**
```bash
/ask "Compara el nuevo endpoint /comprobantes/{id}/situacion-fiscal con docs/HolBill_Especificacion_APIs.md. ¿Cumple los estándares?"
```

**Consultar modelo de datos:**
```bash
/ask "Según docs/HolBill_Modelo_de_Datos.md, ¿necesito agregar algún índice nuevo para el campo SaldoPendiente?"
```

## 📖 Contenido de Cada Documento

### HolBill_Especificacion_APIs.md
- Convenciones generales (Base URL, formato, códigos HTTP)
- Módulo de Autenticación (/auth)
- Módulo de Clientes (/clientes)
- Módulo de Productos (/productos)
- Módulo de Comprobantes (/comprobantes)
- Módulo de Reportes (/reportes)
- Configuración (/me, /tenant, /puntos-venta)
- Importación (/import)
- Catálogos (/catalogos)
- Resumen de todos los endpoints

### HolBill_Diseno_Tecnico_Backend.md
- Stack tecnológico (.NET 8, EF Core, PostgreSQL)
- Estructura de proyectos (Clean Architecture)
- Entidades de dominio (BaseEntity, Cliente, Producto, etc.)
- Enumeraciones (EstadoComprobante, CondicionIva, etc.)
- Repositorios (IRepository, implementaciones)
- Servicios de aplicación
- DTOs (Request, Response, Filter)
- Validación con FluentValidation
- AutoMapper configuration
- Controllers
- Middlewares (Exception, TenantResolution)
- DbContext y configuración
- Program.cs setup

### HolBill_Modelo_de_Datos.md
- Diagrama ER simplificado
- Especificación de todas las tablas:
  - Tenants, Users
  - Clientes, Productos
  - Comprobantes, ComprobanteDetalles
  - PuntosVenta, SecuenciasComprobante
  - Monedas, DescuentosCantidad, PlanLimits
- Relaciones y constraints
- Índices y performance
- Convenciones y reglas
- Datos iniciales (seed data)
- Comandos de migrations

### holbill-contexto-migracion.md
- Resumen ejecutivo de decisiones
- Estados de comprobante definidos
- Operaciones por estado
- Sistema de SituacionFiscal (nuevo)
- Plan de implementación en 7 fases
- Código de ejemplo
- Checklist de verificación
- Comandos específicos para Claude Code

## 💡 Tips para Máximo Rendimiento

### 1. Referencias Múltiples
Cuando una tarea requiere múltiples fuentes:
```bash
/ask "Compara el código actual de ComprobanteService.cs con:
- docs/HolBill_Diseno_Tecnico_Backend.md (patrones)
- docs/HolBill_Especificacion_APIs.md (contratos)
- holbill-contexto-migracion.md (nuevos campos)
¿Está todo alineado?"
```

### 2. Validación Post-Implementación
```bash
/ask "He terminado la Fase 2 del backend. Verifica contra:
- docs/HolBill_Modelo_de_Datos.md (estructura)
- docs/HolBill_Diseno_Tecnico_Backend.md (patrones)
¿Falta algo o hay inconsistencias?"
```

### 3. Generación de Migrations
```bash
/generate "Crea la migration según docs/HolBill_Modelo_de_Datos.md y holbill-contexto-migracion.md para agregar SaldoPendiente e IsArchivado"
```

## 🎯 Orden de Lectura Recomendado

Para Claude Code al inicio de la sesión:

1. **holbill-contexto-migracion.md** (5 min) - Decisiones recientes
2. **HolBill_Modelo_de_Datos.md** (3 min) - Estructura de datos
3. **HolBill_Diseno_Tecnico_Backend.md** (5 min) - Patrones de código
4. **HolBill_Especificacion_APIs.md** (3 min) - Contratos de API
5. **holbill-codigo.txt** (auto) - Claude Code lo lee automáticamente

**Total:** ~15-20 minutos de lectura inicial para Claude Code

## ✅ Checklist de Setup

- [ ] Descargar todos los archivos .md
- [ ] Crear carpeta `docs/` en raíz del proyecto
- [ ] Copiar archivos .md a `docs/`
- [ ] Copiar `holbill-contexto-migracion.md` a raíz
- [ ] Generar `holbill-codigo.txt` actualizado (PowerShell)
- [ ] Instalar Claude Code
- [ ] Configurar autenticación
- [ ] Navegar a proyecto e iniciar: `claude`
- [ ] Cargar contexto completo

## 🔄 Mantenimiento

### Actualizar Documentación
Cuando cambies la estructura del proyecto:
1. Actualizar documentos .md relevantes
2. Regenerar `holbill-codigo.txt`
3. Informar a Claude Code:
   ```bash
   /ask "La documentación ha sido actualizada. Lee nuevamente docs/HolBill_Modelo_de_Datos.md"
   ```

### Versioning
- Documentos técnicos: Versionados (v1.0, v1.1, etc.)
- Contexto de migración: Específico de cada tarea
- Código consolidado: Regenerar antes de cada sesión importante

---

**Última actualización:** 29 de enero de 2026  
**Para:** Migración a Claude Code  
**Proyecto:** HolBill - Sistema de Facturación Electrónica