# HolBill - Diseño Técnico Backend v1.0

**Documento:** Diseño Técnico Backend  
**Versión:** 1.0  
**Fecha:** Diciembre 2025  
**Estado:** Borrador inicial

---

## 1. Stack Tecnológico

| Componente | Tecnología | Versión |
|------------|------------|---------|
| Framework | .NET | 8.0 LTS |
| Lenguaje | C# | 12 |
| ORM | Entity Framework Core | 8.x |
| Base de datos | PostgreSQL | 15+ |
| Autenticación | JWT Bearer | - |
| Validación | FluentValidation | 11.x |
| Logging | Serilog | 3.x |
| Documentación API | Swagger / Swashbuckle | 6.x |
| Testing | xUnit + Moq | - |

---

## 2. Estructura de Proyectos

### 2.1 Arquitectura Clean Architecture

```
HolBill/
├── src/
│   ├── HolBill.API/          # Controllers, Middlewares
│   ├── HolBill.Application/  # Services, DTOs, Validators
│   ├── HolBill.Domain/        # Entities, Enums, Exceptions
│   └── HolBill.Infrastructure/ # EF, Repositories, External Services
├── tests/
│   ├── HolBill.UnitTests/
│   └── HolBill.IntegrationTests/
└── HolBill.sln
```

### 2.2 Dependencias entre Proyectos

| Proyecto | Depende de | Responsabilidad |
|----------|------------|-----------------|
| HolBill.API | Application | Controllers, Middlewares, DI, Program.cs |
| HolBill.Application | Domain | Services, DTOs, Validators, Mappings |
| HolBill.Domain | (ninguno) | Entities, Interfaces, Excepciones |
| HolBill.Infrastructure | Application, Domain | Repositorios, DbContext, Externos |

---

## 3. Entidades de Dominio

### 3.1 Clases Base

**BaseEntity.cs**
```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

**IAuditableEntity.cs**
```csharp
public interface IAuditableEntity
{
    Guid? CreatedBy { get; set; }
    Guid? UpdatedBy { get; set; }
}
```

**ITenantEntity.cs**
```csharp
public interface ITenantEntity
{
    Guid TenantId { get; set; }
    Tenant Tenant { get; set; }
}
```

### 3.2 Entidad Cliente

```csharp
public class Cliente : BaseEntity, IAuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    
    public string TipoDocumento { get; set; } = null!;
    public string NumeroDocumento { get; set; } = null!;
    public string RazonSocial { get; set; } = null!;
    public CondicionIva CondicionIva { get; set; }
    
    public string? Domicilio { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? CodigoPostal { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    
    public decimal? DescuentoPct { get; set; }
    public string? Notas { get; set; }
    
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    
    // Navegación
    public ICollection<Comprobante> Comprobantes { get; set; } = new List<Comprobante>();
}
```

### 3.3 Enumeraciones

**CondicionIva.cs**
```csharp
public enum CondicionIva
{
    [Description("Responsable Inscripto")]
    RI,
    
    [Description("Monotributista")]
    MO,
    
    [Description("Consumidor Final")]
    CF,
    
    [Description("Exento")]
    EX,
    
    [Description("No Responsable")]
    NR
}
```

**TipoComprobante.cs**
```csharp
public enum TipoComprobante
{
    FA, FB, FC,      // Facturas
    NCA, NCB, NCC,   // Notas de Crédito
    NDA, NDB, NDC,   // Notas de Débito
    RX               // Remito
}
```

**EstadoComprobante.cs**
```csharp
public enum EstadoComprobante
{
    [Description("Borrador - Pendiente de enviar a ARCA")]
    BORRADOR,
    
    [Description("Error - Error al enviar a ARCA")]
    ERROR,
    
    [Description("Emitida - Tiene CAE, no enviada al cliente")]
    EMITIDA,
    
    [Description("Enviada - Enviada al cliente por email")]
    ENVIADA
}
```

**RolUsuario.cs**
```csharp
public enum RolUsuario
{
    [Description("Dueño de cuenta - Todos los permisos")]
    OWNER,
    
    [Description("Administrador - Todo excepto gestionar usuarios y datos fiscales")]
    ADMIN,
    
    [Description("Usuario estándar - Emitir comprobantes, ABM clientes/productos")]
    USER,
    
    [Description("Solo lectura - Ver historial y reportes")]
    READONLY
}
```

---

## 4. Repositorios

### 4.1 Interfaz Base IRepository

```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    IQueryable<T> Query();
}
```

### 4.2 Repositorio Específico: IClienteRepository

```csharp
public interface IClienteRepository : IRepository<Cliente>
{
    Task<Cliente?> GetByDocumentoAsync(
        Guid tenantId, 
        string tipoDoc, 
        string numDoc, 
        CancellationToken ct = default);
    
