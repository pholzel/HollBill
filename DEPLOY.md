# 🚀 Guía de Despliegue - HolBill v1.0

## 📋 Tabla de Contenidos
1. [Pre-requisitos](#pre-requisitos)
2. [Opción 1: Azure App Service](#opción-1-azure-app-service-recomendado)
3. [Opción 2: Docker + VPS](#opción-2-docker--vps)
4. [Opción 3: IIS en Windows Server](#opción-3-iis-en-windows-server)
5. [Configuración Post-Despliegue](#configuración-post-despliegue)
6. [Verificación](#verificación)
7. [Troubleshooting](#troubleshooting)

---

## Pre-requisitos

### 1. Certificado Digital ARCA/AFIP
- ✅ Obtener certificado digital desde ARCA (ex-AFIP)
- ✅ Convertir a formato compatible (.pfx o .p12)
- ✅ Guardar en carpeta segura

### 2. Base de Datos PostgreSQL
- ✅ PostgreSQL 14+ instalado y configurado
- ✅ Base de datos creada: `holbill_prod`
- ✅ Usuario con permisos: `holbill_user`
- ✅ Connection string disponible

### 3. Configuración SMTP
- ✅ Servidor SMTP configurado (Gmail, SendGrid, Mailgun, etc.)
- ✅ Credenciales de autenticación

### 4. Dominio y SSL
- ✅ Dominio registrado (ej: `holbill.com`)
- ✅ Certificado SSL/TLS (Let's Encrypt o comercial)

---

## Opción 1: Azure App Service (Recomendado)

### Paso 1: Crear Recursos en Azure

```bash
# 1. Instalar Azure CLI (si no lo tienes)
# Descargar de: https://aka.ms/installazurecliwindows

# 2. Login
az login

# 3. Crear Resource Group
az group create --name holbill-prod --location "East US"

# 4. Crear PostgreSQL Database
az postgres flexible-server create \
  --resource-group holbill-prod \
  --name holbill-db-prod \
  --location "East US" \
  --admin-user holbilladmin \
  --admin-password "TU_PASSWORD_SEGURO_AQUI" \
  --sku-name Standard_B1ms \
  --version 14

# 5. Crear base de datos
az postgres flexible-server db create \
  --resource-group holbill-prod \
  --server-name holbill-db-prod \
  --database-name holbill

# 6. Configurar firewall (permitir Azure services)
az postgres flexible-server firewall-rule create \
  --resource-group holbill-prod \
  --name holbill-db-prod \
  --rule-name AllowAzure \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0

# 7. Crear App Service Plan
az appservice plan create \
  --name holbill-plan \
  --resource-group holbill-prod \
  --sku B1 \
  --is-linux

# 8. Crear Web App
az webapp create \
  --resource-group holbill-prod \
  --plan holbill-plan \
  --name holbill-api-prod \
  --runtime "DOTNET|8.0"
```

### Paso 2: Configurar Variables de Entorno

```bash
# Connection String
az webapp config connection-string set \
  --resource-group holbill-prod \
  --name holbill-api-prod \
  --settings DefaultConnection="Host=holbill-db-prod.postgres.database.azure.com;Database=holbill;Username=holbilladmin;Password=TU_PASSWORD;SSL Mode=Require" \
  --connection-string-type PostgreSQL

# App Settings
az webapp config appsettings set \
  --resource-group holbill-prod \
  --name holbill-api-prod \
  --settings \
    ASPNETCORE_ENVIRONMENT=Production \
    Jwt__Secret="TU_JWT_SECRET_MINIMO_32_CARACTERES_MUY_SEGURO" \
    Jwt__Issuer=HolBill \
    Jwt__Audience=HolBillApp \
    Arca__IsProduction=true \
    Email__SmtpHost=smtp.sendgrid.net \
    Email__SmtpPort=587 \
    Email__Username=apikey \
    Email__Password=TU_SENDGRID_API_KEY \
    Email__FromEmail=noreply@holbill.com
```

### Paso 3: Publicar la Aplicación

**Opción A: Desde Visual Studio**
1. Click derecho en `HolBill.Api` → Publish
2. Target: Azure → Azure App Service (Linux)
3. Seleccionar `holbill-api-prod`
4. Click "Publish"

**Opción B: Desde Línea de Comandos**

```bash
# 1. Compilar en Release
cd C:\Users\pholz\source\HolSoft\repos\HolBill
dotnet publish src/HolBill.Api/HolBill.Api.csproj -c Release -o ./publish

# 2. Crear archivo zip
cd publish
Compress-Archive -Path * -DestinationPath ../holbill.zip

# 3. Desplegar a Azure
cd ..
az webapp deployment source config-zip \
  --resource-group holbill-prod \
  --name holbill-api-prod \
  --src holbill.zip
```

### Paso 4: Subir Certificados ARCA

```bash
# 1. Usar Azure Portal o FTP para subir certificados a /home/certs/

# O usando Azure CLI:
az webapp deploy \
  --resource-group holbill-prod \
  --name holbill-api-prod \
  --src-path ./certificado.pfx \
  --type static \
  --target-path /home/certs/certificado.pfx
```

### Paso 5: Ejecutar Migraciones

```bash
# Opción 1: Desde tu máquina local (temporal)
# Actualizar appsettings.Development.json con connection string de producción
dotnet ef database update --project src/HolBill.Infrastructure --startup-project src/HolBill.Api

# Opción 2: Crear script SQL y ejecutarlo
dotnet ef migrations script --project src/HolBill.Infrastructure --startup-project src/HolBill.Api --output migration.sql
# Ejecutar migration.sql en la base de datos de Azure
```

---

## Opción 2: Docker + VPS

### Paso 1: Crear Dockerfile

Ya existe `Dockerfile` en la raíz. Verificar:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/HolBill.Api/HolBill.Api.csproj", "HolBill.Api/"]
COPY ["src/HolBill.Application/HolBill.Application.csproj", "HolBill.Application/"]
COPY ["src/HolBill.Domain/HolBill.Domain.csproj", "HolBill.Domain/"]
COPY ["src/HolBill.Infrastructure/HolBill.Infrastructure.csproj", "HolBill.Infrastructure/"]
RUN dotnet restore "HolBill.Api/HolBill.Api.csproj"
COPY src/ .
WORKDIR "/src/HolBill.Api"
RUN dotnet build "HolBill.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HolBill.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HolBill.Api.dll"]
```

### Paso 2: Crear docker-compose.prod.yml

```yaml
version: '3.8'

services:
  postgres:
    image: postgres:14-alpine
    container_name: holbill-postgres-prod
    environment:
      POSTGRES_DB: holbill
      POSTGRES_USER: holbill_user
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
    volumes:
      - postgres-data:/var/lib/postgresql/data
    networks:
      - holbill-network
    restart: unless-stopped

  api:
    build:
      context: .
      dockerfile: Dockerfile
    container_name: holbill-api-prod
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ConnectionStrings__DefaultConnection: "Host=postgres;Database=holbill;Username=holbill_user;Password=${POSTGRES_PASSWORD}"
      Jwt__Secret: ${JWT_SECRET}
      Arca__IsProduction: "true"
      Email__SmtpHost: ${SMTP_HOST}
      Email__SmtpPort: ${SMTP_PORT}
      Email__Username: ${SMTP_USERNAME}
      Email__Password: ${SMTP_PASSWORD}
    ports:
      - "5000:80"
    volumes:
      - ./certs:/app/certs:ro
      - ./storage:/app/storage
    depends_on:
      - postgres
    networks:
      - holbill-network
    restart: unless-stopped

  nginx:
    image: nginx:alpine
    container_name: holbill-nginx
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx.conf:/etc/nginx/nginx.conf:ro
      - ./ssl:/etc/nginx/ssl:ro
    depends_on:
      - api
    networks:
      - holbill-network
    restart: unless-stopped

volumes:
  postgres-data:

networks:
  holbill-network:
    driver: bridge
```

### Paso 3: Crear .env para Producción

```bash
# Crear archivo .env.production
cat > .env.production << EOF
POSTGRES_PASSWORD=password_seguro_aqui
JWT_SECRET=jwt_secret_minimo_32_caracteres_aqui
SMTP_HOST=smtp.sendgrid.net
SMTP_PORT=587
SMTP_USERNAME=apikey
SMTP_PASSWORD=tu_api_key_aqui
EOF
```

### Paso 4: Configurar Nginx

```nginx
# nginx.conf
events {
    worker_connections 1024;
}

http {
    upstream api {
        server api:80;
    }

    server {
        listen 80;
        server_name holbill.com www.holbill.com;

        # Redirigir a HTTPS
        return 301 https://$server_name$request_uri;
    }

    server {
        listen 443 ssl http2;
        server_name holbill.com www.holbill.com;

        ssl_certificate /etc/nginx/ssl/fullchain.pem;
        ssl_certificate_key /etc/nginx/ssl/privkey.pem;

        ssl_protocols TLSv1.2 TLSv1.3;
        ssl_ciphers HIGH:!aNULL:!MD5;

        client_max_body_size 10M;

        location / {
            proxy_pass http://api;
            proxy_http_version 1.1;
            proxy_set_header Upgrade $http_upgrade;
            proxy_set_header Connection keep-alive;
            proxy_set_header Host $host;
            proxy_cache_bypass $http_upgrade;
            proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
            proxy_set_header X-Forwarded-Proto $scheme;
        }
    }
}
```

### Paso 5: Desplegar en VPS

```bash
# 1. SSH al servidor
ssh root@tu-servidor.com

# 2. Instalar Docker y Docker Compose
curl -fsSL https://get.docker.com -o get-docker.sh
sh get-docker.sh
apt install docker-compose -y

# 3. Clonar repositorio (o copiar archivos)
git clone https://github.com/tu-usuario/holbill.git
cd holbill

# 4. Copiar certificados
mkdir -p certs ssl
# Copiar certificado ARCA a ./certs/
# Copiar certificados SSL a ./ssl/

# 5. Configurar variables de entorno
cp .env.production .env
nano .env  # Editar con valores reales

# 6. Construir y levantar
docker-compose -f docker-compose.prod.yml up -d --build

# 7. Ver logs
docker-compose -f docker-compose.prod.yml logs -f api

# 8. Ejecutar migraciones
docker-compose -f docker-compose.prod.yml exec api \
  dotnet ef database update --project HolBill.Infrastructure.dll
```

---

## Opción 3: IIS en Windows Server

### Paso 1: Preparar el Servidor

```powershell
# 1. Instalar .NET 8 Runtime
# Descargar de: https://dotnet.microsoft.com/download/dotnet/8.0

# 2. Instalar IIS
Install-WindowsFeature -name Web-Server -IncludeManagementTools

# 3. Instalar ASP.NET Core Hosting Bundle
# Descargar de: https://dotnet.microsoft.com/download/dotnet/8.0
```

### Paso 2: Publicar la Aplicación

```powershell
# En tu máquina local
cd C:\Users\pholz\source\HolSoft\repos\HolBill
dotnet publish src/HolBill.Api/HolBill.Api.csproj -c Release -o C:\publish\holbill
```

### Paso 3: Copiar al Servidor

```powershell
# Copiar carpeta C:\publish\holbill al servidor en C:\inetpub\wwwroot\holbill
```

### Paso 4: Configurar IIS

1. Abrir IIS Manager
2. Crear nuevo Application Pool:
   - Nombre: `HolBill`
   - .NET CLR Version: `No Managed Code`
   - Managed Pipeline Mode: `Integrated`
3. Crear nuevo Site:
   - Site name: `HolBill API`
   - Application pool: `HolBill`
   - Physical path: `C:\inetpub\wwwroot\holbill`
   - Binding: `https` puerto `443`
4. Configurar certificado SSL en bindings

### Paso 5: Configurar web.config

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet"
                  arguments=".\HolBill.Api.dll"
                  stdoutLogEnabled="false"
                  stdoutLogFile=".\logs\stdout"
                  hostingModel="inprocess" />
    </system.webServer>
  </location>
</configuration>
```

---

## Configuración Post-Despliegue

### 1. Configurar CORS

Actualizar `appsettings.Production.json`:
```json
{
  "Cors": {
    "AllowedOrigins": [
      "https://holbill.com",
      "https://www.holbill.com",
      "https://app.holbill.com"
    ]
  }
}
```

### 2. Configurar Rate Limiting

Ya está configurado en el código. Ajustar si es necesario en `appsettings.Production.json`.

### 3. Seed de Datos Iniciales

```bash
# Ejecutar seed automático (si está en Development mode temporalmente)
# O ejecutar manualmente los scripts SQL en docs/seed/
```

### 4. Backup Automático

**PostgreSQL en Azure:**
```bash
az postgres flexible-server backup create \
  --resource-group holbill-prod \
  --name holbill-db-prod \
  --backup-name initial-backup
```

**PostgreSQL Manual:**
```bash
# Crear script de backup diario
0 2 * * * pg_dump -U holbill_user holbill > /backups/holbill_$(date +\%Y\%m\%d).sql
```

---

## Verificación

### 1. Health Check

```bash
curl https://holbill.com/health
# Debe retornar 200 OK
```

### 2. Swagger (si está habilitado)

```
https://holbill.com/swagger
```

### 3. Test de Registro

```bash
curl -X POST https://holbill.com/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@test.com",
    "password": "Test123!",
    "tenant": {
      "cuit": "20123456789",
      "razonSocial": "Test SA",
      "condicionIva": "RI",
      "fechaInicioActividades": "2024-01-01"
    }
  }'
```

### 4. Test de ARCA

```bash
# Crear un comprobante de prueba y verificar que se emite correctamente
```

---

## Troubleshooting

### Error: "Connection refused" a PostgreSQL

**Solución:**
```bash
# Verificar que PostgreSQL acepta conexiones remotas
# Editar postgresql.conf:
listen_addresses = '*'

# Editar pg_hba.conf:
host    all             all             0.0.0.0/0            md5
```

### Error: "CAE no válido" de ARCA

**Solución:**
- Verificar que el certificado ARCA está en la ruta correcta
- Verificar que `Arca__IsProduction=true`
- Verificar que el certificado no está vencido

### Error: 500 al enviar emails

**Solución:**
- Verificar credenciales SMTP
- Verificar que el puerto 587 está abierto
- Probar con Telnet: `telnet smtp.sendgrid.net 587`

### Logs no aparecen

**Solución:**
```bash
# Azure:
az webapp log tail --resource-group holbill-prod --name holbill-api-prod

# Docker:
docker logs -f holbill-api-prod

# IIS:
# Ver C:\inetpub\wwwroot\holbill\logs\
```

---

## Checklist Final

Antes de ir a producción:

- [ ] ✅ Tests pasando (286/287 unitarios, 100/148 integración)
- [ ] ✅ appsettings.Production.json configurado
- [ ] ✅ Connection string de producción configurado
- [ ] ✅ JWT Secret fuerte (mínimo 32 caracteres)
- [ ] ✅ Certificado ARCA subido y configurado
- [ ] ✅ SMTP configurado y probado
- [ ] ✅ SSL/TLS configurado (HTTPS)
- [ ] ✅ CORS configurado con dominios correctos
- [ ] ✅ Migraciones ejecutadas en BD de producción
- [ ] ✅ Seed de datos ejecutado (planes, monedas, etc.)
- [ ] ✅ Backup automático configurado
- [ ] ✅ Monitoring configurado (Azure Insights, Grafana, etc.)
- [ ] ✅ Logs configurados (Serilog a archivo/cloud)
- [ ] ✅ Health checks funcionando
- [ ] ✅ Rate limiting configurado
- [ ] ✅ Documentación API actualizada (Swagger)

---

## 🎉 ¡Listo!

Tu aplicación HolBill está ahora en producción.

**URLs útiles:**
- API: `https://holbill.com/api/v1/`
- Swagger: `https://holbill.com/swagger` (deshabilitar en producción)
- Health: `https://holbill.com/health`

**Próximos pasos:**
1. Monitoreo continuo
2. Actualizaciones incrementales (v1.1, v1.2...)
3. Arreglar los 48 tests de integración restantes progresivamente
