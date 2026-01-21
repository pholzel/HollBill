# HolBill API Dockerfile
# Multi-stage build for optimized image size

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY HolBill.sln .
COPY src/HolBill.Domain/HolBill.Domain.csproj src/HolBill.Domain/
COPY src/HolBill.Application/HolBill.Application.csproj src/HolBill.Application/
COPY src/HolBill.Infrastructure/HolBill.Infrastructure.csproj src/HolBill.Infrastructure/
COPY src/HolBill.Api/HolBill.Api.csproj src/HolBill.Api/

# Restore dependencies
RUN dotnet restore

# Copy source code
COPY src/ src/

# Build and publish
WORKDIR /src/src/HolBill.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Install system dependencies for QRCoder and PDF generation
RUN apt-get update && apt-get install -y \
    libgdiplus \
    libc6-dev \
    libfontconfig1 \
    && rm -rf /var/lib/apt/lists/*

# Create non-root user for security
RUN groupadd -r holbill && useradd -r -g holbill holbill

# Copy published app
COPY --from=build /app/publish .

# Create directories for certificates and logs
RUN mkdir -p /app/certs /app/logs && \
    chown -R holbill:holbill /app

# Switch to non-root user
USER holbill

# Expose port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Entry point
ENTRYPOINT ["dotnet", "HolBill.Api.dll"]