    Task<bool> ExisteDocumentoAsync(
        Guid tenantId, 
        string tipoDoc, 
        string numDoc, 
        Guid? excludeId = null, 
        CancellationToken ct = default);
    
    Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default);
    
    Task<IEnumerable<Cliente>> SearchAsync(
        Guid tenantId, 
        string? search, 
        CondicionIva? condicion, 
        bool? isActive, 
        CancellationToken ct = default);
}
```

### 4.3 Implementación Repository Base

```csharp
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly HolBillDbContext _context;
    protected readonly DbSet<T> _dbSet;
    
    public Repository(HolBillDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
    
    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, ct);
    }
    
    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dbSet.ToListAsync(ct);
    }
    
    public virtual async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        await _dbSet.AddAsync(entity, ct);
        return entity;
    }
    
    public virtual Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }
    
    public virtual Task DeleteAsync(T entity, CancellationToken ct = default)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }
    
    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet.AnyAsync(e => e.Id == id, ct);
    }
    
    public virtual IQueryable<T> Query()
    {
        return _dbSet.AsQueryable();
    }
}
```

---

## 5. Servicios de Aplicación

### 5.1 Interfaz IClienteService

```csharp
public interface IClienteService
{
    Task<PagedResult<ClienteDto>> GetAllAsync(
        ClienteFilterParams filters, 
        CancellationToken ct = default);
    
    Task<ClienteDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    
    Task<ClienteDto> CreateAsync(
        CreateClienteRequest request, 
        CancellationToken ct = default);
    
