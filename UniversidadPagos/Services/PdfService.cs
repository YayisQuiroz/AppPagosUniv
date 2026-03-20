using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;
using UniversidadPagos.Models;

namespace UniversidadPagos.Services
{
    public class PdfService
    {
        // ── Singleton ─────────────────────────────────────────────────
        private static PdfService? _instance;
        public static PdfService Instance => _instance ??= new PdfService();

        private PdfService() { }

        // ── Colores ───────────────────────────────────────────────────
        private static readonly XColor AzulOscuro    = XColor.FromArgb(13,  27,  110);
        private static readonly XColor AzulPrincipal = XColor.FromArgb(21,  101, 192);
        private static readonly XColor Verde          = XColor.FromArgb(76,  175, 80);
        private static readonly XColor GrisTexto      = XColor.FromArgb(96,  125, 139);
        private static readonly XColor GrisSeparador  = XColor.FromArgb(220, 220, 220);
        private static readonly XColor Blanco         = XColor.FromArgb(255, 255, 255);
        private static readonly XColor Negro          = XColor.FromArgb(33,  33,  33);
        private static readonly XColor AzulSubtitulo  = XColor.FromArgb(176, 196, 255);
        private static readonly XColor GrisFooter     = XColor.FromArgb(144, 164, 174);

