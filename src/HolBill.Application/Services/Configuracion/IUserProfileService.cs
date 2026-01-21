using HolBill.Application.DTOs.Configuracion;

namespace HolBill.Application.Services.Configuracion;

public interface IUserProfileService
{
    Task<UserProfileDto> GetProfileAsync(CancellationToken ct = default);
    Task<UserProfileDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken ct = default);
    Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
}