    Task<ClienteDto> UpdateAsync(
        Guid id, 
        UpdateClienteRequest request, 
        CancellationToken ct = default);
    
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    
    Task ToggleActiveAsync(Guid id, CancellationToken ct = default);
}
```

### 5.2 Implementación ClienteService

```csharp
public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    private readonly ILogger<ClienteService> _logger;
    
    public ClienteService(
        IClienteRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper,
        ILogger<ClienteService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
        _logger = logger;
    }
    
    public async Task<ClienteDto> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var cliente = await _repository.GetByIdAsync(id, ct);
        
        if (cliente == null || cliente.TenantId != _currentUserService.TenantId)
            throw new NotFoundException($"Cliente {id} no encontrado");
        
        return _mapper.Map<ClienteDto>(cliente);
    }
    
    public async Task<ClienteDto> CreateAsync(
        CreateClienteRequest request, 
        CancellationToken ct)
    {
        // Validar duplicados
        var existe = await _repository.ExisteDocumentoAsync(
            _currentUserService.TenantId,
            request.TipoDocumento,
            request.NumeroDocumento,
            ct: ct);
        
        if (existe)
            throw new BusinessException("Ya existe un cliente con ese documento");
        
        var cliente = _mapper.Map<Cliente>(request);
        cliente.TenantId = _currentUserService.TenantId;
        cliente.CreatedBy = _currentUserService.UserId;
        
        await _repository.AddAsync(cliente, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        
        _logger.LogInformation("Cliente {Id} creado por usuario {UserId}", 
            cliente.Id, _currentUserService.UserId);
        
        return _mapper.Map<ClienteDto>(cliente);
    }
    
    // ... otros métodos
}
```

---

## 6. DTOs (Data Transfer Objects)

### 6.1 ClienteDto

```csharp
public class ClienteDto
{
    public Guid Id { get; set; }
    public string TipoDocumento { get; set; } = null!;
    public string NumeroDocumento { get; set; } = null!;
    public string RazonSocial { get; set; } = null!;
    public string CondicionIva { get; set; } = null!;
    public string? Domicilio { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? CodigoPostal { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public decimal? DescuentoPct { get; set; }
    public string? Notas { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

### 6.2 Request DTOs

```csharp
public class CreateClienteRequest
{
    public string TipoDocumento { get; set; } = null!;
    public string NumeroDocumento { get; set; } = null!;
    public string RazonSocial { get; set; } = null!;
    public string CondicionIva { get; set; } = null!;
    public string? Domicilio { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? CodigoPostal { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public decimal? DescuentoPct { get; set; }
    public string? Notas { get; set; }
}

public class UpdateClienteRequest
{
    // Mismos campos que CreateClienteRequest
}
```

### 6.3 Filter DTOs

```csharp
public class ClienteFilterParams
{
    public string? Search { get; set; }
    public string? CondicionIva { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; }
    public string SortOrder { get; set; } = "asc";
}
```

### 6.4 Response Paginados

```csharp
public class PagedResult<T>
{
    public List<T> Data { get; set; } = new();
    public PaginationInfo Pagination { get; set; } = null!;
}

public class PaginationInfo
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}
```

---

## 7. Validación con FluentValidation

### 7.1 Validator para CreateClienteRequest

```csharp
public class CreateClienteRequestValidator : AbstractValidator<CreateClienteRequest>
{
    public CreateClienteRequestValidator()
    {
        RuleFor(x => x.TipoDocumento)
            .NotEmpty()
            .Must(x => new[] { "CUIT", "CUIL", "DNI" }.Contains(x))
            .WithMessage("Tipo de documento inválido");
        
        RuleFor(x => x.NumeroDocumento)
            .NotEmpty()
            .MaximLength(15);
        
        RuleFor(x => x.RazonSocial)
            .NotEmpty()
            .MaximumLength(150);
        
        RuleFor(x => x.CondicionIva)
            .NotEmpty()
            .Must(x => new[] { "RI", "MO", "CF", "EX", "NR" }.Contains(x))
            .WithMessage("Condición IVA inválida");
        
        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrEmpty(x.Email));
        
        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0, 100)
            .When(x => x.DescuentoPct.HasValue);
    }
}
```

---

## 8. AutoMapper Configuration

### 8.1 MappingProfile

```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Cliente mappings
        CreateMap<Cliente, ClienteDto>()
            .ForMember(dest => dest.CondicionIva, 
                opt => opt.MapFrom(src => src.CondicionIva.ToString()));
        
        CreateMap<CreateClienteRequest, Cliente>()
            .ForMember(dest => dest.CondicionIva, 
                opt => opt.MapFrom(src => Enum.Parse<CondicionIva>(src.CondicionIva)))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TenantId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());
        
        // ... más mappings
    }
}
```

---

## 9. Controllers

### 9.1 ClientesController

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;
    
    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }
    
    /// <summary>
    /// Lista todos los clientes del tenant
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "OWNER,ADMIN,USER,READONLY")]
    [ProducesResponseType(typeof(PagedResult<ClienteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] ClienteFilterParams filters,
        CancellationToken ct)
    {
        var result = await _clienteService.GetAllAsync(filters, ct);
        return Ok(result);
    }
    
    /// <summary>
    /// Obtiene un cliente por ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "OWNER,ADMIN,USER,READONLY")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var cliente = await _clienteService.GetByIdAsync(id, ct);
        return Ok(cliente);
    }
    
    /// <summary>
    /// Crea un nuevo cliente
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateClienteRequest request,
        CancellationToken ct)
    {
        var cliente = await _clienteService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }
    
    /// <summary>
    /// Actualiza un cliente existente
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateClienteRequest request,
        CancellationToken ct)
    {
        var cliente = await _clienteService.UpdateAsync(id, request, ct);
        return Ok(cliente);
    }
    
    /// <summary>
    /// Elimina (soft delete) un cliente
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "OWNER,ADMIN")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _clienteService.DeleteAsync(id, ct);
        return NoContent();
    }
    
    /// <summary>
    /// Activa/desactiva un cliente
    /// </summary>
    [HttpPatch("{id:guid}/toggle-active")]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ToggleActive(Guid id, CancellationToken ct)
    {
        await _clienteService.ToggleActiveAsync(id, ct);
        return NoContent();
    }
}
```

---

## 10. Middlewares

### 10.1 ExceptionHandlingMiddleware

```csharp
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    
    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
    
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var (statusCode, errorResponse) = exception switch
        {
            NotFoundException e => (StatusCodes.Status404NotFound, 
                new ErrorResponse("NOT_FOUND", e.Message)),
            
            BusinessException e => (StatusCodes.Status400BadRequest, 
                new ErrorResponse("BUSINESS_ERROR", e.Message)),
            
            ValidationException e => (StatusCodes.Status400BadRequest, 
                new ErrorResponse("VALIDATION_ERROR", e.Message, e.Errors)),
            
            UnauthorizedException e => (StatusCodes.Status401Unauthorized, 
                new ErrorResponse("UNAUTHORIZED", e.Message)),
            
            _ => (StatusCodes.Status500InternalServerError, 
                new ErrorResponse("INTERNAL_ERROR", "Ocurrió un error interno"))
        };
        
        context.Response.StatusCode = statusCode;
        
        _logger.LogError(exception, "Error: {Message}", exception.Message);
        
        await context.Response.WriteAsJsonAsync(errorResponse);
    }
}

