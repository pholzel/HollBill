/// <summary>
/// Mapea un Comprobante a ComprobanteParaEmitir para enviar a ARCA
/// </summary>
private ComprobanteParaEmitir MapToComprobanteParaEmitir(Comprobante comprobante)
{
    // Determinar concepto (1=Productos, 2=Servicios, 3=Ambos)
    // Por defecto usamos 1 (Productos)
    var concepto = 1;

    // Agrupar detalles por alÃ­cuota para ARCA
    var detallesIva = comprobante.Detalles
        .Where(d => d.AlicuotaIva > 0)
        .GroupBy(d => d.AlicuotaIva)
        .Select(g => new DetalleIvaArca(
            IdAlicuota: GetCodigoAlicuotaArca(g.Key),
            BaseImponible: g.Sum(d => d.Subtotal),
            Importe: g.Sum(d => d.MontoIva)
        ))
        .ToList();

    // Calcular importes exentos y no gravados
    // Exento: Items con alícuota IVA = 0%
    var importeExento = comprobante.Detalles
        .Where(d => d.AlicuotaIva == 0)
        .Sum(d => d.Subtotal);

    // No Gravado: Operaciones no alcanzadas por IVA (exportaciones, etc.)
    // Por ahora = 0 ya que no tenemos un campo específico para distinguirlo de exento
    var importeNoGravado = 0m;

    // Comprobante asociado para NC/ND
    ComprobanteAsociadoArca? comprobanteAsociado = null;
    if (comprobante.ComprobanteRel != null && comprobante.EsNotaCreditoDebito)
    {
        comprobanteAsociado = new ComprobanteAsociadoArca(
            Tipo: GetCodigoTipoComprobanteArca(comprobante.ComprobanteRel.TipoComprobante),
            PuntoVenta: comprobante.ComprobanteRel.PuntoVenta?.Numero ?? 1,
            Numero: comprobante.ComprobanteRel.NumeroComprobante ?? 0,
            Cuit: comprobante.Tenant?.Cuit ?? "",
            Fecha: comprobante.ComprobanteRel.Fecha
        );
    }

    return new ComprobanteParaEmitir(
        PuntoVenta: comprobante.PuntoVenta?.Numero ?? 1,
        Tipo: GetCodigoTipoComprobanteArca(comprobante.TipoComprobante),
        Fecha: comprobante.Fecha,
        DocTipoCliente: GetCodigoTipoDocumentoArca(comprobante.ClienteTipoDoc),
        DocNumeroCliente: comprobante.ClienteNumeroDoc,
        Concepto: concepto,
        ImporteTotal: comprobante.Total,
        ImporteNeto: comprobante.Subtotal,
        ImporteIva: comprobante.TotalIva,
        ImporteExento: importeExento,
        ImporteNoGravado: importeNoGravado,
        MonedaCodigo: comprobante.Moneda?.Codigo ?? "PES",
        TipoCambio: comprobante.TipoCambio,
        DetallesIva: detallesIva,
        ComprobanteAsociado: comprobanteAsociado
    );
}
