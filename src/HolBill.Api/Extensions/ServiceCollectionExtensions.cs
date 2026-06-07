using System.Text;
using System.Threading.RateLimiting;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using HolBill.Api.Filters;
using HolBill.Application.Interfaces;
using HolBill.Application.Interfaces.External;
using HolBill.Application.Mappings;
using HolBill.Application.Services.Auth;
using HolBill.Application.Services.Catalogos;
using HolBill.Application.Services.Clientes;
using HolBill.Application.Services.Comprobantes;
using HolBill.Application.Services.Import;
using HolBill.Application.Services.Productos;
using HolBill.Application.Services.PuntosVenta;
using HolBill.Application.Services.Reportes;
using HolBill.Application.Services.Configuracion;
using HolBill.Application.Validators.Auth;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Configuration;
using HolBill.Infrastructure.Data.Context;
using HolBill.Infrastructure.Data.Repositories;
using HolBill.Infrastructure.Identity;
using HolBill.Infrastructure.Services.Arca;
using HolBill.Infrastructure.Services.Email;
using HolBill.Infrastructure.Services.Pdf;
using HolBill.Infrastructure.Services.QrCode;
using HolBill.Infrastructure.Services.Storage;

namespace HolBill.Api.Extensions;

/// <summary>
/// Extensiones para configuración de servicios
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configura la base de datos
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HolBillDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsAssembly(typeof(HolBillDbContext).Assembly.FullName);
                    npgsqlOptions.EnableRetryOnFailure(3);
                }
            )
        );

        return services;
    }

    /// <summary>
    /// Configura la autenticación JWT
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>()
            ?? throw new InvalidOperationException("JWT settings not configured");

        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                ClockSkew = TimeSpan.FromMinutes(1)
            };

            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    if (context.Exception is SecurityTokenExpiredException)
                    {
                        context.Response.Headers.Append("Token-Expired", "true");
                    }
                    return Task.CompletedTask;
                }
            };
        });

        return services;
    }

    /// <summary>
    /// Configura los repositorios
    /// </summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<IComprobanteRepository, ComprobanteRepository>();
        services.AddScoped<IPuntoVentaRepository, PuntoVentaRepository>();
        services.AddScoped<IPlanLimitRepository, PlanLimitRepository>();
        services.AddScoped<IMonedaRepository, MonedaRepository>();
        services.AddScoped<IDescuentoCantidadRepository, DescuentoCantidadRepository>();
        services.AddScoped<ISecuenciaComprobanteRepository, SecuenciaComprobanteRepository>();

        return services;
    }

    /// <summary>
    /// Configura los servicios de aplicación
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<IPuntoVentaService, PuntoVentaService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<ICatalogoService, CatalogoService>();
        services.AddScoped<IImportService, ImportService>();
        services.AddScoped<IComprobanteService, ComprobanteService>();
        services.AddScoped<IReporteService, ReporteService>();

        return services;
    }

    /// <summary>
    /// Configura los servicios de infraestructura
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configuraciones
        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        services.Configure<ArcaSettings>(configuration.GetSection("Arca"));

        // Servicios de identidad
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddHttpContextAccessor();

        // Servicios externos
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IStorageService, StorageService>();
        services.AddScoped<IQrCodeService, QrCodeService>();
        services.AddScoped<IPdfService, PdfService>();
        services.AddScoped<IArcaAuthService, ArcaAuthService>();
        services.AddScoped<IArcaFacturacionService, ArcaFacturacionService>();
        services.AddScoped<IArcaService, ArcaService>();

        // HTTP Client para ARCA
        services.AddHttpClient("ARCA", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Cache para tickets ARCA
        services.AddMemoryCache();

        return services;
    }

    /// <summary>
    /// Configura AutoMapper
    /// </summary>
    public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        return services;
    }

    /// <summary>
    /// Configura FluentValidation
    /// </summary>
    public static IServiceCollection AddValidation(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddFluentValidationClientsideAdapters();
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        return services;
    }

    /// <summary>
    /// Configura Swagger/OpenAPI
    /// </summary>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "HolBill API",
                Version = "v1",
                Description = "API de facturación electrónica HolBill - Ecosistema HolSoft",
                Contact = new OpenApiContact
                {
                    Name = "HolBill Support",
                    Email = "soporte@holbill.com"
                }
            });

            // Configurar autenticación JWT en Swagger
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Ingrese el token JWT en el formato: Bearer {token}"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            // Incluir comentarios XML si existen
            var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly);
            foreach (var xmlFile in xmlFiles)
            {
                options.IncludeXmlComments(xmlFile, includeControllerXmlComments: true);
            }
        });

        return services;
    }

    /// <summary>
    /// Configura CORS
    /// </summary>
    public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
            ?? new[] { "http://localhost:4200" };

        services.AddCors(options =>
        {
            options.AddPolicy("HolBillCors", builder =>
            {
                builder
                    .WithOrigins(allowedOrigins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials()
                    .WithExposedHeaders("Token-Expired");
            });
        });

        return services;
    }

    /// <summary>
    /// Configura Rate Limiting
    /// </summary>
    public static IServiceCollection AddRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Límite global
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.User?.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = 1000,
                        Window = TimeSpan.FromMinutes(1)
                    }
                )
            );

            // Política para login (más restrictiva)
            options.AddPolicy("login", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(5)
                    }
                )
            );

            // Política para registro
            options.AddPolicy("register", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = 3,
                        Window = TimeSpan.FromHours(1)
                    }
                )
            );

            // Política para recuperación de contraseña
            options.AddPolicy("forgot-password", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = 3,
                        Window = TimeSpan.FromHours(1)
                    }
                )
            );
        });

        return services;
    }

    /// <summary>
    /// Configura los Controllers con filtros
    /// </summary>
    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        })
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });

        // Suprimir validación automática de ModelState (usamos FluentValidation)
        services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

        return services;
    }
}
