using AutoMapper;
using HolBill.Application.DTOs.Clientes;
using HolBill.Application.DTOs.Common;
using HolBill.Application.Interfaces;
using HolBill.Application.Services.Configuracion;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace HolBill.Application.Services.Clientes;

/// <summary>
/// Servicio para gestión de clientes.
/// </summary>
public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ITenantService _tenantService;
    private readonly IMapper _mapper;
    private readonly ILogger<ClienteService> _logger;

    public ClienteService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ITenantService tenantService,
        IMapper mapper,
        ILogger<ClienteService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _tenantService = tenantService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<PaginatedResponse<ClienteListDto>> GetAllAsync(ClienteFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        var query = _unitOfWork.Clientes.Query()
            .Where(c => c.TenantId == tenantId && !c.IsDeleted);

        // Aplicar filtros
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(c =>
                c.RazonSocial.ToLower().Contains(search) ||
                c.NumeroDocumento.Contains(search) ||
                (c.Email != null && c.Email.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(request.CondicionIva))
        {
            if (Enum.TryParse<CondicionIva>(request.CondicionIva, out var condicion))
            {
                query = query.Where(c => c.CondicionIva == condicion);
            }
        }

        // Por defecto solo mostrar activos, a menos que explícitamente se pidan inactivos
        if (request.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == request.IsActive.Value);
        }
        else
        {
            query = query.Where(c => c.IsActive);
        }

        // Contar total
        //var totalCount = query.Count();
        var totalCount = await Task.FromResult(query.Count());

        // Ordenar y paginar
        var items = query
            .OrderBy(c => c.RazonSocial)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var dtos = _mapper.Map<List<ClienteListDto>>(items);

        return new PaginatedResponse<ClienteListDto>
        {
            Data = dtos,
            Pagination = new PaginationInfo
            {
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                TotalCount = totalCount
            }
        };
    }

    /// <inheritdoc />
    public async Task<ClienteDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id, ct);

        if (cliente == null || cliente.IsDeleted || cliente.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Cliente", id);
        }

        return _mapper.Map<ClienteDto>(cliente);
    }

    /// <inheritdoc />
    public async Task<ClienteDto> CreateAsync(CreateClienteRequest request, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        // Verificar límite del plan
        if (!await _tenantService.CanAddClienteAsync(tenantId, ct))
        {
            throw new PlanLimitException("Se alcanzó el límite de clientes del plan");
        }

        // Verificar duplicado
        if (await _unitOfWork.Clientes.ExisteDocumentoAsync(tenantId, request.TipoDocumento.FromDescription<TipoDocumento>(), request.NumeroDocumento, null, ct))
        {
            throw new ValidationException("DUPLICATE_DOCUMENT", "Ya existe un cliente con ese documento");
        }

        // Validar CondicionIva
        if (string.IsNullOrWhiteSpace(request.CondicionIva))
        {
            throw new ValidationException("CONDICION_IVA_REQUIRED", "La condición de IVA es requerida");
        }

        var cliente = new Cliente
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            TipoDocumento = request.TipoDocumento.FromDescription<TipoDocumento>(),
            NumeroDocumento = request.NumeroDocumento,
            RazonSocial = request.RazonSocial,
            CondicionIva = Enum.Parse<CondicionIva>(request.CondicionIva),
            Domicilio = request.Domicilio,
            Localidad = request.Localidad,
            Provincia = request.Provincia,
            CodigoPostal = request.CodigoPostal,
            Email = request.Email,
            Telefono = request.Telefono,
            DescuentoPct = request.DescuentoPct,
            Notas = request.Notas,
            IsActive = true,
            IsDeleted = false,
            CreatedBy = _currentUser.UserId
        };

        await _unitOfWork.Clientes.AddAsync(cliente, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Cliente creado: {ClienteId}, Tenant: {TenantId}", cliente.Id, tenantId);

        return _mapper.Map<ClienteDto>(cliente);
    }

    /// <inheritdoc />
    public async Task<ClienteDto> UpdateAsync(Guid id, UpdateClienteRequest request, CancellationToken ct = default)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id, ct);

        if (cliente == null || cliente.IsDeleted || cliente.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Cliente", id);
        }

        // Verificar duplicado si cambió el documento
        if (request.TipoDocumento.FromDescription<TipoDocumento>() != cliente.TipoDocumento || request.NumeroDocumento != cliente.NumeroDocumento)
        {
            if (await _unitOfWork.Clientes.ExisteDocumentoAsync(
                _currentUser.TenantId, request.TipoDocumento.FromDescription<TipoDocumento>(), request.NumeroDocumento, id, ct))
            {
                throw new ValidationException("DUPLICATE_DOCUMENT", "Ya existe un cliente con ese documento");
            }
        }

        cliente.TipoDocumento = request.TipoDocumento.FromDescription<TipoDocumento>();
        cliente.NumeroDocumento = request.NumeroDocumento;
        cliente.RazonSocial = request.RazonSocial;
        cliente.CondicionIva = Enum.Parse<CondicionIva>(request.CondicionIva);
        cliente.Domicilio = request.Domicilio;
        cliente.Localidad = request.Localidad;
        cliente.Provincia = request.Provincia;
        cliente.CodigoPostal = request.CodigoPostal;
        cliente.Email = request.Email;
        cliente.Telefono = request.Telefono;
        cliente.DescuentoPct = request.DescuentoPct;
        cliente.Notas = request.Notas;
        cliente.UpdatedBy = _currentUser.UserId;
        cliente.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Clientes.UpdateAsync(cliente, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Cliente actualizado: {ClienteId}", id);

        return _mapper.Map<ClienteDto>(cliente);
    }

    /// <inheritdoc />
    public async Task<ToggleActiveResponse> ToggleActiveAsync(Guid id, CancellationToken ct = default)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id, ct);

        if (cliente == null || cliente.IsDeleted || cliente.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Cliente", id);
        }

        cliente.IsActive = !cliente.IsActive;
        cliente.UpdatedBy = _currentUser.UserId;
        cliente.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Clientes.UpdateAsync(cliente, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Cliente {Action}: {ClienteId}", cliente.IsActive ? "activado" : "desactivado", id);

        return new ToggleActiveResponse(cliente.Id, cliente.IsActive);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id, ct);

        if (cliente == null || cliente.IsDeleted || cliente.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Cliente", id);
        }

        // Verificar si tiene comprobantes asociados
        var tieneComprobantes = await _unitOfWork.Clientes.TieneComprobantesAsync(id, ct);

        if (tieneComprobantes)
        {
            // Soft delete
            cliente.IsDeleted = true;
            cliente.IsActive = false;
            cliente.UpdatedBy = _currentUser.UserId;
            cliente.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Clientes.UpdateAsync(cliente, ct);
            _logger.LogInformation("Cliente marcado como eliminado (soft delete): {ClienteId}", id);
        }
        else
        {
            // Hard delete
            await _unitOfWork.Clientes.DeleteAsync(cliente, ct);
            _logger.LogInformation("Cliente eliminado: {ClienteId}", id);
        }

        await _unitOfWork.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ClienteListDto>> SearchAsync(string term, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        // Solo devolver clientes activos en la búsqueda
        var clientes = await _unitOfWork.Clientes.SearchAsync(tenantId, term, null, true, ct);

        return _mapper.Map<IEnumerable<ClienteListDto>>(clientes.Take(10));
    }
}