        // ─────────────────────────────────────────────────────────────
        //  GENERAR COMPROBANTE
        // ─────────────────────────────────────────────────────────────
        public async Task<string> GenerarComprobanteAsync(
            PagoPendienteDto pago, Tarjeta tarjeta)
        {
            return await Task.Run(() =>
            {
                // ── Registrar FontResolver ANTES de crear el documento
                GlobalFontSettings.FontResolver = AppFontResolver.Instance;

                var doc  = new PdfDocument();
                doc.Info.Title  = $"Comprobante {pago.ReferenciaNumerica}";
                doc.Info.Author = "ISTM - Servicios Escolares";

                var page = doc.AddPage();
                page.Width  = XUnit.FromCentimeter(21);
                page.Height = XUnit.FromCentimeter(29.7);

                var gfx = XGraphics.FromPdfPage(page);

                // ── Fuentes ───────────────────────────────────────────
                var fNormal    = new XFont(AppFontResolver.NombreNormal, 10);
                var fBold      = new XFont(AppFontResolver.NombreBold,   10);
                var fTitulo    = new XFont(AppFontResolver.NombreBold,   18);
                var fSeccion   = new XFont(AppFontResolver.NombreBold,   10);
                var fPequeno   = new XFont(AppFontResolver.NombreNormal,  8);
                var fSello     = new XFont(AppFontResolver.NombreBold,   26);
                var fTotal     = new XFont(AppFontResolver.NombreBold,   13);
                var fTotalNum  = new XFont(AppFontResolver.NombreBold,   15);

                double pW  = page.Width.Point;
                double pH  = page.Height.Point;
                double mx  = 40;
                double mxr = pW - mx;
                double w   = pW - (mx * 2);
                double y   = 0;

                // ── HEADER ────────────────────────────────────────────
                gfx.DrawRectangle(new XSolidBrush(AzulOscuro), 0, 0, pW, 85);

                gfx.DrawString("Instituto Superior Tecnologico de Monclova",
                    new XFont(AppFontResolver.NombreBold, 13),
                    new XSolidBrush(Blanco),
                    new XRect(mx, 14, w, 20), XStringFormats.TopLeft);

                gfx.DrawString("Servicios de Pagos Escolares",
                    new XFont(AppFontResolver.NombreNormal, 10),
                    new XSolidBrush(AzulSubtitulo),
                    new XRect(mx, 36, w, 16), XStringFormats.TopLeft);

                gfx.DrawString($"Folio: {pago.ReferenciaNumerica}",
                    new XFont(AppFontResolver.NombreNormal, 9),
                    new XSolidBrush(GrisFooter),
                    new XRect(mx, 56, w, 14), XStringFormats.TopLeft);

                y = 100;

                // ── TÍTULO ────────────────────────────────────────────
                gfx.DrawString("COMPROBANTE DE PAGO", fTitulo,
                    new XSolidBrush(AzulPrincipal),
                    new XRect(mx, y, w, 28), XStringFormats.TopLeft);
                y += 28;

                gfx.DrawString($"Fecha de emision: {DateTime.Now:dd/MM/yyyy HH:mm}",
                    fPequeno, new XSolidBrush(GrisTexto),
                    new XRect(mx, y, w, 14), XStringFormats.TopLeft);
                y += 22;

                // ── DATOS DEL ALUMNO ──────────────────────────────────
                y = DibujarSeccion(gfx, "DATOS DEL ALUMNO", mx, y, w, fSeccion);
                y = DibujarFila(gfx, "Nombre:",    pago.NombreAlumno,        mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Matricula:", pago.Matricula,           mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Carrera:",   pago.Carrera,             mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Semestre:",  pago.Semestre.ToString(), mx, y, w, fBold, fNormal, Negro);
                y += 10;

                // ── DETALLE DEL PAGO ──────────────────────────────────
                y = DibujarSeccion(gfx, "DETALLE DEL PAGO", mx, y, w, fSeccion);
                y = DibujarFila(gfx, "Referencia:", pago.ReferenciaNumerica,  mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Concepto:",   pago.Concepto,            mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Periodo:",    pago.Periodo,             mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Monto base:", $"${pago.MontoBase:N2}",  mx, y, w, fBold, fNormal, Negro);

                if (pago.DescuentoBeca > 0)
                    y = DibujarFila(gfx, "Descuento beca:", $"-${pago.DescuentoBeca:N2}", mx, y, w, fBold, fNormal, Verde);

                // Línea separadora
                gfx.DrawLine(new XPen(GrisSeparador, 1), mx, y, mxr, y);
                y += 8;

                // Total
                gfx.DrawRectangle(new XSolidBrush(AzulPrincipal),
                    mx, y, w, 30);
                gfx.DrawString("TOTAL PAGADO:", fTotal,
                    new XSolidBrush(Blanco),
                    new XRect(mx + 10, y + 6, w / 2, 20), XStringFormats.TopLeft);
                gfx.DrawString($"${pago.Total:N2}", fTotalNum,
                    new XSolidBrush(Blanco),
                    new XRect(mx + w / 2, y + 5, w / 2 - 10, 22),
                    XStringFormats.TopRight);
                y += 40;

                // ── MÉTODO DE PAGO ────────────────────────────────────
                y = DibujarSeccion(gfx, "METODO DE PAGO", mx, y, w, fSeccion);

                var ultimos4 = tarjeta.NumeroTarjeta.Length >= 4
                    ? tarjeta.NumeroTarjeta[^4..]
                    : tarjeta.NumeroTarjeta;

                y = DibujarFila(gfx, "Tipo:",    tarjeta.TipoTarjeta,          mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Tarjeta:", $"**** **** **** {ultimos4}", mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Titular:", tarjeta.NombreTitular,        mx, y, w, fBold, fNormal, Negro);
                y = DibujarFila(gfx, "Banco:",   tarjeta.Banco,                mx, y, w, fBold, fNormal, Negro);
                y += 20;

                // ── SELLO PAGADO ──────────────────────────────────────
                double selloW = 160;
                double selloH = 55;
                double selloX = mx + (w / 2) - (selloW / 2);
                gfx.DrawRectangle(new XPen(Verde, 3), selloX, y, selloW, selloH);
                gfx.DrawString("PAGADO", fSello, new XSolidBrush(Verde),
                    new XRect(selloX, y + 8, selloW, selloH),
                    XStringFormats.TopCenter);
                y += selloH + 20;

                // ── LÍNEA PUNTEADA ────────────────────────────────────
                var penDash = new XPen(GrisSeparador, 1) { DashStyle = XDashStyle.Dash };
                gfx.DrawLine(penDash, mx, y, mxr, y);
                y += 12;

                // ── NOTA LEGAL ────────────────────────────────────────
                gfx.DrawString(
                    "Este comprobante es valido como constancia de pago.",
                    fPequeno, new XSolidBrush(GrisTexto),
                    new XRect(mx, y, w, 12), XStringFormats.TopLeft);
                y += 14;

                gfx.DrawString(
                    "Para dudas acuda a la ventanilla de Control Escolar.",
                    fPequeno, new XSolidBrush(GrisTexto),
                    new XRect(mx, y, w, 12), XStringFormats.TopLeft);

                // ── FOOTER ────────────────────────────────────────────
                gfx.DrawRectangle(new XSolidBrush(AzulOscuro),
                    0, pH - 36, pW, 36);
                gfx.DrawString(
                    $"ISTM  |  {DateTime.Now:yyyy}  |  Documento generado digitalmente",
                    fPequeno, new XSolidBrush(GrisFooter),
                    new XRect(0, pH - 22, pW, 14),
                    XStringFormats.TopCenter);

                // ── GUARDAR ───────────────────────────────────────────
                var nombreArchivo = $"Comprobante_{pago.ReferenciaNumerica}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
                var ruta = Path.Combine(FileSystem.AppDataDirectory, nombreArchivo);
                doc.Save(ruta);

                return ruta;
            });
        }

        // ─────────────────────────────────────────────────────────────
        //  HELPERS
        // ─────────────────────────────────────────────────────────────
        private static double DibujarSeccion(XGraphics gfx, string titulo,
            double x, double y, double w, XFont fuente)
        {
            gfx.DrawRectangle(new XSolidBrush(AzulPrincipal), x, y, w, 22);
            gfx.DrawString(titulo, fuente, new XSolidBrush(Blanco),
                new XRect(x + 8, y + 4, w - 8, 16), XStringFormats.TopLeft);
            return y + 28;
        }

        private static double DibujarFila(XGraphics gfx,
            string etiqueta, string valor,
            double x, double y, double w,
            XFont fEtiqueta, XFont fValor, XColor colorValor)
        {
            gfx.DrawString(etiqueta, fEtiqueta, new XSolidBrush(Negro),
                new XRect(x, y, w * 0.35, 16), XStringFormats.TopLeft);

            gfx.DrawString(valor, fValor, new XSolidBrush(colorValor),
                new XRect(x + w * 0.35, y, w * 0.65, 16), XStringFormats.TopLeft);

            gfx.DrawLine(new XPen(XColor.FromArgb(230, 230, 230), 0.5),
                x, y + 18, x + w, y + 18);

            return y + 20;
        }
    }
}
