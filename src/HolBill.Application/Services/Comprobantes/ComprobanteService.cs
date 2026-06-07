using AutoMapper;
using HolBill.Application.DTOs.Common;
using HolBill.Application.DTOs.Comprobantes;
using HolBill.Application.Interfaces;
using HolBill.Application.Interfaces.External;
using HolBill.Application.Services.Configuracion;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace HolBill.Application.Services.Comprobantes;

public class ComprobanteService : IComprobanteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ITenantService _tenantService;
    private readonly IArcaService _arcaService;
    private readonly IPdfService _pdfService;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;
    private readonly ILogger<ComprobanteService> _logger;

    public ComprobanteService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ITenantService tenantService,
        IArcaService arcaService,
        IPdfService pdfService,
        IEmailService emailService,
        IMapper mapper,
        ILogger<ComprobanteService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _tenantService = tenantService;
        _arcaService = arcaService;
        _pdfService = pdfService;
        _emailService = emailService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PaginatedResponse<ComprobanteListDto>> GetAllAsync(
        ComprobanteFilterRequest request, CancellationToken ct = default)
    {
        var query = _unitOfWork.Comprobantes.Query()
            .Where(c => c.TenantId == _currentUser.TenantId);

        // Filtro de archivados (por defecto ocultar archivados)
        if (!request.IncluirArchivados)
            query = query.Where(c => !c.IsArchivado);

        if (request.ClienteId.HasValue)
            query = query.Where(c => c.ClienteId == request.ClienteId);

        if (!string.IsNullOrEmpty(request.Tipo))
            query = query.Where(c => c.TipoComprobante == Enum.Parse<TipoComprobante>(request.Tipo));

        if (!string.IsNullOrEmpty(request.Estado))
            query = query.Where(c => c.Estado == Enum.Parse<EstadoComprobante>(request.Estado));

        if (request.FechaDesde.HasValue)
            query = query.Where(c => c.Fecha >= request.FechaDesde);

        if (request.FechaHasta.HasValue)
            query = query.Where(c => c.Fecha <= request.FechaHasta);

        // Vigentes = tiene saldo pendiente > 0 (facturas emitidas/enviadas que no están totalmente anuladas)
        if (request.SoloVigentes == true)
            query = query.Where(c =>
                (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA) &&
                (c.TipoComprobante == TipoComprobante.FA ||
                 c.TipoComprobante == TipoComprobante.FB ||
                 c.TipoComprobante == TipoComprobante.FC) &&
                c.SaldoPendiente > 0);

        // Anuladas = facturas emitidas/enviadas con saldo pendiente = 0 (totalmente anuladas por NC)
        if (request.SoloAnuladas == true)
            query = query.Where(c =>
                (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA) &&
                (c.TipoComprobante == TipoComprobante.FA ||
                 c.TipoComprobante == TipoComprobante.FB ||
                 c.TipoComprobante == TipoComprobante.FC) &&
                c.SaldoPendiente == 0);

        var totalCount = await Task.FromResult(query.Count());

        var items = query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        // Obtener IDs de facturas (no NC/ND) emitidas/enviadas para consultar sus NC/ND reales
        var facturaIds = items
            .Where(c => !c.EsNotaCreditoDebito &&
                       (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA))
            .Select(c => c.Id)
            .ToList();

        // Consulta eficiente: obtener totales de NC/ND para todas las facturas de una sola vez
        var totalesNotas = await _unitOfWork.Comprobantes.GetTotalesNotasAsync(facturaIds, ct);

        // Obtener información de facturas asociadas para remitos
        var remitoIds = items
            .Where(c => c.TipoComprobante == TipoComprobante.RX && c.FacturaId != null)
            .Select(c => c.FacturaId!.Value)
            .Distinct()
            .ToList();

        var facturasInfo = remitoIds.Any()
            ? _unitOfWork.Comprobantes.Query()
                .Where(f => remitoIds.Contains(f.Id))
                .Select(f => new { f.Id, f.NumeroFormateado })
                .ToList()
                .ToDictionary(f => f.Id, f => f.NumeroFormateado)
            : new Dictionary<Guid, string>();

        // Mapear y calcular propiedades adicionales
        var dtos = items.Select(c =>
        {
            var esEmitidaOEnviada = c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA;
            var esFactura = !c.EsNotaCreditoDebito;

            // Obtener totales reales de NC/ND desde la consulta
            var tieneNotasReales = totalesNotas.TryGetValue(c.Id, out var totales);
            var totalNC = tieneNotasReales ? totales.TotalNC : 0;
            var totalND = tieneNotasReales ? totales.TotalND : 0;

            // Obtener número formateado de la factura si es un remito facturado
            var facturaNumeroFormateado = c.FacturaId.HasValue && facturasInfo.TryGetValue(c.FacturaId.Value, out var numero)
                ? numero
                : null;

            return new ComprobanteListDto
            {
                Id = c.Id,
                TipoComprobante = c.TipoComprobante.ToString(),
                NumeroComprobante = c.NumeroComprobante,
                NumeroFormateado = c.NumeroFormateado,
                Fecha = c.Fecha,
                ClienteRazonSocial = c.ClienteRazonSocial,
                Total = c.Total,
                Estado = c.Estado.ToString(),
                CAE = c.CAE,
                SaldoPendiente = c.SaldoPendiente,
                // Solo mostrar estado de anulación para facturas emitidas/enviadas con NC realmente existentes
                EstaTotalmenteAnulada = esEmitidaOEnviada && esFactura && c.SaldoPendiente == 0 && totalNC > 0,
                TieneAnulacionParcial = esEmitidaOEnviada && esFactura && totalNC > 0 && c.SaldoPendiente > 0,
                IsArchivado = c.IsArchivado,
                FacturaId = c.FacturaId,
                FacturaNumeroFormateado = facturaNumeroFormateado
            };
        }).ToList();

        return new PaginatedResponse<ComprobanteListDto>
        {
            Data = dtos,
            Pagination = new PaginationInfo
            {
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize),
                TotalCount = totalCount
            }
        };
    }

    public async Task<ComprobanteDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        // Usar el nuevo método que incluye las notas relacionadas
        var comprobante = await _unitOfWork.Comprobantes.GetWithNotasRelacionadasAsync(id, ct);

        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        var dto = _mapper.Map<ComprobanteDto>(comprobante);

        // Agregar SaldoPendiente, IsArchivado y FacturaId
        dto = dto with
        {
            SaldoPendiente = comprobante.SaldoPendiente,
            IsArchivado = comprobante.IsArchivado,
            FacturaId = comprobante.FacturaId
        };

        // Calcular situación fiscal si es una factura (no NC/ND) y está emitida/enviada
        var esFactura = !comprobante.EsNotaCreditoDebito;
        var esEmitidaOEnviada = comprobante.Estado == EstadoComprobante.EMITIDA ||
                                comprobante.Estado == EstadoComprobante.ENVIADA;

        if (esFactura && esEmitidaOEnviada)
        {
            // Calcular situación fiscal usando las notas ya cargadas
            var notasCredito = comprobante.ComprobantesRelacionados
                .Where(c => c.TipoComprobante.ToString().StartsWith("NC"))
                .ToList();

            var notasDebito = comprobante.ComprobantesRelacionados
                .Where(c => c.TipoComprobante.ToString().StartsWith("ND"))
                .ToList();

            // Solo agregar SituacionFiscal si hay notas asociadas
            if (notasCredito.Any() || notasDebito.Any())
            {
                dto = dto with
                {
                    SituacionFiscal = new SituacionFiscalDto
                    {
                        TotalOriginal = comprobante.Total,
                        TotalNotasCredito = notasCredito.Sum(nc => nc.Total),
                        TotalNotasDebito = notasDebito.Sum(nd => nd.Total),
                        SaldoPendiente = comprobante.SaldoPendiente,
                        NotasCredito = notasCredito.Select(nc => new NotaAsociadaDto
                        {
                            Id = nc.Id,
                            TipoComprobante = nc.TipoComprobante.ToString(),
                            NumeroFormateado = nc.NumeroFormateado,
                            Fecha = nc.Fecha,
                            Total = nc.Total,
                            Observaciones = nc.Observaciones
                        }).ToList(),
                        NotasDebito = notasDebito.Select(nd => new NotaAsociadaDto
                        {
                            Id = nd.Id,
                            TipoComprobante = nd.TipoComprobante.ToString(),
                            NumeroFormateado = nd.NumeroFormateado,
                            Fecha = nd.Fecha,
                            Total = nd.Total,
                            Observaciones = nd.Observaciones
                        }).ToList()
                    }
                };
            }
        }

        // ✅ MEJORA: Cargar remitos asociados si es una factura que incluye remitos
        if (esFactura && esEmitidaOEnviada)
        {
            var remitosAsociados = _unitOfWork.Comprobantes.Query()
                .Where(r => r.TipoComprobante == Domain.Enums.TipoComprobante.RX && r.FacturaId == id)
                .Select(r => new RemitoAsociadoDto
                {
                    Id = r.Id,
                    NumeroFormateado = r.NumeroFormateado,
                    Fecha = r.Fecha,
                    Total = r.Total,
                    Observaciones = r.Observaciones
                })
                .ToList();

            if (remitosAsociados.Any())
            {
                dto = dto with { RemitosAsociados = remitosAsociados };
            }
        }

        return dto;
    }

    public async Task<ComprobanteEmitidoResponse> EmitirAsync(EmitirComprobanteRequest request, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        // Obtener tenant y punto de venta
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(tenantId, ct)
            ?? throw new NotFoundException("Tenant", tenantId);
            
        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(request.PuntoVentaId, ct)
            ?? throw new NotFoundException("PuntoVenta", request.PuntoVentaId);

        // Determinar tipo de comprobante y obtener datos del cliente
        Cliente? cliente = null;
        string clienteTipoDoc;
        string clienteNumeroDoc;
        string clienteRazonSocial;
        CondicionIva clienteCondicionIva;
        string? clienteDomicilio;

        if (request.ClienteId.HasValue)
        {
            cliente = await _unitOfWork.Clientes.GetByIdAsync(request.ClienteId.Value, ct)
                ?? throw new NotFoundException("Cliente", request.ClienteId.Value);
            
            clienteTipoDoc = cliente.TipoDocumento.GetDescription();
            clienteNumeroDoc = cliente.NumeroDocumento;
            clienteRazonSocial = cliente.RazonSocial;
            clienteCondicionIva = cliente.CondicionIva;
            clienteDomicilio = cliente.Domicilio;
        }
        else if (request.ClienteOcasional != null)
        {
            clienteTipoDoc = request.ClienteOcasional.TipoDocumento;
            clienteNumeroDoc = request.ClienteOcasional.NumeroDocumento;
            clienteRazonSocial = request.ClienteOcasional.RazonSocial;
            clienteCondicionIva = Enum.Parse<CondicionIva>(request.ClienteOcasional.CondicionIva);
            clienteDomicilio = request.ClienteOcasional.Domicilio;

            // Si se indica guardar el cliente, crearlo en el catálogo
            if (request.ClienteOcasional.GuardarCliente)
            {
                try
                {
                    // Verificar que no exista ya un cliente con ese documento
                    var tipoDocEnum = clienteTipoDoc.FromDescription<TipoDocumento>();
                    var existeCliente = await _unitOfWork.Clientes.ExisteDocumentoAsync(
                        tenantId, tipoDocEnum, clienteNumeroDoc, null, ct);

                    if (!existeCliente)
                    {
                        // Verificar límite del plan
                        if (await _tenantService.CanAddClienteAsync(tenantId, ct))
                        {
                            var nuevoCliente = new Cliente
                            {
                                Id = Guid.NewGuid(),
                                TenantId = tenantId,
                                TipoDocumento = tipoDocEnum,
                                NumeroDocumento = clienteNumeroDoc,
                                RazonSocial = clienteRazonSocial,
                                CondicionIva = clienteCondicionIva,
                                Domicilio = clienteDomicilio,
                                IsActive = true,
                                IsDeleted = false,
                                CreatedBy = _currentUser.UserId
                            };

                            await _unitOfWork.Clientes.AddAsync(nuevoCliente, ct);
                            await _unitOfWork.SaveChangesAsync(ct);

                            // Usar el ID del cliente creado para el comprobante
                            request = request with { ClienteId = nuevoCliente.Id };
                            cliente = nuevoCliente;

                            _logger.LogInformation(
                                "Cliente ocasional guardado automáticamente: {ClienteId} - {RazonSocial}",
                                nuevoCliente.Id, nuevoCliente.RazonSocial);
                        }
                        else
                        {
                            _logger.LogWarning(
                                "No se pudo guardar cliente ocasional: límite del plan alcanzado");
                        }
                    }
                    else
                    {
                        _logger.LogInformation(
                            "Cliente ocasional ya existe en el catálogo: {NumeroDocumento}",
                            clienteNumeroDoc);
                    }
                }
                catch (Exception ex)
                {
                    // No fallar la emisión si hay error al guardar el cliente
                    _logger.LogError(ex,
                        "Error guardando cliente ocasional, continuando con emisión: {RazonSocial}",
                        clienteRazonSocial);
                }
            }
        }
        else
        {
            throw new ValidationException("CLIENTE_REQUIRED", "Debe especificar un cliente o cliente ocasional");
        }

        // Determinar tipo de comprobante
        // Si viene TipoComprobante en el request (para NC/ND/Remito), usarlo
        TipoComprobante tipoComprobante;
        if (!string.IsNullOrEmpty(request.TipoComprobante))
        {
            tipoComprobante = Enum.Parse<TipoComprobante>(request.TipoComprobante);
        }
        else
        {
            tipoComprobante = DeterminarTipoComprobante(tenant.CondicionIva, clienteCondicionIva);
        }

        // Calcular totales
        var (subtotal, totalIva, total) = CalcularTotales(request.Detalles, tipoComprobante);

        // Antes de crear el comprobante, validar:
        if (string.IsNullOrWhiteSpace(clienteNumeroDoc))
        {
            throw new ValidationException("DOCUMENTO_REQUIRED", 
                "El número de documento del cliente es requerido");
        }

        // Crear comprobante
        var comprobante = new Comprobante
        {
            TenantId = tenantId,
            PuntoVentaId = request.PuntoVentaId,
            ClienteId = request.ClienteId,
            TipoComprobante = tipoComprobante,
            Fecha = request.Fecha,
            ClienteTipoDoc = clienteTipoDoc.FromDescription<TipoDocumento>(),
            ClienteNumeroDoc = clienteNumeroDoc,
            ClienteRazonSocial = clienteRazonSocial,
            ClienteCondicionIva = clienteCondicionIva,
            ClienteDomicilio = clienteDomicilio,
            MonedaId = request.MonedaId ?? await GetDefaultMonedaIdAsync(ct),
            TipoCambio = request.TipoCambio,
            Subtotal = subtotal,
            TotalIva = totalIva,
            Total = total,
            SaldoPendiente = total, // Inicializar saldo pendiente = total
            Observaciones = request.Observaciones,
            Estado = EstadoComprobante.BORRADOR,
            ComprobanteRelId = request.ComprobanteRelId // Para NC/ND
        };

        // Agregar detalles
        var orden = 1;
        foreach (var detalle in request.Detalles)
        {
            // Parsear UnidadMedida: primero intenta como enum name, luego como descripción
            UnidadMedida unidadMedida = UnidadMedida.UN;
            if (!string.IsNullOrWhiteSpace(detalle.UnidadMedida))
            {
                if (Enum.TryParse<UnidadMedida>(detalle.UnidadMedida, true, out var unidadParsed))
                {
                    unidadMedida = unidadParsed;
                }
                else
                {
                    unidadMedida = detalle.UnidadMedida.FromDescription<UnidadMedida>();
                }
            }

            var comprobanteDetalle = new ComprobanteDetalle
            {
                Orden = orden++,
                ProductoId = detalle.ProductoId,
                Codigo = detalle.Codigo,
                Descripcion = detalle.Descripcion!,
                Cantidad = detalle.Cantidad,
                UnidadMedida = unidadMedida,
                PrecioUnitario = detalle.PrecioUnitario,
                DescuentoPct = detalle.DescuentoPct ?? 0,
                AlicuotaIva = detalle.AlicuotaIva ?? 21m
            };
            
            // Calcular subtotal y montos de la línea
            var subtotalLinea = detalle.Cantidad * detalle.PrecioUnitario * (1 - comprobanteDetalle.DescuentoPct / 100);
            comprobanteDetalle.Subtotal = subtotalLinea;
            comprobanteDetalle.MontoIva = tipoComprobante.ToString().EndsWith("A") 
                ? subtotalLinea * comprobanteDetalle.AlicuotaIva / 100 
                : 0;
            comprobanteDetalle.Total = subtotalLinea + comprobanteDetalle.MontoIva;
            
            comprobante.Detalles.Add(comprobanteDetalle);
        }

        await _unitOfWork.Comprobantes.AddAsync(comprobante, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        // Procesar según tipo de comprobante
        if (tipoComprobante == TipoComprobante.RX)
        {
            // REMITO: No requiere CAE, asignar número propio y marcar como emitido
            var siguienteNumero = await _unitOfWork.SecuenciasComprobante.GetNextNumeroAsync(
                request.PuntoVentaId, tipoComprobante, ct);

            comprobante.NumeroComprobante = siguienteNumero;
            comprobante.Estado = EstadoComprobante.EMITIDA; // Los remitos no necesitan CAE, se emiten directamente
            comprobante.CAE = null; // Los remitos NO tienen CAE
            comprobante.CAEVencimiento = null;

            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Remito emitido sin CAE: {NumeroFormateado}",
                FormatearNumeroComprobante(tipoComprobante, puntoVenta.Numero, siguienteNumero));
        }
        else
        {
            // FACTURAS/NC/ND: Emitir con ARCA
            try
            {
                var comprobanteArca = MapToComprobanteParaEmitir(comprobante);
                var resultado = await _arcaService.EmitirComprobanteAsync(tenantId, comprobanteArca, ct);

                if (resultado.Exitoso)
                {
                    comprobante.NumeroComprobante = resultado.NumeroComprobante;
                    comprobante.CAE = resultado.CAE;
                    comprobante.CAEVencimiento = resultado.CAEVencimiento.HasValue ? DateOnly.FromDateTime(resultado.CAEVencimiento.Value) : null;
                    comprobante.Estado = EstadoComprobante.EMITIDA;

                    // Si es NC/ND, actualizar el saldo del comprobante relacionado
                    if (request.ComprobanteRelId.HasValue && comprobante.EsNotaCreditoDebito)
                    {
                        await ActualizarSaldoComprobanteRelacionadoAsync(
                            request.ComprobanteRelId.Value,
                            comprobante.Total,
                            comprobante.TipoComprobante.ToString().StartsWith("NC"),
                            ct);
                    }

                    // Si se especificaron remitos, asociarlos a esta factura
                    if (request.RemitoIds != null && request.RemitoIds.Any())
                    {
                        await _unitOfWork.Comprobantes.ActualizarFacturaIdAsync(
                            request.RemitoIds,
                            comprobante.Id,
                            ct);

                        _logger.LogInformation(
                            "Asociados {Count} remitos a factura {FacturaId}",
                            request.RemitoIds.Count(),
                            comprobante.Id);
                    }
                }
                else
                {
                    comprobante.Estado = EstadoComprobante.ERROR;
                    comprobante.ErrorMensaje = resultado.ErrorMensaje;
                }

                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error emitiendo comprobante con ARCA");
                comprobante.Estado = EstadoComprobante.ERROR;
                comprobante.ErrorMensaje = ex.Message;
                await _unitOfWork.SaveChangesAsync(ct);
            }
        }

        return new ComprobanteEmitidoResponse(
            comprobante.Id,
            comprobante.TipoComprobante.ToString(),
            comprobante.NumeroComprobante.HasValue ? comprobante.NumeroComprobante.Value : 0,
            FormatearNumeroComprobante(comprobante.TipoComprobante, puntoVenta.Numero, comprobante.NumeroComprobante),
            comprobante.Fecha,
            comprobante.Total,
            comprobante.CAE,
            comprobante.CAEVencimiento,
            comprobante.Estado.ToString(),
            $"/comprobantes/{comprobante.Id}/pdf");
    }

    public async Task<byte[]> GetPdfAsync(Guid id, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetWithDetallesAsync(id, ct);
        
        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        var pdfData = MapToComprobantePdfData(comprobante);
        return await _pdfService.GenerarComprobantePdfAsync(pdfData, ct);
    }

    public async Task<EnviarEmailResponse> EnviarEmailAsync(
        Guid id, EnviarEmailRequest? request = null, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(id, ct);
        
        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        if (comprobante.Estado == EstadoComprobante.BORRADOR || comprobante.Estado == EstadoComprobante.ERROR)
            throw new ValidationException("INVALID_STATE", "No se puede enviar un comprobante en estado borrador o error");

        var email = request?.Email ?? comprobante.Cliente?.Email;
        if (string.IsNullOrEmpty(email))
            throw new ValidationException("EMAIL_REQUIRED", "No se especificó email y el cliente no tiene email registrado");

        var pdfData = MapToComprobantePdfData(comprobante);
        var pdf = await _pdfService.GenerarComprobantePdfAsync(pdfData, ct);
        
        await _emailService.EnviarComprobanteAsync(email, comprobante.ClienteRazonSocial, comprobante.TipoComprobante.GetDescription(), comprobante.NumeroComprobante.ToString()??"", pdf, request?.Mensaje, ct);

        comprobante.Estado = EstadoComprobante.ENVIADA;
        await _unitOfWork.SaveChangesAsync(ct);

        return new EnviarEmailResponse("Email enviado correctamente", "ENVIADA");
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(id, ct);

        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        // Validar condiciones de eliminación
        if (comprobante.TipoComprobante == TipoComprobante.RX)
        {
            // REMITOS: Se pueden eliminar solo si no están facturados
            if (comprobante.FacturaId.HasValue)
            {
                throw new ValidationException(
                    "REMITO_FACTURADO",
                    "No se puede eliminar el remito porque ya fue facturado");
            }
            // Los remitos emitidos se pueden eliminar si no están facturados
        }
        else
        {
            // FACTURAS/NC/ND: Solo se pueden eliminar si están en BORRADOR
            if (comprobante.Estado != EstadoComprobante.BORRADOR)
            {
                throw new ValidationException(
                    "INVALID_STATE",
                    "Solo se pueden eliminar comprobantes en estado BORRADOR");
            }
        }

        await _unitOfWork.Comprobantes.DeleteAsync(comprobante, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Comprobante eliminado: {Tipo} {NumeroFormateado}",
            comprobante.TipoComprobante,
            FormatearNumeroComprobante(
                comprobante.TipoComprobante,
                comprobante.PuntoVenta?.Numero ?? 0,
                comprobante.NumeroComprobante));
    }

    /// <inheritdoc />
    public async Task<ComprobanteEmitidoResponse> ReintentarEmisionAsync(Guid id, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetWithDetallesAsync(id, ct);

        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        if (comprobante.Estado != EstadoComprobante.ERROR)
            throw new ValidationException("INVALID_STATE", "Solo se pueden reintentar comprobantes en estado ERROR");

        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(comprobante.PuntoVentaId, ct)
            ?? throw new NotFoundException("PuntoVenta", comprobante.PuntoVentaId);

        // Limpiar error anterior
        comprobante.ErrorMensaje = null;

        // Reintentar emisión con ARCA
        try
        {
            var comprobanteArca = MapToComprobanteParaEmitir(comprobante);
            var resultado = await _arcaService.EmitirComprobanteAsync(comprobante.TenantId, comprobanteArca, ct);

            if (resultado.Exitoso)
            {
                comprobante.NumeroComprobante = resultado.NumeroComprobante;
                comprobante.CAE = resultado.CAE;
                comprobante.CAEVencimiento = resultado.CAEVencimiento.HasValue
                    ? DateOnly.FromDateTime(resultado.CAEVencimiento.Value)
                    : null;
                comprobante.Estado = EstadoComprobante.EMITIDA;
                comprobante.IsArchivado = false; // Desarchivar si estaba archivado

                // Si es NC/ND, actualizar el saldo del comprobante relacionado
                if (comprobante.ComprobanteRelId.HasValue && comprobante.EsNotaCreditoDebito)
                {
                    await ActualizarSaldoComprobanteRelacionadoAsync(
                        comprobante.ComprobanteRelId.Value,
                        comprobante.Total,
                        comprobante.TipoComprobante.ToString().StartsWith("NC"),
                        ct);
                }

                _logger.LogInformation("Comprobante {Id} reemitido exitosamente", id);
            }
            else
            {
                comprobante.Estado = EstadoComprobante.ERROR;
                comprobante.ErrorMensaje = resultado.ErrorMensaje;
                _logger.LogWarning("Reintento de emisión falló para comprobante {Id}: {Error}", id, resultado.ErrorMensaje);
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reintentando emisión de comprobante {Id}", id);
            comprobante.Estado = EstadoComprobante.ERROR;
            comprobante.ErrorMensaje = ex.Message;
            await _unitOfWork.SaveChangesAsync(ct);
        }

        return new ComprobanteEmitidoResponse(
            comprobante.Id,
            comprobante.TipoComprobante.ToString(),
            comprobante.NumeroComprobante.HasValue ? comprobante.NumeroComprobante.Value : 0,
            FormatearNumeroComprobante(comprobante.TipoComprobante, puntoVenta.Numero, comprobante.NumeroComprobante),
            comprobante.Fecha,
            comprobante.Total,
            comprobante.CAE,
            comprobante.CAEVencimiento,
            comprobante.Estado.ToString(),
            $"/comprobantes/{comprobante.Id}/pdf");
    }

    private TipoComprobante DeterminarTipoComprobante(CondicionIva emisor, CondicionIva receptor)
    {
        return (emisor, receptor) switch
        {
            (CondicionIva.RI, CondicionIva.RI) => TipoComprobante.FA,
            (CondicionIva.RI, _) => TipoComprobante.FB,
            (CondicionIva.MO, _) => TipoComprobante.FC,
            (CondicionIva.EX, _) => TipoComprobante.FC,
            _ => TipoComprobante.FC
        };
    }

    private (decimal subtotal, decimal totalIva, decimal total) CalcularTotales(
        IEnumerable<EmitirDetalleRequest> detalles, TipoComprobante tipo)
    {
        decimal subtotal = 0;
        decimal totalIva = 0;

        foreach (var detalle in detalles)
        {
            var subtotalLinea = detalle.Cantidad * detalle.PrecioUnitario * (1 - (detalle.DescuentoPct ?? 0) / 100);
            subtotal += subtotalLinea;
            
            if (tipo.ToString().EndsWith("A"))
            {
                totalIva += subtotalLinea * (detalle.AlicuotaIva ?? 21) / 100;
            }
        }

        return (subtotal, totalIva, subtotal + totalIva);
    }

    private string FormatearNumeroComprobante(TipoComprobante tipo, int puntoVenta, long? numero)
    {
        var letra = tipo.ToString().Last();
        return $"{letra} {puntoVenta:D4}-{numero:D8}";
    }

    private async Task<Guid> GetDefaultMonedaIdAsync(CancellationToken ct)
    {
        var moneda = await Task.FromResult(_unitOfWork.Monedas.Query().FirstOrDefault(m => m.IsDefault));
        return moneda?.Id ?? throw new ValidationException("MONEDA_NOT_FOUND", "No se encontró moneda por defecto");
    }

    /// <inheritdoc />
    public async Task ArchivarErrorAsync(Guid id, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(id, ct);

        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        if (comprobante.Estado != EstadoComprobante.ERROR)
            throw new ValidationException("INVALID_STATE", "Solo se pueden archivar comprobantes en estado ERROR");

        comprobante.IsArchivado = true;
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Comprobante {Id} archivado", id);
    }

    /// <inheritdoc />
    public async Task DesarchivarErrorAsync(Guid id, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(id, ct);

        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        if (comprobante.Estado != EstadoComprobante.ERROR)
            throw new ValidationException("INVALID_STATE", "Solo se pueden desarchivar comprobantes en estado ERROR");

        comprobante.IsArchivado = false;
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Comprobante {Id} desarchivado", id);
    }

    /// <inheritdoc />
    public async Task<SituacionFiscalDto?> GetSituacionFiscalAsync(Guid comprobanteId, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(comprobanteId, ct);

        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            return null;

        // Buscar NC/ND asociadas a este comprobante
        var notasAsociadas = _unitOfWork.Comprobantes.Query()
            .Where(c => c.ComprobanteRelId == comprobanteId &&
                       c.Estado != EstadoComprobante.BORRADOR &&
                       c.Estado != EstadoComprobante.ERROR)
            .ToList();

        var notasCredito = notasAsociadas
            .Where(c => c.TipoComprobante.ToString().StartsWith("NC"))
            .ToList();

        var notasDebito = notasAsociadas
            .Where(c => c.TipoComprobante.ToString().StartsWith("ND"))
            .ToList();

        // Si no tiene notas, retornar null
        if (!notasCredito.Any() && !notasDebito.Any())
            return null;

        return new SituacionFiscalDto
        {
            TotalOriginal = comprobante.Total,
            TotalNotasCredito = notasCredito.Sum(nc => nc.Total),
            TotalNotasDebito = notasDebito.Sum(nd => nd.Total),
            SaldoPendiente = comprobante.SaldoPendiente,
            NotasCredito = notasCredito.Select(nc => new NotaAsociadaDto
            {
                Id = nc.Id,
                TipoComprobante = nc.TipoComprobante.ToString(),
                NumeroFormateado = nc.NumeroFormateado,
                Fecha = nc.Fecha,
                Total = nc.Total,
                Observaciones = nc.Observaciones
            }).ToList(),
            NotasDebito = notasDebito.Select(nd => new NotaAsociadaDto
            {
                Id = nd.Id,
                TipoComprobante = nd.TipoComprobante.ToString(),
                NumeroFormateado = nd.NumeroFormateado,
                Fecha = nd.Fecha,
                Total = nd.Total,
                Observaciones = nd.Observaciones
            }).ToList()
        };
    }

    /// <summary>
    /// Actualiza el saldo pendiente del comprobante relacionado cuando se emite una NC/ND
    /// </summary>
    private async Task ActualizarSaldoComprobanteRelacionadoAsync(
        Guid comprobanteRelId,
        decimal monto,
        bool esNotaCredito,
        CancellationToken ct)
    {
        var comprobanteOriginal = await _unitOfWork.Comprobantes.GetByIdAsync(comprobanteRelId, ct);

        if (comprobanteOriginal == null)
        {
            _logger.LogWarning("No se encontró el comprobante relacionado {Id} para actualizar saldo", comprobanteRelId);
            return;
        }

        if (esNotaCredito)
        {
            comprobanteOriginal.SaldoPendiente -= monto;
            // Asegurar que no quede negativo
            if (comprobanteOriginal.SaldoPendiente < 0)
                comprobanteOriginal.SaldoPendiente = 0;
        }
        else
        {
            comprobanteOriginal.SaldoPendiente += monto;
        }

        _logger.LogInformation(
            "Actualizado saldo de comprobante {Id}: {Saldo} ({Tipo} {Monto})",
            comprobanteRelId,
            comprobanteOriginal.SaldoPendiente,
            esNotaCredito ? "NC" : "ND",
            monto);
    }

    // ============================================
    // Métodos para Remitos
    // ============================================

    /// <inheritdoc />
    public async Task<IEnumerable<RemitoPendienteDto>> GetRemitosPendientesAsync(
        Guid clienteId,
        CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;
        var remitos = await _unitOfWork.Comprobantes.GetRemitosPendientesAsync(tenantId, clienteId, ct);

        return remitos.Select(r => new RemitoPendienteDto
        {
            Id = r.Id,
            NumeroFormateado = r.NumeroFormateado,
            Fecha = r.Fecha,
            ClienteRazonSocial = r.ClienteRazonSocial,
            Total = r.Total,
            Observaciones = r.Observaciones,
            Detalles = r.Detalles.Select(d => new RemitoDetalleDto
            {
                ProductoId = d.ProductoId,
                Descripcion = d.Descripcion,
                Cantidad = d.Cantidad,
                UnidadMedida = d.UnidadMedida.ToString(),
                PrecioUnitario = d.PrecioUnitario,
                AlicuotaIva = d.AlicuotaIva
            }).ToList()
        });
    }

    /// <inheritdoc />
    public async Task<ComprobanteEmitidoResponse> FacturarRemitosAsync(
        FacturarRemitosRequest request,
        CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;
        var remitoIds = request.RemitoIds.ToList();

        if (!remitoIds.Any())
            throw new ValidationException("REMITOS_REQUIRED", "Debe seleccionar al menos un remito para facturar");

        // Obtener todos los remitos
        var remitos = new List<Comprobante>();
        foreach (var remitoId in remitoIds)
        {
            var remito = await _unitOfWork.Comprobantes.GetWithDetallesAsync(remitoId, ct);
            if (remito == null || remito.TenantId != tenantId)
                throw new NotFoundException("Remito", remitoId);

            if (remito.TipoComprobante != TipoComprobante.RX)
                throw new ValidationException("NOT_REMITO", $"El comprobante {remito.NumeroFormateado} no es un remito");

            if (remito.FacturaId != null)
                throw new ValidationException("ALREADY_INVOICED", $"El remito {remito.NumeroFormateado} ya fue facturado");

            remitos.Add(remito);
        }

        // Validar que todos los remitos sean del mismo cliente
        var clienteIds = remitos.Select(r => r.ClienteId).Distinct().ToList();
        if (clienteIds.Count > 1)
            throw new ValidationException("DIFFERENT_CLIENTS", "Todos los remitos deben pertenecer al mismo cliente");

        var clienteId = clienteIds.First();
        if (!clienteId.HasValue)
            throw new ValidationException("CLIENT_REQUIRED", "Los remitos deben tener un cliente asignado");

        // Obtener datos necesarios
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(tenantId, ct)
            ?? throw new NotFoundException("Tenant", tenantId);

        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(request.PuntoVentaId, ct)
            ?? throw new NotFoundException("PuntoVenta", request.PuntoVentaId);

        var cliente = await _unitOfWork.Clientes.GetByIdAsync(clienteId.Value, ct)
            ?? throw new NotFoundException("Cliente", clienteId.Value);

        // Usar los datos del primer remito para snapshot de cliente (todos son del mismo cliente)
        var primerRemito = remitos.First();

        // Determinar tipo de comprobante según condición IVA
        var tipoComprobante = DeterminarTipoComprobante(tenant.CondicionIva, primerRemito.ClienteCondicionIva);

        // Consolidar detalles de todos los remitos
        var detallesConsolidados = ConsolidarDetallesRemitos(remitos, tipoComprobante);

        // Calcular totales
        var subtotal = detallesConsolidados.Sum(d => d.Subtotal);
        var totalIva = detallesConsolidados.Sum(d => d.MontoIva);
        var total = subtotal + totalIva;

        // Usar moneda del primer remito
        var monedaId = primerRemito.MonedaId;
        var tipoCambio = primerRemito.TipoCambio;

        // Crear factura
        var factura = new Comprobante
        {
            TenantId = tenantId,
            PuntoVentaId = request.PuntoVentaId,
            ClienteId = clienteId,
            TipoComprobante = tipoComprobante,
            Fecha = request.Fecha ?? DateTime.UtcNow,
            ClienteTipoDoc = primerRemito.ClienteTipoDoc,
            ClienteNumeroDoc = primerRemito.ClienteNumeroDoc,
            ClienteRazonSocial = primerRemito.ClienteRazonSocial,
            ClienteCondicionIva = primerRemito.ClienteCondicionIva,
            ClienteDomicilio = primerRemito.ClienteDomicilio,
            MonedaId = monedaId,
            TipoCambio = tipoCambio,
            Subtotal = subtotal,
            TotalIva = totalIva,
            Total = total,
            SaldoPendiente = total,
            Observaciones = GenerarObservacionesFacturaRemitos(remitos, request.Observaciones),
            Estado = EstadoComprobante.BORRADOR
        };

        // Agregar detalles consolidados
        foreach (var detalle in detallesConsolidados)
        {
            factura.Detalles.Add(detalle);
        }

        await _unitOfWork.Comprobantes.AddAsync(factura, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        // Emitir con ARCA
        try
        {
            var comprobanteArca = MapToComprobanteParaEmitir(factura);
            var resultado = await _arcaService.EmitirComprobanteAsync(tenantId, comprobanteArca, ct);

            if (resultado.Exitoso)
            {
                factura.NumeroComprobante = resultado.NumeroComprobante;
                factura.CAE = resultado.CAE;
                factura.CAEVencimiento = resultado.CAEVencimiento.HasValue
                    ? DateOnly.FromDateTime(resultado.CAEVencimiento.Value)
                    : null;
                factura.Estado = EstadoComprobante.EMITIDA;

                // DEBUG: Asociar remitos a la factura
                _logger.LogInformation("🔍 DEBUG: Iniciando asociación de {Count} remitos a factura {FacturaId}",
                    remitos.Count, factura.Id);

                foreach (var remito in remitos)
                {
                    _logger.LogInformation("🔍 DEBUG: ANTES - Remito {RemitoId} FacturaId = {FacturaId}",
                        remito.Id, remito.FacturaId);

                    remito.FacturaId = factura.Id;

                    _logger.LogInformation("🔍 DEBUG: DESPUÉS - Remito {RemitoId} FacturaId = {FacturaId}",
                        remito.Id, remito.FacturaId);
                }

                _logger.LogInformation(
                    "Factura {NumeroFormateado} generada desde {CantidadRemitos} remitos",
                    factura.NumeroFormateado,
                    remitos.Count);
            }
            else
            {
                factura.Estado = EstadoComprobante.ERROR;
                factura.ErrorMensaje = resultado.ErrorMensaje;
            }

            _logger.LogInformation("🔍 DEBUG: Llamando SaveChangesAsync...");
            var changesSaved = await _unitOfWork.SaveChangesAsync(ct);
            _logger.LogInformation("🔍 DEBUG: SaveChangesAsync completado. Cambios guardados: {Count}", changesSaved);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error emitiendo factura desde remitos con ARCA");
            factura.Estado = EstadoComprobante.ERROR;
            factura.ErrorMensaje = ex.Message;
            await _unitOfWork.SaveChangesAsync(ct);
        }

        return new ComprobanteEmitidoResponse(
            factura.Id,
            factura.TipoComprobante.ToString(),
            factura.NumeroComprobante ?? 0,
            FormatearNumeroComprobante(factura.TipoComprobante, puntoVenta.Numero, factura.NumeroComprobante),
            factura.Fecha,
            factura.Total,
            factura.CAE,
            factura.CAEVencimiento,
            factura.Estado.ToString(),
            $"/comprobantes/{factura.Id}/pdf");
    }

    /// <summary>
    /// Consolida los detalles de múltiples remitos agrupando por producto
    /// </summary>
    private List<ComprobanteDetalle> ConsolidarDetallesRemitos(
        List<Comprobante> remitos,
        TipoComprobante tipoFactura)
    {
        var detallesAgrupados = remitos
            .SelectMany(r => r.Detalles)
            .GroupBy(d => new { d.ProductoId, d.Codigo, d.Descripcion, d.PrecioUnitario, d.AlicuotaIva, d.UnidadMedida })
            .Select((g, index) =>
            {
                var cantidadTotal = g.Sum(d => d.Cantidad);
                var subtotalLinea = cantidadTotal * g.Key.PrecioUnitario;
                var montoIva = tipoFactura.ToString().EndsWith("A")
                    ? subtotalLinea * g.Key.AlicuotaIva / 100
                    : 0;

                return new ComprobanteDetalle
                {
                    Orden = index + 1,
                    ProductoId = g.Key.ProductoId,
                    Codigo = g.Key.Codigo,
                    Descripcion = g.Key.Descripcion,
                    Cantidad = cantidadTotal,
                    UnidadMedida = g.Key.UnidadMedida,
                    PrecioUnitario = g.Key.PrecioUnitario,
                    DescuentoPct = 0, // Sin descuento al consolidar
                    AlicuotaIva = g.Key.AlicuotaIva,
                    Subtotal = subtotalLinea,
                    MontoIva = montoIva,
                    Total = subtotalLinea + montoIva
                };
            })
            .ToList();

        return detallesAgrupados;
    }

    /// <summary>
    /// Genera las observaciones de la factura indicando los remitos que incluye
    /// </summary>
    private string GenerarObservacionesFacturaRemitos(List<Comprobante> remitos, string? observacionesAdicionales)
    {
        var numerosRemitos = string.Join(", ", remitos.Select(r => r.NumeroFormateado));
        var observacion = $"Factura generada desde remito(s): {numerosRemitos}";

        if (!string.IsNullOrWhiteSpace(observacionesAdicionales))
        {
            observacion += $"\n{observacionesAdicionales}";
        }

        return observacion;
    }

#region Métodos de Mapeo

/// <summary>
/// Mapea un Comprobante a ComprobanteParaEmitir para enviar a ARCA
/// </summary>
private ComprobanteParaEmitir MapToComprobanteParaEmitir(Comprobante comprobante)
{
    // Determinar concepto (1=Productos, 2=Servicios, 3=Ambos)
    // Por defecto usamos 1 (Productos)
    var concepto = 1;

    // Agrupar detalles por alÃ­cuota para ARCA
    var detallesIva = comprobante.Detalles
        .Where(d => d.AlicuotaIva > 0)
        .GroupBy(d => d.AlicuotaIva)
        .Select(g => new DetalleIvaArca(
            IdAlicuota: GetCodigoAlicuotaArca(g.Key),
            BaseImponible: g.Sum(d => d.Subtotal),
            Importe: g.Sum(d => d.MontoIva)
        ))
        .ToList();

    // Calcular importes exentos y no gravados
    // Exento: Items con alícuota IVA = 0%
    var importeExento = comprobante.Detalles
        .Where(d => d.Gravamen == TipoGravamen.Exento)
        .Sum(d => d.Subtotal);

    // No Gravado: Operaciones no alcanzadas por IVA (exportaciones, etc.)
    var importeNoGravado = comprobante.Detalles
        .Where(d => d.Gravamen == TipoGravamen.NoGravado)
        .Sum(d => d.Subtotal);

    // Comprobante asociado para NC/ND
    ComprobanteAsociadoArca? comprobanteAsociado = null;
    if (comprobante.ComprobanteRel != null && comprobante.EsNotaCreditoDebito)
    {
        comprobanteAsociado = new ComprobanteAsociadoArca(
            Tipo: GetCodigoTipoComprobanteArca(comprobante.ComprobanteRel.TipoComprobante),
            PuntoVenta: comprobante.ComprobanteRel.PuntoVenta?.Numero ?? 1,
            Numero: comprobante.ComprobanteRel.NumeroComprobante ?? 0,
            Cuit: comprobante.Tenant?.Cuit ?? "",
            Fecha: comprobante.ComprobanteRel.Fecha
        );
    }

    return new ComprobanteParaEmitir(
        PuntoVenta: comprobante.PuntoVenta?.Numero ?? 1,
        Tipo: GetCodigoTipoComprobanteArca(comprobante.TipoComprobante),
        Fecha: comprobante.Fecha,
        DocTipoCliente: GetCodigoTipoDocumentoArca(comprobante.ClienteTipoDoc),
        DocNumeroCliente: comprobante.ClienteNumeroDoc,
        Concepto: concepto,
        ImporteTotal: comprobante.Total,
        ImporteNeto: comprobante.Subtotal,
        ImporteIva: comprobante.TotalIva,
        ImporteExento: importeExento,
        ImporteNoGravado: importeNoGravado,
        MonedaCodigo: comprobante.Moneda?.Codigo ?? "PES",
        TipoCambio: comprobante.TipoCambio,
        DetallesIva: detallesIva,
        ComprobanteAsociado: comprobanteAsociado
    );
}

/// <summary>
/// Mapea un Comprobante a ComprobantePdfData para generar PDF
/// </summary>
private ComprobantePdfData MapToComprobantePdfData(Comprobante comprobante)
{
    var detalles = comprobante.Detalles
        .OrderBy(d => d.Orden)
        .Select(d => new DetallePdfData(
            Codigo: d.Codigo,
            Descripcion: d.Descripcion,
            Cantidad: d.Cantidad,
            UnidadMedida: d.UnidadMedida.ToString(),
            PrecioUnitario: d.PrecioUnitario,
            DescuentoPct: d.DescuentoPct,
            Subtotal: d.Subtotal,
            AlicuotaIva: d.AlicuotaIva,
            MontoIva: d.MontoIva,
            Total: d.Total
        ))
        .ToList();

    // Comprobante relacionado para NC/ND
    ComprobanteRelacionadoPdfData? comprobanteRelacionado = null;
    if (comprobante.ComprobanteRel != null)
    {
        comprobanteRelacionado = new ComprobanteRelacionadoPdfData(
            Tipo: comprobante.ComprobanteRel.TipoComprobante.GetDescription(),
            PuntoVenta: comprobante.ComprobanteRel.PuntoVenta?.Numero ?? 1,
            Numero: comprobante.ComprobanteRel.NumeroComprobante ?? 0,
            Fecha: comprobante.ComprobanteRel.Fecha
        );
    }

    // Generar URL del QR para ARCA
    var qrUrl = GenerarQrUrl(comprobante);

    return new ComprobantePdfData(
        // Datos del emisor
        EmisorCuit: comprobante.Tenant?.Cuit ?? "",
        EmisorRazonSocial: comprobante.Tenant?.RazonSocial ?? "",
        EmisorNombreFantasia: comprobante.Tenant?.NombreFantasia,
        EmisorCondicionIva: comprobante.Tenant?.CondicionIva.GetDescription() ?? "",
        EmisorDomicilio: comprobante.Tenant?.Domicilio ?? "",
        EmisorInicioActividades: comprobante.Tenant?.FechaInicioActividades.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue,
        EmisorLogo: comprobante.Tenant?.Logo,
        
        // Datos del comprobante
        TipoComprobante: comprobante.TipoComprobante.ToString(),
        TipoComprobanteDescripcion: comprobante.TipoComprobante.GetDescription(),
        PuntoVenta: comprobante.PuntoVenta?.Numero ?? 1,
        Numero: comprobante.NumeroComprobante ?? 0,
        Fecha: comprobante.Fecha,
        
        // Datos del cliente
        ClienteTipoDoc: comprobante.ClienteTipoDoc.GetDescription(),
        ClienteNumeroDoc: comprobante.ClienteNumeroDoc,
        ClienteRazonSocial: comprobante.ClienteRazonSocial,
        ClienteCondicionIva: comprobante.ClienteCondicionIva.GetDescription(),
        ClienteDomicilio: comprobante.ClienteDomicilio,
        
        // Detalles
        Detalles: detalles,
        
        // Totales
        Subtotal: comprobante.Subtotal,
        TotalIva: comprobante.TotalIva,
        Total: comprobante.Total,
        MonedaSimbolo: comprobante.Moneda?.Simbolo ?? "$",
        MonedaCodigo: comprobante.Moneda?.Codigo ?? "ARS",
        TipoCambio: comprobante.TipoCambio,
        
        // CAE
        CAE: comprobante.CAE ?? "",
        CAEVencimiento: comprobante.CAEVencimiento?.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue,
        QrUrl: qrUrl,
        
        // Otros
        Observaciones: comprobante.Observaciones,
        ComprobanteRelacionado: comprobanteRelacionado
    );
}

/// <summary>
/// Obtiene el código de alícuota IVA para ARCA
/// </summary>
private static int GetCodigoAlicuotaArca(decimal alicuota)
{
    return alicuota switch
    {
        0m => 3,      // No gravado
        10.5m => 4,   // 10.5%
        21m => 5,     // 21%
        27m => 6,     // 27%
        5m => 8,      // 5%
        2.5m => 9,    // 2.5%
        _ => 5        // Por defecto 21%
    };
}

/// <summary>
/// Obtiene el código de tipo de comprobante para ARCA
/// </summary>
private static int GetCodigoTipoComprobanteArca(TipoComprobante tipo)
{
    return tipo switch
    {
        TipoComprobante.FA => 1,
        TipoComprobante.FB => 6,
        TipoComprobante.FC => 11,
        TipoComprobante.NCA => 3,
        TipoComprobante.NCB => 8,
        TipoComprobante.NCC => 13,
        TipoComprobante.NDA => 2,
        TipoComprobante.NDB => 7,
        TipoComprobante.NDC => 12,
        _ => 1
    };
}

/// <summary>
/// Obtiene el código de tipo de documento para ARCA
/// </summary>
private static int GetCodigoTipoDocumentoArca(TipoDocumento tipo) => tipo switch
{
    TipoDocumento.CUIT => 80,
    TipoDocumento.CUIL => 86,
    TipoDocumento.DNI => 96,
    _ => 99 // Por defecto, sin identificar
};

/// <summary>
/// Genera la URL del código QR para ARCA
/// </summary>
private string GenerarQrUrl(Comprobante comprobante)
{
    if (string.IsNullOrEmpty(comprobante.CAE))
        return "";

    // Formato de datos para el QR de ARCA
    var datos = new
    {
        ver = 1,
        fecha = comprobante.Fecha.ToString("yyyy-MM-dd"),
        cuit = long.Parse(comprobante.Tenant?.Cuit?.Replace("-", "") ?? "0"),
        ptoVta = comprobante.PuntoVenta?.Numero ?? 1,
        tipoCmp = GetCodigoTipoComprobanteArca(comprobante.TipoComprobante),
        nroCmp = comprobante.NumeroComprobante ?? 0,
        importe = comprobante.Total,
        moneda = comprobante.Moneda?.Codigo ?? "PES",
        ctz = comprobante.TipoCambio,
        tipoDocRec = GetCodigoTipoDocumentoArca(comprobante.ClienteTipoDoc),
        nroDocRec = long.Parse(comprobante.ClienteNumeroDoc.Replace("-", "")),
        tipoCodAut = "E", // CAE
        codAut = long.Parse(comprobante.CAE)
    };

    var json = System.Text.Json.JsonSerializer.Serialize(datos);
    var base64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(json));
    
    return $"https://www.afip.gob.ar/fe/qr/?p={base64}";
}

#endregion
}
