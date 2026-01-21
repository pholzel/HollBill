namespace HolBill.Application.DTOs.Comprobantes;

public record ComprobanteEmitidoResponse(
    Guid Id,
    string TipoComprobante,
    long NumeroComprobante,
    string NumeroFormateado,
    DateTime Fecha,
    decimal Total,
    string? CAE,
    DateOnly? CAEVencimiento,
    string Estado,
    string PdfUrl
);

public record EnviarEmailResponse(
    string Message,
    string Estado
);

public record EnviarComprobanteEmailRequest(
    string? Email = null,
    string? Mensaje = null
);
