using HolBill.Application.Interfaces.External;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HolBill.Infrastructure.Services.Pdf;

/// <summary>
/// Servicio de generación de PDFs usando QuestPDF
/// </summary>
public class PdfService : IPdfService
{
    private readonly ILogger<PdfService> _logger;
    private readonly IQrCodeService _qrCodeService;

    public PdfService(
        ILogger<PdfService> logger,
        IQrCodeService qrCodeService)
    {
        _logger = logger;
        _qrCodeService = qrCodeService;

        // Configurar licencia de QuestPDF (Community es gratuita para uso comercial limitado)
        QuestPDF.Settings.License = LicenseType.Community;
    }

    /// <summary>
    /// Genera el PDF de un comprobante fiscal
    /// </summary>
    public async Task<byte[]> GenerarComprobantePdfAsync(ComprobantePdfData data, CancellationToken ct = default)
    {
        try
        {
            // Generar QR code
            byte[]? qrImage = null;
            if (!string.IsNullOrEmpty(data.CAE))
            {

                // ✅ Validar y parsear CUIT del emisor
                var cuitEmisor = 0L;
                if (!string.IsNullOrWhiteSpace(data.EmisorCuit))
                {
                    var cuitLimpio = data.EmisorCuit.Replace("-", "").Trim();
                    if (long.TryParse(cuitLimpio, out var cuit))
                    {
                        cuitEmisor = cuit;
                    }
                }           

                // ✅ Validar y parsear número de documento del cliente
                var numeroDocReceptor = 0L;
                if (!string.IsNullOrWhiteSpace(data.ClienteNumeroDoc))
                {
                    var numeroLimpio = data.ClienteNumeroDoc.Replace("-", "").Trim();
                    if (long.TryParse(numeroLimpio, out var numero))
                    {
                        numeroDocReceptor = numero;
                    }
                }

                var qrData = new QrComprobanteData(
                    Fecha: data.Fecha,
                    Cuit: cuitEmisor,
                    PuntoVenta: data.PuntoVenta,
                    TipoComprobante: MapTipoComprobanteArca(data.TipoComprobante),
                    NumeroComprobante: data.Numero,
                    Importe: data.Total,
                    Moneda: data.MonedaCodigo,
                    Cotizacion: data.TipoCambio,
                    TipoDocReceptor: MapTipoDocumentoArca(data.ClienteTipoDoc),
                    NumeroDocReceptor: numeroDocReceptor,
                    CodigoAutorizacion: data.CAE
                );
                qrImage = _qrCodeService.GenerarImagenQr(qrData.ToString());
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, data));
                    page.Content().Element(c => ComposeContent(c, data));
                    page.Footer().Element(c => ComposeFooter(c, data, qrImage));
                });
            });

            var pdfBytes = document.GeneratePdf();

            _logger.LogInformation(
                "PDF generado para {Tipo} {Numero}",
                data.TipoComprobante,
                FormatearNumeroComprobante(data.TipoComprobante, data.PuntoVenta, data.Numero));

            return await Task.FromResult(pdfBytes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generando PDF de comprobante");
            throw;
        }
    }

    #region Composición del PDF

    // ============================================
    // ARCHIVO: src/HolBill.Infrastructure/Services/Pdf/PdfService.cs
    // MÉTODO: ComposeHeader - VERSIÓN CORREGIDA
    // FIX: Envolver en Column para permitir múltiples elementos
    // LÍNEA: ~40699-40762
    // ============================================

    private void ComposeHeader(IContainer container, ComprobantePdfData data)
    {
        // ✅ FIX: Envolver todo en un Column para permitir múltiples hijos
        container.Column(column =>
        {
            // Contenido del header
            column.Item().Row(row =>
            {
                // Columna izquierda - Datos del emisor
                row.RelativeItem().Column(col =>
                {
                    if (data.EmisorLogo != null)
                    {
                        col.Item().Height(60).Image(data.EmisorLogo);
                    }

                    col.Item().Text(data.EmisorRazonSocial).Bold().FontSize(14);
                    
                    if (!string.IsNullOrEmpty(data.EmisorNombreFantasia))
                    {
                        col.Item().Text(data.EmisorNombreFantasia).FontSize(11);
                    }

                    col.Item().Text($"CUIT: {FormatCuit(data.EmisorCuit)}");
                    col.Item().Text($"Condición IVA: {GetCondicionIvaDescripcion(data.EmisorCondicionIva)}");
                    col.Item().Text(data.EmisorDomicilio);
                    
                    if (!string.IsNullOrEmpty(data.EmisorDomicilio))
                    {
                        col.Item().Text($"{data.EmisorDomicilio}");
                    }

                    col.Item().Text($"Inicio de Actividades: {data.EmisorInicioActividades:dd/MM/yyyy}");
                });

                // Columna central - Tipo de comprobante
                row.ConstantItem(120).Column(col =>
                {
                    col.Item().AlignCenter().Text(GetLetraComprobante(data.TipoComprobante))
                        .Bold().FontSize(36);
                    
                    col.Item().AlignCenter().Text($"Cód. {MapTipoComprobanteArca(data.TipoComprobante):D2}")
                        .FontSize(8);
                });

                // Columna derecha - Datos del comprobante
                row.RelativeItem().Column(col =>
                {
                    col.Item().AlignRight().Text(GetTipoComprobanteDescripcion(data.TipoComprobante))
                        .Bold().FontSize(14);
                    
                    col.Item().AlignRight().Text($"Nº {FormatearNumeroComprobante(data.TipoComprobante, data.PuntoVenta, data.Numero)}")
                        .Bold().FontSize(12);
                    
                    col.Item().AlignRight().Text($"Fecha: {data.Fecha:dd/MM/yyyy}");

                    if (data.ComprobanteRelacionado != null)
                    {
                        col.Item().Height(10);
                        col.Item().AlignRight().Text("Comprobante asociado:").FontSize(8);
                        col.Item().AlignRight().Text(data.ComprobanteRelacionado?.ToString()).FontSize(9);
                    }
                });
            });

            // ✅ FIX: Ahora la línea separadora es un hijo del Column (no del container original)
            column.Item().PaddingTop(15).LineHorizontal(1).LineColor(Colors.Grey.Medium);
        });
    }
    
    private void ComposeContent(IContainer container, ComprobantePdfData data)
    {
        container.PaddingVertical(10).Column(col =>
        {
            // Datos del cliente
            col.Item().Element(c => ComposeClienteSection(c, data));

            col.Item().Height(15);

            // Tabla de detalles
            col.Item().Element(c => ComposeDetallesTable(c, data));

            col.Item().Height(15);

            // Totales
            col.Item().Element(c => ComposeTotales(c, data));

            // Observaciones
            if (!string.IsNullOrEmpty(data.Observaciones))
            {
                col.Item().Height(15);
                col.Item().Text("Observaciones:").Bold();
                col.Item().Text(data.Observaciones);
            }
        });
    }

    private void ComposeClienteSection(IContainer container, ComprobantePdfData data)
    {
        container.Border(1).BorderColor(Colors.Grey.Lighten1).Padding(10).Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("CLIENTE").Bold().FontSize(9);
                    c.Item().Text(data.ClienteRazonSocial).Bold();
                });

                row.RelativeItem().AlignRight().Column(c =>
                {
                    c.Item().Text($"{data.ClienteTipoDoc}: {FormatDocumento(data.ClienteTipoDoc, data.ClienteNumeroDoc)}");
                    c.Item().Text($"Condición IVA: {GetCondicionIvaDescripcion(data.ClienteCondicionIva)}");
                });
            });

            if (!string.IsNullOrEmpty(data.ClienteDomicilio))
            {
                col.Item().Text(data.ClienteDomicilio).FontSize(9);
            }
        });
    }

    private void ComposeDetallesTable(IContainer container, ComprobantePdfData data)
    {
        var discriminaIva = data.TipoComprobante.EndsWith("A");
        var esRemito = data.TipoComprobante == "RX";

        container.Table(table =>
        {
            // Definir columnas
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(40);   // Cantidad
                columns.ConstantColumn(60);   // Unidad de Medida
                columns.RelativeColumn(3);    // Descripción

                if (!esRemito)
                {
                    // Solo mostrar columnas de precios si NO es remito
                    columns.ConstantColumn(60);    // P. Unitario
                    if (data.Detalles.Any(d => d.DescuentoPct > 0))
                    {
                        columns.ConstantColumn(50); // Descuento
                    }
                    if (discriminaIva)
                    {
                        columns.ConstantColumn(50); // Alícuota IVA
                    }
                    columns.ConstantColumn(80);    // Subtotal
                }
            });

            // Header
            table.Header(header =>
            {
                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Cant.").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("U.M.").Bold();
                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Descripción").Bold();

                if (!esRemito)
                {
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).AlignRight().Text("P. Unit.").Bold();

                    if (data.Detalles.Any(d => d.DescuentoPct > 0))
                    {
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).AlignRight().Text("Dto.").Bold();
                    }

                    if (discriminaIva)
                    {
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).AlignRight().Text("IVA").Bold();
                    }

                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).AlignRight().Text("Subtotal").Bold();
                }
            });

            // Filas de detalle
            foreach (var detalle in data.Detalles)
            {
                var bgColor = data.Detalles.ToList().IndexOf(detalle) % 2 == 0
                    ? Colors.White
                    : Colors.Grey.Lighten4;

                table.Cell().Background(bgColor).Padding(5)
                    .Text($"{detalle.Cantidad:N2}");

                table.Cell().Background(bgColor).Padding(5)
                    .Text(detalle.UnidadMedida);

                table.Cell().Background(bgColor).Padding(5).Column(c =>
                {
                    c.Item().Text(detalle.Descripcion);
                    if (!string.IsNullOrEmpty(detalle.Codigo))
                    {
                        c.Item().Text($"Cód: {detalle.Codigo}").FontSize(8).FontColor(Colors.Grey.Medium);
                    }
                });

                if (!esRemito)
                {
                    table.Cell().Background(bgColor).Padding(5).AlignRight()
                        .Text(FormatMonto(detalle.PrecioUnitario, data.MonedaSimbolo));

                    if (data.Detalles.Any(d => d.DescuentoPct > 0))
                    {
                        table.Cell().Background(bgColor).Padding(5).AlignRight()
                            .Text(detalle.DescuentoPct > 0 ? $"{detalle.DescuentoPct:N2}%" : "-");
                    }

                    if (discriminaIva)
                    {
                        table.Cell().Background(bgColor).Padding(5).AlignRight()
                            .Text($"{detalle.AlicuotaIva:N1}%");
                    }

                    table.Cell().Background(bgColor).Padding(5).AlignRight()
                        .Text(FormatMonto(detalle.Subtotal, data.MonedaSimbolo));
                }
            }
        });
    }

    private void ComposeTotales(IContainer container, ComprobantePdfData data)
    {
        var discriminaIva = data.TipoComprobante.EndsWith("A");
        var esRemito = data.TipoComprobante == "RX";

        // Los remitos NO muestran totales (no son presupuestos, solo documentan entrega)
        if (esRemito)
        {
            container.AlignRight().Width(300).Column(col =>
            {
                col.Item().PaddingTop(10).Text("* Remito sin valor fiscal")
                    .FontSize(9)
                    .FontColor(Colors.Grey.Medium)
                    .Italic();
            });
            return;
        }

        // Para facturas y NC/ND, mostrar totales normalmente
        container.AlignRight().Width(250).Column(col =>
        {
            if (discriminaIva)
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Text("Subtotal:");
                    row.ConstantItem(100).AlignRight().Text(FormatMonto(data.Subtotal, data.MonedaSimbolo));
                });

                // Desglose por alícuota
                var alicuotas = data.Detalles
                    .GroupBy(d => d.AlicuotaIva)
                    .Where(g => g.Key > 0)
                    .OrderBy(g => g.Key);

                foreach (var alicuota in alicuotas)
                {
                    var baseImponible = alicuota.Sum(d => d.Subtotal);
                    var montoIva = alicuota.Sum(d => d.MontoIva);

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"IVA {alicuota.Key:N1}%:");
                        row.ConstantItem(100).AlignRight().Text(FormatMonto(montoIva, data.MonedaSimbolo));
                    });
                }

                col.Item().Height(5);
            }

            // Total
            col.Item().BorderTop(1).PaddingTop(5).Row(row =>
            {
                row.RelativeItem().Text("TOTAL:").Bold().FontSize(12);
                row.ConstantItem(100).AlignRight().Text(FormatMonto(data.Total, data.MonedaSimbolo))
                    .Bold().FontSize(12);
            });

            // Moneda si no es ARS
            if (data.MonedaCodigo != "ARS" && data.TipoCambio != 1)
            {
                col.Item().Text($"Tipo de cambio: {data.TipoCambio:N6}").FontSize(8);
            }
        });
    }

    private void ComposeFooter(IContainer container, ComprobantePdfData data, byte[]? qrImage)
    {
        container.Column(col =>
        {
            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);
            col.Item().Height(10);

            col.Item().Row(row =>
            {
                // QR Code
                if (qrImage != null)
                {
                    row.ConstantItem(100).Column(qrCol =>
                    {
                        qrCol.Item().Height(100).Image(qrImage);
                    });
                }

                // Datos CAE
                row.RelativeItem().AlignCenter().Column(caeCol =>
                {
                    if (!string.IsNullOrEmpty(data.CAE))
                    {
                        caeCol.Item().Text("CAE").Bold();
                        caeCol.Item().Text(data.CAE).FontSize(12);
                        caeCol.Item().Text($"Vencimiento: {data.CAEVencimiento:dd/MM/yyyy}");
                    }
                    else if (data.TipoComprobante == "RX")
                    {
                        caeCol.Item().Text("DOCUMENTO NO VÁLIDO COMO FACTURA").Bold();
                    }
                    else
                    {
                        caeCol.Item().Text("COMPROBANTE SIN CAE").Bold().FontColor(Colors.Red.Medium);
                    }
                });

                // Espacio derecho
                if (qrImage != null)
                {
                    row.ConstantItem(100);
                }
            });

            col.Item().Height(10);
            col.Item().AlignCenter().Text("Comprobante generado por HolBill - Sistema de Facturación Electrónica")
                .FontSize(8).FontColor(Colors.Grey.Medium);
        });
    }

    #endregion

    #region Helpers

    private static string FormatCuit(string cuit)
    {
        if (cuit.Length == 11)
        {
            return $"{cuit[..2]}-{cuit[2..10]}-{cuit[10]}";
        }
        return cuit;
    }

    private static string FormatDocumento(string tipo, string numero)
    {
        if ((tipo == "CUIT" || tipo == "CUIL") && numero.Length == 11)
        {
            return $"{numero[..2]}-{numero[2..10]}-{numero[10]}";
        }
        return numero;
    }

    private static string FormatMonto(decimal monto, string simbolo)
    {
        return $"{simbolo} {monto:N2}";
    }

    private static string GetLetraComprobante(string tipo)
    {
        return tipo.ToUpperInvariant() switch
        {
            "FA" or "NCA" or "NDA" => "A",
            "FB" or "NCB" or "NDB" => "B",
            "FC" or "NCC" or "NDC" => "C",
            "RX" => "X",
            _ => "?"
        };
    }

    private static string GetTipoComprobanteDescripcion(string tipo)
    {
        return tipo.ToUpperInvariant() switch
        {
            "FA" => "FACTURA",
            "FB" => "FACTURA",
            "FC" => "FACTURA",
            "NCA" => "NOTA DE CRÉDITO",
            "NCB" => "NOTA DE CRÉDITO",
            "NCC" => "NOTA DE CRÉDITO",
            "NDA" => "NOTA DE DÉBITO",
            "NDB" => "NOTA DE DÉBITO",
            "NDC" => "NOTA DE DÉBITO",
            "RX" => "REMITO",
            _ => tipo
        };
    }

    private static string GetCondicionIvaDescripcion(string condicion)
    {
        return condicion.ToUpperInvariant() switch
        {
            "RI" => "Responsable Inscripto",
            "MO" => "Monotributista",
            "CF" => "Consumidor Final",
            "EX" => "Exento",
            "NR" => "No Responsable",
            _ => condicion
        };
    }

    private static int MapTipoComprobanteArca(string tipo)
    {
        return tipo.ToUpperInvariant() switch
        {
            "FA" => 1,
            "NDA" => 2,
            "NCA" => 3,
            "FB" => 6,
            "NDB" => 7,
            "NCB" => 8,
            "FC" => 11,
            "NDC" => 12,
            "NCC" => 13,
            _ => 0
        };
    }

    private static int MapTipoDocumentoArca(string tipo)
    {
        return tipo.ToUpperInvariant() switch
        {
            "CUIT" => 80,
            "CUIL" => 86,
            "DNI" => 96,
            _ => 99
        };
    }

    private static string FormatearNumeroComprobante(string tipo, int puntoVenta, long numero)
    {
        var letra = tipo.Last();
        return $"{letra} {puntoVenta:D4}-{numero:D8}";
    }

    #endregion
}
