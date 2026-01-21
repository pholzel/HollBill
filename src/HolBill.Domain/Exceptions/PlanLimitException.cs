namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción cuando se alcanza un límite del plan.
/// </summary>
public class PlanLimitException : DomainException
{
    /// <summary>
    /// Nombre del límite alcanzado (ej: "clientes", "productos", "facturas")
    /// </summary>
    public string? LimitName { get; }

    /// <summary>
    /// Valor máximo permitido por el plan
    /// </summary>
    public int? MaxAllowed { get; }

    /// <summary>
    /// Valor actual
    /// </summary>
    public int? CurrentValue { get; }

    public PlanLimitException(string message)
        : base("PLAN_LIMIT_REACHED", message)
    {
    }

    public PlanLimitException(string limitName, int maxAllowed, int currentValue)
        : base("PLAN_LIMIT_REACHED", $"Se alcanzó el límite de {limitName} del plan ({maxAllowed})")
    {
        LimitName = limitName;
        MaxAllowed = maxAllowed;
        CurrentValue = currentValue;
    }

    public PlanLimitException(string code, string message)
        : base(code, message)
    {
    }
}
