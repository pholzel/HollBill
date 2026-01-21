// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/MeController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 8
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Services.Configuracion;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para el perfil del usuario actual.
/// </summary>
[ApiController]
[Route("api/v1/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly IUserProfileService _userProfileService;

    public MeController(IUserProfileService userProfileService)
    {
        _userProfileService = userProfileService;
    }

    /// <summary>
    /// Obtiene el perfil del usuario actual.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken ct)
    {
        var result = await _userProfileService.GetProfileAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Actualiza el perfil del usuario actual.
    /// </summary>
    [HttpPut]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken ct)
    {
        var result = await _userProfileService.UpdateProfileAsync(request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Cambia la contraseña del usuario actual.
    /// </summary>
    [HttpPut("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken ct)
    {
        await _userProfileService.ChangePasswordAsync(request, ct);
        return NoContent();
    }
}