using AutoMapper;
using HolBill.Application.DTOs.Common;
using HolBill.Application.DTOs.Productos;
using HolBill.Application.Interfaces;
using HolBill.Domain.Entities;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using HolBill.Application.Services.Configuracion;
using Microsoft.Extensions.Logging;
using HolBill.Domain.Enums;

namespace HolBill.Application.Services.Productos;

/// <summary>
/// Servicio para gestión de productos y servicios.
/// </summary>
public class ProductoService : IProductoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ITenantService _tenantService;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductoService> _logger;

    public ProductoService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ITenantService tenantService,
        IMapper mapper,
        ILogger<ProductoService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _tenantService = tenantService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<PaginatedResponse<ProductoListDto>> GetAllAsync(ProductoFilterRequest request, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        var query = _unitOfWork.Productos.Query()
            .Where(p => p.TenantId == tenantId && !p.IsDeleted);

        // Aplicar filtros
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(p =>
                p.Descripcion.ToLower().Contains(search) ||
                (p.Codigo != null && p.Codigo.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(request.Tipo))
        {
            query = query.Where(p => p.Tipo == Enum.Parse<TipoProducto>(request.Tipo));
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(p => p.IsActive == request.IsActive.Value);
        }

        // Contar total
        var totalCount = await Task.FromResult(query.Count());

        // Ordenar y paginar
/*
        var items = query
            .OrderBy(p => p.Descripcion)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();
*/
        var items = await Task.FromResult(query
            .OrderBy(p => p.Descripcion)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList());

        // Obtener monedas
        var monedaIds = items.Select(p => p.MonedaId).Distinct().ToList();
        var monedas = _unitOfWork.Monedas.Query()
            .Where(m => monedaIds.Contains(m.Id))
            .ToDictionary(m => m.Id);

        var dtos = items.Select(p => new ProductoListDto
        {
            Id = p.Id,
            Codigo = p.Codigo,
            Descripcion = p.Descripcion,
            Tipo = p.Tipo.GetDescription(),
            PrecioUnitario = p.PrecioUnitario,
            MonedaCodigo = monedas.TryGetValue(p.MonedaId, out var moneda) ? moneda.Codigo : "ARS",
            UnidadMedida = p.UnidadMedida.ToString(),
            AlicuotaIva = p.AlicuotaIva,
            DescuentoPct = p.DescuentoPct,
            IsActive = p.IsActive
        }).ToList();

        return new PaginatedResponse<ProductoListDto>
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
    public async Task<ProductoDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(id, ct);

        if (producto == null || producto.IsDeleted || producto.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Producto", id);
        }

        var moneda = await _unitOfWork.Monedas.GetByIdAsync(producto.MonedaId, ct);

        var dto = _mapper.Map<ProductoDto>(producto);
        return dto with { MonedaCodigo = moneda?.Codigo ?? "ARS" };
    }

    /// <inheritdoc />
    public async Task<ProductoDto> CreateAsync(CreateProductoRequest request, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        // Verificar límite del plan
        if (!await _tenantService.CanAddProductoAsync(tenantId, ct))
        {
            throw new PlanLimitException("Se alcanzó el límite de productos del plan");
        }

        // Verificar código duplicado si se proporciona
        if (!string.IsNullOrWhiteSpace(request.Codigo))
        {
            if (await _unitOfWork.Productos.ExisteCodigoAsync(tenantId, request.Codigo, null, ct))
            {
                throw new ValidationException("DUPLICATE_CODE", "Ya existe un producto con ese código");
            }
        }

        // Obtener moneda
        Guid monedaId;
        if (request.MonedaId.HasValue)
        {
            var moneda = await _unitOfWork.Monedas.GetByIdAsync(request.MonedaId.Value, ct)
                ?? throw new ValidationException("INVALID_CURRENCY", "Moneda no encontrada");
            monedaId = moneda.Id;
        }
        else
        {
            var monedaDefault = await _unitOfWork.Monedas.GetDefaultAsync(ct)
                ?? throw new DomainException("NO_DEFAULT_CURRENCY", "No hay moneda por defecto configurada");
            monedaId = monedaDefault.Id;
        }

        // Validar Tipo
        if (!Enum.TryParse<TipoProducto>(request.Tipo, out var tipo))
        {
            throw new ValidationException("TIPO_INVALIDO", $"El tipo '{request.Tipo}' no es válido");
        }

        // Validar UnidadMedida
        if (!Enum.TryParse<UnidadMedida>(request.UnidadMedida, out var unidadMedida))
        {
            throw new ValidationException("UNIDAD_MEDIDA_INVALIDA", $"La unidad de medida '{request.UnidadMedida}' no es válida");
        }

        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Codigo = request.Codigo,
            Descripcion = request.Descripcion,
            Tipo = tipo,
            PrecioUnitario = request.PrecioUnitario,
            MonedaId = monedaId,
            UnidadMedida = unidadMedida,
            AlicuotaIva = request.AlicuotaIva,
            DescuentoPct = request.DescuentoPct,
            IsActive = true,
            IsDeleted = false,
            CreatedBy = _currentUser.UserId
        };

        await _unitOfWork.Productos.AddAsync(producto, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Producto creado: {ProductoId}, Tenant: {TenantId}", producto.Id, tenantId);

        return _mapper.Map<ProductoDto>(producto);
    }

    /// <inheritdoc />
    public async Task<ProductoDto> UpdateAsync(Guid id, UpdateProductoRequest request, CancellationToken ct = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(id, ct);

        if (producto == null || producto.IsDeleted || producto.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Producto", id);
        }

        // Verificar código duplicado si cambió
        if (!string.IsNullOrWhiteSpace(request.Codigo) && request.Codigo != producto.Codigo)
        {
            if (await _unitOfWork.Productos.ExisteCodigoAsync(_currentUser.TenantId, request.Codigo, id, ct))
            {
                throw new ValidationException("DUPLICATE_CODE", "Ya existe un producto con ese código");
            }
        }

        // Obtener moneda si se especifica
        if (request.MonedaId.HasValue && request.MonedaId.Value != producto.MonedaId)
        {
            var moneda = await _unitOfWork.Monedas.GetByIdAsync(request.MonedaId.Value, ct)
                ?? throw new ValidationException("INVALID_CURRENCY", "Moneda no encontrada");
            producto.MonedaId = moneda.Id;
        }

        producto.Codigo = request.Codigo;
        producto.Descripcion = request.Descripcion;
        producto.Tipo = Enum.Parse<TipoProducto>(request.Tipo);
        producto.PrecioUnitario = request.PrecioUnitario;
        producto.UnidadMedida = Enum.Parse<UnidadMedida>(request.UnidadMedida);
        producto.AlicuotaIva = request.AlicuotaIva;
        producto.DescuentoPct = request.DescuentoPct;
        producto.UpdatedBy = _currentUser.UserId;
        producto.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Productos.UpdateAsync(producto, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Producto actualizado: {ProductoId}", id);

        return _mapper.Map<ProductoDto>(producto);
    }

    /// <inheritdoc />
    public async Task<ToggleActiveResponse> ToggleActiveAsync(Guid id, CancellationToken ct = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(id, ct);

        if (producto == null || producto.IsDeleted || producto.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Producto", id);
        }

        producto.IsActive = !producto.IsActive;
        producto.UpdatedBy = _currentUser.UserId;
        producto.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Productos.UpdateAsync(producto, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Producto {Action}: {ProductoId}", producto.IsActive ? "activado" : "desactivado", id);

        return new ToggleActiveResponse(producto.Id, producto.IsActive);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(id, ct);

        if (producto == null || producto.IsDeleted || producto.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Producto", id);
        }

        // Verificar si tiene detalles de comprobantes
        var tieneDetalles = await _unitOfWork.Productos.TieneDetallesAsync(id, ct);

        if (tieneDetalles)
        {
            // Soft delete
            producto.IsDeleted = true;
            producto.IsActive = false;
            producto.UpdatedBy = _currentUser.UserId;
            producto.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Productos.UpdateAsync(producto, ct);
            _logger.LogInformation("Producto marcado como eliminado (soft delete): {ProductoId}", id);
        }
        else
        {
            // Eliminar descuentos por cantidad
            var descuentos = await _unitOfWork.DescuentosCantidad.GetByProductoIdAsync(id, ct);
            foreach (var descuento in descuentos)
            {
                await _unitOfWork.DescuentosCantidad.DeleteAsync(descuento, ct);
            }

            // Hard delete
            await _unitOfWork.Productos.DeleteAsync(producto, ct);
            _logger.LogInformation("Producto eliminado: {ProductoId}", id);
        }

        await _unitOfWork.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ProductoListDto>> SearchAsync(string term, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        var productos = await _unitOfWork.Productos.SearchAsync(tenantId, term, null, true, ct);

        return _mapper.Map<IEnumerable<ProductoListDto>>(productos.Take(10));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DescuentoCantidadDto>> GetDescuentosAsync(Guid productoId, CancellationToken ct = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(productoId, ct);

        if (producto == null || producto.IsDeleted || producto.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Producto", productoId);
        }

        var descuentos = await _unitOfWork.DescuentosCantidad.GetByProductoIdAsync(productoId, ct);

        return descuentos.OrderBy(d => d.CantidadMinima)
            .Select(d => new DescuentoCantidadDto(d.Id, d.CantidadMinima, d.DescuentoPct, d.CreatedAt, d.UpdatedAt));
    }

    /// <inheritdoc />
    public async Task<DescuentoCantidadDto> CreateDescuentoAsync(Guid productoId, CreateDescuentoCantidadRequest request, CancellationToken ct = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(productoId, ct);

        if (producto == null || producto.IsDeleted || producto.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Producto", productoId);
        }

        // Verificar que el plan permite descuentos
        if (!await _tenantService.PermiteDescuentosAsync(_currentUser.TenantId, ct))
        {
            throw new PlanLimitException("El plan actual no permite configurar descuentos por cantidad");
        }

        // Verificar duplicado de cantidad
        var existente = await _unitOfWork.DescuentosCantidad.GetByProductoYCantidadAsync(productoId, request.CantidadMinima, ct);
        if (existente != null)
        {
            throw new ValidationException("DUPLICATE_QUANTITY", "Ya existe un descuento para esa cantidad mínima");
        }

        var descuento = new DescuentoCantidad
        {
            Id = Guid.NewGuid(),
            ProductoId = productoId,
            CantidadMinima = request.CantidadMinima,
            DescuentoPct = request.DescuentoPct
        };

        await _unitOfWork.DescuentosCantidad.AddAsync(descuento, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Descuento por cantidad creado para producto: {ProductoId}", productoId);

        return new DescuentoCantidadDto(descuento.Id, descuento.CantidadMinima, descuento.DescuentoPct, descuento.CreatedAt, descuento.UpdatedAt);
    }

    /// <inheritdoc />
    public async Task DeleteDescuentoAsync(Guid productoId, Guid descuentoId, CancellationToken ct = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(productoId, ct);

        if (producto == null || producto.IsDeleted || producto.TenantId != _currentUser.TenantId)
        {
            throw new NotFoundException("Producto", productoId);
        }

        var descuento = await _unitOfWork.DescuentosCantidad.GetByIdAsync(descuentoId, ct);

        if (descuento == null || descuento.ProductoId != productoId)
        {
            throw new NotFoundException("Descuento", descuentoId);
        }

        await _unitOfWork.DescuentosCantidad.DeleteAsync(descuento, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Descuento por cantidad eliminado: {DescuentoId}", descuentoId);
    }
}
