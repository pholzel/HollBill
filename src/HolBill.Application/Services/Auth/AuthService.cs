using AutoMapper;
using HolBill.Application.DTOs.Auth;
using HolBill.Application.Interfaces;
using HolBill.Application.Interfaces.External;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;

using HolBill.Application.Services.Auth;
namespace HolBill.Application.Services.Auth;

/// <summary>
/// Servicio de autenticación y gestión de usuarios.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        IPasswordHasher passwordHasher,
        IEmailService emailService,
        ICurrentUserService currentUser,
        IMapper mapper,
        ILogger<AuthService> logger)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
        _currentUser = currentUser;
        _mapper = mapper;
        _logger = logger;
    }
    
/// <inheritdoc />
    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        // Verificar si el email ya existe
        if (await _unitOfWork.Users.ExisteEmailAsync(request.Email, null, ct))
        {
            throw new ValidationException("EMAIL_EXISTS", "El email ya está registrado");
        }

        // TenantService o donde se cree/actualice Tenant
        if (string.IsNullOrWhiteSpace(request.Tenant.Cuit))
        {
            throw new ValidationException("CUIT_REQUIRED", 
                "El CUIT es requerido para emitir comprobantes electrónicos");
        }

        // Verificar si el CUIT ya existe
        if (await _unitOfWork.Tenants.ExisteCuitAsync(request.Tenant.Cuit, null, ct))
        {
            throw new ValidationException("CUIT_EXISTS", "El CUIT ya está registrado");
        }

        // Usar ExecuteInTransactionAsync para compatibilidad con ExecutionStrategy
        var (user, tenant) = await _unitOfWork.ExecuteInTransactionAsync(async (cancellationToken) =>
        {
            // Obtener plan gratuito
            var planGratuito = await _unitOfWork.PlanLimits.GetPlanGratuitoAsync(cancellationToken)
                ?? throw new DomainException("PLAN_NOT_FOUND", "No se encontró el plan gratuito");

            // Crear tenant
            var newTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                PlanId = planGratuito.Id,
                Cuit = request.Tenant.Cuit,
                RazonSocial = request.Tenant.RazonSocial,
                NombreFantasia = request.Tenant.NombreFantasia,
                Email = (request.Tenant.Email ?? request.Email).ToLowerInvariant(),
                Telefono = request.Tenant.Telefono,
                CondicionIva = Enum.Parse<CondicionIva>(request.Tenant.CondicionIva),
                Domicilio = request.Tenant.Domicilio,
                FechaInicioActividades = request.Tenant.FechaInicioActividades,
                IsActive = true,
                IsDeleted = false
            };

            await _unitOfWork.Tenants.AddAsync(newTenant, cancellationToken);

            // Crear usuario
            var tokenVerificacion = GenerarTokenAleatorio();
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                TenantId = newTenant.Id,
                Email = request.Email.ToLowerInvariant(),
                PasswordHash = _passwordHasher.Hash(request.Password),
                Nombre = request.Nombre,
                Rol = RolUsuario.OWNER,
                EmailVerificado = false,
                TokenVerificacion = tokenVerificacion,
                TokenExpiracion = DateTime.UtcNow.AddDays(1),
                IsActive = true,
                IsDeleted = false
            };

            await _unitOfWork.Users.AddAsync(newUser, cancellationToken);

            // Crear punto de venta por defecto
            var puntoVenta = new PuntoVenta
            {
                Id = Guid.NewGuid(),
                TenantId = newTenant.Id,
                Numero = 1,
                Nombre = "Principal",
                IsDefault = true,
                IsActive = true,
                IsDeleted = false,
                CreatedBy = newUser.Id
            };

            await _unitOfWork.PuntosVenta.AddAsync(puntoVenta, cancellationToken);

            // NOTA: SaveChanges y Commit se manejan automáticamente en ExecuteInTransactionAsync
            return (newUser, newTenant);
        }, ct);

        // Enviar email de verificación (fuera de la transacción)
        await _emailService.EnviarVerificacionEmailAsync(user.Email, user.Nombre, user.TokenVerificacion!, ct);

        _logger.LogInformation("Usuario registrado: {Email}, Tenant: {TenantId}", user.Email, tenant.Id);

        return new RegisterResponse(
            user.Id,
            user.Email,
            user.Nombre,
            tenant.Id,
            "Se ha enviado un email de verificación");
    }
    
    /// <inheritdoc />
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email.ToLowerInvariant(), ct);

        if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("INVALID_CREDENTIALS", "Email o contraseña incorrectos");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedException("ACCOUNT_DISABLED", "La cuenta está deshabilitada");
        }

        if (!user.EmailVerificado)
        {
            throw new UnauthorizedException("EMAIL_NOT_VERIFIED", "El email no ha sido verificado");
        }

        var tenant = await _unitOfWork.Tenants.GetByIdAsync(user.TenantId, ct)
            ?? throw new NotFoundException("Tenant", user.TenantId);

        var plan = await _unitOfWork.PlanLimits.GetByIdAsync(tenant.PlanId, ct)
            ?? throw new NotFoundException("Plan", tenant.PlanId);

        // Generar tokens
        var accessToken = _jwtService.GenerateAccessToken(user, tenant);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Guardar refresh token
        user.RefreshToken = _passwordHasher.Hash(refreshToken);
        user.RefreshTokenExpiracion = DateTime.UtcNow.AddDays(7);
        user.UltimoLogin = DateTime.UtcNow;

        await _unitOfWork.Users.UpdateAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Login exitoso: {Email}", user.Email);

        return new LoginResponse
        { 
            AccessToken =  accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 3600,
            User = new UserDto
            { 
                Id = user.Id, 
                Email = user.Email, 
                Nombre = user.Nombre, 
                Rol = user.Rol.ToString() 
            },
            Tenant = new TenantBasicDto
            ( 
                tenant.Id,
                tenant.RazonSocial,
                tenant.CondicionIva.ToString(),
                plan.Codigo
            )
        };
    }

    /// <inheritdoc />
    public async Task<LoginResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByRefreshTokenAsync(request.RefreshToken, ct);

        if (user == null || 
            user.RefreshTokenExpiracion < DateTime.UtcNow ||
            !_passwordHasher.Verify(request.RefreshToken, user.RefreshToken ?? ""))
        {
            throw new UnauthorizedException("INVALID_REFRESH_TOKEN", "Token de actualización inválido o expirado");
        }

        var tenant = await _unitOfWork.Tenants.GetByIdAsync(user.TenantId, ct)
            ?? throw new NotFoundException("Tenant", user.TenantId);

        var plan = await _unitOfWork.PlanLimits.GetByIdAsync(tenant.PlanId, ct)
            ?? throw new NotFoundException("Plan", tenant.PlanId);

        // Generar nuevos tokens
        var accessToken = _jwtService.GenerateAccessToken(user, tenant);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Actualizar refresh token
        user.RefreshToken = _passwordHasher.Hash(refreshToken);
        user.RefreshTokenExpiracion = DateTime.UtcNow.AddDays(7);

        await _unitOfWork.Users.UpdateAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 3600,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Nombre = user.Nombre,
                Rol = user.Rol.ToString()
            },
            Tenant = new TenantBasicDto
            (
                tenant.Id,
                tenant.RazonSocial,
                tenant.CondicionIva.ToString(),
                plan.Codigo
            )
        };
    }

    /// <inheritdoc />
    public async Task<MessageResponse> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByTokenVerificacionAsync(request.Token, ct);

        if (user == null || user.TokenExpiracion < DateTime.UtcNow)
        {
            throw new ValidationException("INVALID_TOKEN", "Token de verificación inválido o expirado");
        }

        user.EmailVerificado = true;
        user.TokenVerificacion = null;
        user.TokenExpiracion = null;

        await _unitOfWork.Users.UpdateAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Email verificado: {Email}", user.Email);

        return new MessageResponse { Message = "Email verificado correctamente" };
    }

    /// <inheritdoc />
    public async Task<MessageResponse> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email.ToLowerInvariant(), ct);

        // Siempre retornamos el mismo mensaje para no revelar si el email existe
        if (user != null && user.IsActive)
        {
            var token = GenerarTokenAleatorio();
            user.TokenRecuperacion = token;
            user.TokenExpiracion = DateTime.UtcNow.AddHours(24);

            await _unitOfWork.Users.UpdateAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            await _emailService.EnviarRecuperacionPasswordAsync(user.Email, user.Nombre, token, ct);
        }

        return new MessageResponse 
        {
            Message = "Si el email existe, recibirás instrucciones para restablecer tu contraseña"
        };
    }

    /// <inheritdoc />
    public async Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByTokenRecuperacionAsync(request.Token, ct);

        if (user == null || user.TokenExpiracion < DateTime.UtcNow)
        {
            throw new ValidationException("INVALID_TOKEN", "Token de recuperación inválido o expirado");
        }

        user.PasswordHash = _passwordHasher.Hash(request.Password);
        user.TokenRecuperacion = null;
        user.TokenExpiracion = null;
        user.RefreshToken = null;
        user.RefreshTokenExpiracion = null;

        await _unitOfWork.Users.UpdateAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Contraseña restablecida: {Email}", user.Email);

        return new MessageResponse
        {
            Message = "Contraseña restablecida correctamente"
        };
    }
    /// <summary>
    /// Cambia la contrase�a del usuario autenticado.
    /// </summary>
    public async Task<MessageResponse> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.UserId;
        var user = await _unitOfWork.Users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("Usuario", userId);

        // Verificar contrase�a actual
        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException("INVALID_PASSWORD", "La contrase�a actual es incorrecta");
        }

        // Actualizar contrase�a
        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        user.RefreshToken = null;
        user.RefreshTokenExpiracion = null;

        await _unitOfWork.Users.UpdateAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Contrase�a cambiada: {UserId}", userId);

        return new MessageResponse
        { 
            Message = "Contrasea cambiada correctamente" 
        };
    }

    private static string GenerarTokenAleatorio()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            .Replace("/", "_")
            .Replace("+", "-")
            .Replace("=", "");
    }
}