public record ErrorResponse(string Code, string Message, object? Details = null);
```

### 10.2 TenantResolutionMiddleware

```csharp
public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;
    
    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(
        HttpContext context,
        ICurrentUserService currentUserService)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var tenantIdClaim = context.User.FindFirst("tenantId")?.Value;
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                currentUserService.SetTenantId(tenantId);
            }
            
            if (Guid.TryParse(userIdClaim, out var userId))
            {
                currentUserService.SetUserId(userId);
            }
        }
        
        await _next(context);
    }
}
```

---

## 11. DbContext y Configuración

### 11.1 HolBillDbContext

```csharp
public class HolBillDbContext : DbContext
{
    private readonly ICurrentUserService _currentUserService;
    
    public HolBillDbContext(
        DbContextOptions<HolBillDbContext> options,
        ICurrentUserService currentUserService) : base(options)
    {
        _currentUserService = currentUserService;
    }
    
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Comprobante> Comprobantes => Set<Comprobante>();
    // ... más DbSets
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Aplicar configuraciones
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HolBillDbContext).Assembly);
        
        // Global query filters (multi-tenancy)
        modelBuilder.Entity<Cliente>()
            .HasQueryFilter(e => e.TenantId == _currentUserService.TenantId);
        
        modelBuilder.Entity<Producto>()
            .HasQueryFilter(e => e.TenantId == _currentUserService.TenantId);
        
        // ... más filtros globales
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // Auditoría automática
        var entries = ChangeTracker.Entries<BaseEntity>();
        
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                
                if (entry.Entity is IAuditableEntity auditable)
                {
                    auditable.CreatedBy = _currentUserService.UserId;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
                
                if (entry.Entity is IAuditableEntity auditable)
                {
                    auditable.UpdatedBy = _currentUserService.UserId;
                }
            }
        }
        
        return await base.SaveChangesAsync(ct);
    }
}
```

### 11.2 Entity Configuration Example

```csharp
public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.TipoDocumento)
            .IsRequired()
            .HasMaxLength(4);
        
        builder.Property(e => e.NumeroDocumento)
            .IsRequired()
            .HasMaxLength(15);
        
        builder.Property(e => e.RazonSocial)
            .IsRequired()
            .HasMaxLength(150);
        
        builder.Property(e => e.CondicionIva)
            .IsRequired()
            .HasMaxLength(3)
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<CondicionIva>(v));
        
        builder.Property(e => e.DescuentoPct)
            .HasPrecision(5, 2);
        
        // Índices
        builder.HasIndex(e => new { e.TenantId, e.TipoDocumento, e.NumeroDocumento })
            .IsUnique()
            .HasDatabaseName("IX_Clientes_Documento");
        
        builder.HasIndex(e => new { e.TenantId, e.IsDeleted })
            .HasDatabaseName("IX_Clientes_Tenant_Deleted");
        
        // Relaciones
        builder.HasOne(e => e.Tenant)
            .WithMany()
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(e => e.Comprobantes)
            .WithOne(c => c.Cliente)
            .HasForeignKey(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

---

## 12. Program.cs Configuration

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<HolBillDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateClienteRequestValidator>();

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IComprobanteService, ComprobanteService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

var app = builder.Build();

// Middlewares
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<TenantResolutionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
```

---

**Fin del documento**