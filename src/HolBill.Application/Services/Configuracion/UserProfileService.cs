using AutoMapper;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Interfaces;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace HolBill.Application.Services.Configuracion;

/// <summary>
/// Servicio para gestión del perfil de usuario.
/// </summary>
public class UserProfileService : IUserProfileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;
    private readonly ILogger<UserProfileService> _logger;

    public UserProfileService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IPasswordHasher passwordHasher,
        IMapper mapper,
        ILogger<UserProfileService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<UserProfileDto> GetProfileAsync(CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(_currentUser.UserId, ct);

        if (user == null)
        {
            throw new NotFoundException("Usuario", _currentUser.UserId);
        }

        return new UserProfileDto
        (
            user.Id,
            user.Email,
            user.Nombre,
            user.Rol.ToString(),
            user.EmailVerificado,
            user.UltimoLogin
        );
    }

    /// <inheritdoc />
    public async Task<UserProfileDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(_currentUser.UserId, ct);

        if (user == null)
        {
            throw new NotFoundException("Usuario", _currentUser.UserId);
        }

        user.Nombre = request.Nombre ?? user.Nombre;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = _currentUser.UserId;

        await _unitOfWork.Users.UpdateAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Perfil de usuario actualizado: {UserId}", user.Id);

        return new UserProfileDto
        (
            user.Id,
            user.Email,
            user.Nombre,
            user.Rol.ToString(),
            user.EmailVerificado,
            user.UltimoLogin
        );
    }

    /// <inheritdoc />
    public async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(_currentUser.UserId, ct);

        if (user == null)
        {
            throw new NotFoundException("Usuario", _currentUser.UserId);
        }

        // Verificar contraseña actual
        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException("INVALID_PASSWORD", "La contraseña actual es incorrecta");
        }

        // Verificar que la nueva contraseña coincida con la confirmación
        if (request.NewPassword != request.ConfirmPassword)
        {
            throw new ValidationException("PASSWORD_MISMATCH", "Las contraseñas no coinciden");
        }

        // Validar fortaleza de la nueva contraseña
        ValidatePasswordStrength(request.NewPassword);

        // Actualizar contraseña
        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = _currentUser.UserId;

        await _unitOfWork.Users.UpdateAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Contraseña actualizada para usuario: {UserId}", user.Id);
    }

    /// <inheritdoc />
    public async Task UpdateLastLoginAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, ct);

        if (user != null)
        {
            user.UltimoLogin = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }

    private static void ValidatePasswordStrength(string password)
    {
        var errors = new List<string>();

        if (password.Length < 8)
        {
            errors.Add("La contraseña debe tener al menos 8 caracteres");
        }

        if (!password.Any(char.IsDigit))
        {
            errors.Add("La contraseña debe contener al menos un número");
        }

        if (!password.Any(char.IsUpper))
        {
            errors.Add("La contraseña debe contener al menos una letra mayúscula");
        }

        if (errors.Any())
        {
            throw new ValidationException("WEAK_PASSWORD", string.Join(". ", errors));
        }
    }
}
