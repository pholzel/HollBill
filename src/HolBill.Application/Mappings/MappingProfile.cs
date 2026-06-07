using AutoMapper;
using HolBill.Application.DTOs.Auth;
using HolBill.Application.DTOs.Catalogos;
using HolBill.Application.DTOs.Clientes;
using HolBill.Application.DTOs.Comprobantes;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.DTOs.Productos;
using HolBill.Application.DTOs.Reportes;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;

namespace HolBill.Application.Mappings;

/// <summary>
/// Perfil principal de AutoMapper
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ===== Auth Mappings =====
        CreateMap<User, UserProfileDto>()
            .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Rol.ToString()));

        CreateMap<Tenant, TenantDto>()
            .ForMember(dest => dest.CondicionIva, opt => opt.MapFrom(src => src.CondicionIva.ToString()))
            .ForMember(dest => dest.Plan, opt => opt.MapFrom(src => src.Plan.Codigo));

        CreateMap<TenantRegistroRequest, Tenant>()
            .ForMember(dest => dest.CondicionIva, opt => opt.MapFrom(src => ParseCondicionIva(src.CondicionIva)))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PlanId, opt => opt.Ignore())
            .ForMember(dest => dest.Plan, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(_ => false))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Users, opt => opt.Ignore())
            .ForMember(dest => dest.Clientes, opt => opt.Ignore())
            .ForMember(dest => dest.Productos, opt => opt.Ignore())
            .ForMember(dest => dest.PuntosVenta, opt => opt.Ignore())
            .ForMember(dest => dest.Comprobantes, opt => opt.Ignore());

        // ===== Cliente Mappings =====
        CreateMap<Cliente, ClienteDto>()
            .ForMember(dest => dest.CondicionIva, opt => opt.MapFrom(src => src.CondicionIva.ToString()));

        CreateMap<Cliente, ClienteListDto>()
            .ForMember(dest => dest.CondicionIva, opt => opt.MapFrom(src => src.CondicionIva.ToString()));

        CreateMap<CreateClienteRequest, Cliente>()
            .ForMember(dest => dest.CondicionIva, opt => opt.MapFrom(src => ParseCondicionIva(src.CondicionIva)))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TenantId, opt => opt.Ignore())
            .ForMember(dest => dest.Tenant, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(_ => false))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Comprobantes, opt => opt.Ignore());

        CreateMap<UpdateClienteRequest, Cliente>()
            .ForMember(dest => dest.CondicionIva, opt => opt.MapFrom(src => ParseCondicionIva(src.CondicionIva)))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TenantId, opt => opt.Ignore())
            .ForMember(dest => dest.Tenant, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Comprobantes, opt => opt.Ignore());

        // ===== Producto Mappings =====
        CreateMap<Producto, ProductoDto>()
            .ForMember(dest => dest.MonedaCodigo, opt => opt.MapFrom(src => src.Moneda.Codigo))
            .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo.ToString()))
            .ForMember(dest => dest.UnidadMedida, opt => opt.MapFrom(src => src.UnidadMedida.ToString()));

        CreateMap<Producto, ProductoListDto>()
            .ForMember(dest => dest.MonedaCodigo, opt => opt.MapFrom(src => src.Moneda.Codigo))
            .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo.ToString()))
            .ForMember(dest => dest.UnidadMedida, opt => opt.MapFrom(src => src.UnidadMedida.ToString()));

        CreateMap<CreateProductoRequest, Producto>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TenantId, opt => opt.Ignore())
            .ForMember(dest => dest.Tenant, opt => opt.Ignore())
            .ForMember(dest => dest.MonedaId, opt => opt.Ignore()) // Se asigna en servicio
            .ForMember(dest => dest.Moneda, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(_ => false))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.DescuentosCantidad, opt => opt.Ignore())
            .ForMember(dest => dest.ComprobanteDetalles, opt => opt.Ignore());

        CreateMap<UpdateProductoRequest, Producto>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TenantId, opt => opt.Ignore())
            .ForMember(dest => dest.Tenant, opt => opt.Ignore())
            .ForMember(dest => dest.MonedaId, opt => opt.Ignore())
            .ForMember(dest => dest.Moneda, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.DescuentosCantidad, opt => opt.Ignore())
            .ForMember(dest => dest.ComprobanteDetalles, opt => opt.Ignore());

        CreateMap<DescuentoCantidad, DescuentoCantidadDto>();

        CreateMap<CreateDescuentoCantidadRequest, DescuentoCantidad>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ProductoId, opt => opt.Ignore())
            .ForMember(dest => dest.Producto, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        // ===== Comprobante Mappings =====
        CreateMap<Comprobante, ComprobanteDto>()
            .ForMember(dest => dest.TipoComprobante, opt => opt.MapFrom(src => src.TipoComprobante.ToString()))
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()))
            .ForMember(dest => dest.NumeroFormateado, opt => opt.MapFrom(src => FormatNumeroComprobante(src)))
            .ForMember(dest => dest.PuntoVenta, opt => opt.MapFrom(src => src.PuntoVenta))
            .ForMember(dest => dest.Cliente, opt => opt.MapFrom(src => new ClienteComprobanteDto
            {
                Id = src.ClienteId ?? Guid.Empty,                   // ✅ FIX: Incluir el ID del cliente
                TipoDocumento = src.ClienteTipoDoc.ToString(),      // Convertir enum a string
                NumeroDocumento = src.ClienteNumeroDoc,
                RazonSocial = src.ClienteRazonSocial,
                CondicionIva = src.ClienteCondicionIva.ToString(),  // Convertir enum a string
                Domicilio = src.ClienteDomicilio
            }))
            .ForMember(dest => dest.Moneda, opt => opt.MapFrom(src => src.Moneda))
            .ForMember(dest => dest.CAEVencimiento, opt => opt.MapFrom(src => 
                src.CAEVencimiento.HasValue 
                ? (DateTime?)src.CAEVencimiento.Value.ToDateTime(TimeOnly.MinValue) 
                : null))
            .ForMember(dest => dest.PdfUrl, opt => opt.MapFrom(src => $"/comprobantes/{src.Id}/pdf"));

        CreateMap<Comprobante, ComprobanteListDto>()
            .ForMember(dest => dest.TipoComprobante, opt => opt.MapFrom(src => src.TipoComprobante.ToString()))
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()))
            .ForMember(dest => dest.NumeroFormateado, opt => opt.MapFrom(src => FormatNumeroComprobante(src)));

        CreateMap<ComprobanteDetalle, ComprobanteDetalleDto>()
            .ForMember(dest => dest.DescuentoOrigen, opt => opt.MapFrom(src => src.DescuentoOrigen.HasValue ? src.DescuentoOrigen.ToString() : null));

        // ===== Configuración Mappings =====
        CreateMap<User, ProfileDto>()
            .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Rol.ToString()));

        CreateMap<Tenant, TenantConfigDto>()
            .ForMember(dest => dest.CondicionIva, opt => opt.MapFrom(src => src.CondicionIva.ToString()))
            .ForMember(dest => dest.Plan, opt => opt.MapFrom(src => src.Plan));

        CreateMap<PlanLimit, PlanInfoDto>();

        CreateMap<PuntoVenta, PuntoVentaDto>();

        CreateMap<CreatePuntoVentaRequest, PuntoVenta>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TenantId, opt => opt.Ignore())
            .ForMember(dest => dest.Tenant, opt => opt.Ignore())
            .ForMember(dest => dest.IsDefault, opt => opt.MapFrom(_ => false))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(_ => false))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Secuencias, opt => opt.Ignore())
            .ForMember(dest => dest.Comprobantes, opt => opt.Ignore());

        // ===== Catálogos Mappings =====
        CreateMap<Moneda, MonedaDto>();
    }

    private static CondicionIva ParseCondicionIva(string value)
    {
        return Enum.TryParse<CondicionIva>(value, out var result) ? result : CondicionIva.CF;
    }

    private static string FormatNumeroComprobante(Comprobante comprobante)
    {
        if (!comprobante.NumeroComprobante.HasValue)
            return $"{GetLetraTipo(comprobante.TipoComprobante)} {comprobante.PuntoVenta.Numero:D4}-BORRADOR";
        
        return $"{GetLetraTipo(comprobante.TipoComprobante)} {comprobante.PuntoVenta.Numero:D4}-{comprobante.NumeroComprobante:D8}";
    }

    private static string GetLetraTipo(TipoComprobante tipo)
    {
        return tipo switch
        {
            TipoComprobante.FA or TipoComprobante.NCA or TipoComprobante.NDA => "A",
            TipoComprobante.FB or TipoComprobante.NCB or TipoComprobante.NDB => "B",
            TipoComprobante.FC or TipoComprobante.NCC or TipoComprobante.NDC => "C",
            TipoComprobante.RX => "X",
            _ => "?"
        };
    }
}
