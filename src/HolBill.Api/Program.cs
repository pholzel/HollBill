// ============================================
// ARCHIVO: src/HolBill.Api/Program.cs
// CORREGIDO: Llamadas a métodos de extensión
// ============================================

using HolBill.Infrastructure.Data.Context;  // Para HolBillDbContext
using HolBill.Api.Extensions;               // Para AddApplicationServices(), AddInfrastructureServices(), AddValidation(), etc.
using HolBill.Api.Middlewares;              // Para ExceptionHandlingMiddleware, etc.using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

using HolBill.Application.Interfaces.External;
using HolBill.Infrastructure.Services.Arca;
using HolBill.Infrastructure.Services.Import;

using Microsoft.AspNetCore.Authentication.JwtBearer;

using HolBill.Infrastructure.Configuration;

// Habilitar comportamiento legacy de timestamps para PostgreSQL
// Esto permite usar DateTime con Kind=UTC en columnas 'timestamp without time zone'
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Configurar Serilog temprano
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    // NOTA: .Enrich.WithMachineName() requiere Serilog.Enrichers.Environment
    // Por ahora lo comentamos o agregamos el paquete
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/holbill-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Iniciando HolBill API...");
    
    var builder = WebApplication.CreateBuilder(args);
    
    // Usar Serilog
    builder.Host.UseSerilog();
    
    // =====================================================
    // CONFIGURACIÓN DE SERVICIOS
    // =====================================================
    
    // DbContext
    builder.Services.AddDbContext<HolBillDbContext>(options =>
    {
        options.UseNpgsql(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly("HolBill.Infrastructure");
                // NOTA: Para reintentos desactivados temporalmente por incompatibilidad con transacciones manuales
                // Para habilitar reintentos, implementar ExecutionStrategy pattern
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null);
            });
        
        if (builder.Environment.IsDevelopment())
        {
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
        }
    });
    
    // Servicios de la aplicación (Application + Infrastructure)
    builder.Services.AddApplicationServices();
    builder.Services.AddInfrastructureServices(builder.Configuration);
    builder.Services.AddRepositories();    
    
    builder.Services.AddScoped<IFileParserService, FileParserService>();
    builder.Services.AddScoped<IArcaService, ArcaService>();
    // builder.Services.AddScoped<IFileParserService, FileParserServiceStub>();
    // builder.Services.AddScoped<IArcaService, ArcaServiceStub>();

    // AutoMapper
    builder.Services.AddAutoMapperProfiles();
    
    // HTTP Context Accessor (para CurrentUserService)
    builder.Services.AddHttpContextAccessor();
    
    // Controllers con configuración JSON
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
            options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        });
    
    // FluentValidation
    // CORREGIDO: AddValidation() en lugar de AddValidationServices()
    builder.Services.AddValidation();
    
    builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

    // Autenticación JWT
    var jwtSecret = builder.Configuration["Jwt:Secret"] 
        ?? throw new InvalidOperationException("JWT Secret no configurado");
    var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "HolBill";
    var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "HolBillApp";
    
    builder.Services.AddAuthentication(options =>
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
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.Zero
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
    
    // Autorización
    builder.Services.AddAuthorization();
    
    // CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontend", policy =>
        {
            var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
                ?? new[] { "http://localhost:4200" };
            
            policy
                .WithOrigins(origins)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
    });
    
    // API Explorer y Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "HolBill API",
            Version = "v1",
            Description = "API de facturación electrónica para PyMEs argentinas",
            Contact = new Microsoft.OpenApi.Models.OpenApiContact
            {
                Name = "HolSoft",
                Email = "soporte@holzelconsulting.com"
            }
        });
        
        // JWT en Swagger
        options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Description = "JWT Authorization header. Ejemplo: \"Bearer {token}\"",
            Name = "Authorization",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });
        
        options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
        
        // Incluir comentarios XML
        var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath);
        }
    });
    
    // Health Checks
    // NOTA: AddNpgSql requiere AspNetCore.HealthChecks.NpgSql
    // Por ahora usamos check básico o agregamos el paquete
    builder.Services.AddHealthChecks();
//        .AddDbContextCheck<HolBillDbContext>("database");
    
    // =====================================================
    // CONSTRUCCIÓN DE LA APLICACIÓN
    // =====================================================
    
    var app = builder.Build();
    
    // =====================================================
    // PIPELINE DE MIDDLEWARES
    // =====================================================
    
    // Exception handling primero
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    
    // Logging de requests
    app.UseMiddleware<RequestLoggingMiddleware>();

    // Security headers
    app.UseMiddleware<SecurityHeadersMiddleware>();

    // ELIMINADO: Serilog request logging (duplicado con RequestLoggingMiddleware)
    // app.UseSerilogRequestLogging(options =>
    // {
    //     options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms";
    // });
    
    // Swagger (solo en desarrollo o staging)
    if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "HolBill API v1");
            options.RoutePrefix = "swagger";
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
        });
    }
    
    // Ejecutar seed automáticamente en Development
    if (app.Environment.IsDevelopment())
    {
        await app.MigrateDatabaseAsync();
    }

    // HTTPS redirection
    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
        app.UseHsts();
    }
    
    // CORS
    app.UseCors("AllowFrontend");
    
    // Autenticación y autorización
    app.UseAuthentication();
    app.UseAuthorization();
    
    // Controllers
    app.MapControllers();
    
    // Health checks
    app.MapHealthChecks("/health");
    
    // Información de inicio
    Log.Information("HolBill API iniciada correctamente");
    Log.Information("Ambiente: {Environment}", app.Environment.EnvironmentName);
    Log.Information("URLs: {Urls}", string.Join(", ", app.Urls));
    
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación falló al iniciar");
}
finally
{
    Log.CloseAndFlush();
}

// Clase parcial para tests de integración
public partial class Program { }