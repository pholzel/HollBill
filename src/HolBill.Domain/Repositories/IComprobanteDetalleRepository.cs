using HolBill.Domain.Entities;

namespace HolBill.Domain.Repositories;

public interface IComprobanteDetalleRepository : IRepository<ComprobanteDetalle>
{
    Task<IEnumerable<ComprobanteDetalle>> GetByComprobanteIdAsync(Guid comprobanteId, CancellationToken ct = default);
}