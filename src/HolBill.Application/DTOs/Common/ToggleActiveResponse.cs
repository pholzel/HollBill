namespace HolBill.Application.DTOs.Common;

public record ToggleActiveResponse(
    Guid Id,
    bool IsActive
);
