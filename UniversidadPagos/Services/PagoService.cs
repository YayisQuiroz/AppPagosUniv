using UniversidadPagos.Data;
using UniversidadPagos.Models;

namespace UniversidadPagos.Services
{
    public class PagoService
    {
        // ── Singleton ─────────────────────────────────────────────────
        private static PagoService? _instance;
        public static PagoService Instance => _instance ??= new PagoService();

        private PagoService() { }

        // ─────────────────────────────────────────────────────────────
        //  BLOQUEO
        //  Reglas:
        //  1. Tiene materia con Oportunidad >= 6 y no aprobada
        //  2. Tiene documentos obligatorios sin entregar
        // ─────────────────────────────────────────────────────────────

        public async Task<BloqueoInfo> ObtenerBloqueoAsync(int alumnoId)
        {
            var db = DatabaseContext.Instance;
            var bloqueo = new BloqueoInfo();

            // ── Regla 1: Materias en oportunidad especial ─────────────
            var periodos = await db.ObtenerPeriodosDeAlumnoAsync(alumnoId);

            foreach (var periodo in periodos)
            {
                var materias = await db.ObtenerMateriasDeAlumnoPeriodoAsync(periodo.Id);

                var especiales = materias
                    .Where(ma => ma.EsEspecial && !ma.Aprobada)
                    .ToList();

                foreach (var ma in especiales)
                {
                    var materia = await db.ObtenerPorIdAsync<Materia>(ma.MateriaId);
                    if (materia != null)
                        bloqueo.MateriasEspecial.Add(
                            $"{materia.Nombre} (Oportunidad {ma.Oportunidad})");
                }
            }

            if (bloqueo.MateriasEspecial.Any())
                bloqueo.AgregarMotivo("Tiene materias en oportunidad especial sin aprobar.");

            // ── Regla 2: Documentos obligatorios faltantes ────────────
            var docsObligatorios = await db.ObtenerDocumentosObligatoriosAsync();
            var docsAlumno = await db.ObtenerDocumentosDeAlumnoAsync(alumnoId);

            foreach (var doc in docsObligatorios)
            {
                var entrega = docsAlumno
                    .FirstOrDefault(da => da.DocumentoId == doc.Id);

                if (entrega == null || !entrega.Entregado)
                    bloqueo.DocumentosFaltantes.Add(doc.Nombre);
            }

            if (bloqueo.DocumentosFaltantes.Any())
                bloqueo.AgregarMotivo("Tiene documentos obligatorios pendientes de entrega.");

            return bloqueo;
        }

        // ─────────────────────────────────────────────────────────────
        //  PAGOS PENDIENTES
        // ─────────────────────────────────────────────────────────────

        public async Task<List<PagoPendienteDto>> ObtenerPagosPendientesAsync(int alumnoId)
        {
            var db = DatabaseContext.Instance;
            var pagos = await db.ObtenerPagosPendientesAsync(alumnoId);
            var alumno = await db.ObtenerPorIdAsync<Alumno>(alumnoId);
            var carrera = alumno != null
                ? await db.ObtenerPorIdAsync<Carrera>(alumno.CarreraId)
                : null;

            var resultado = new List<PagoPendienteDto>();

            foreach (var pago in pagos)
            {
                var concepto = await db.ObtenerPorIdAsync<ConceptoPago>(pago.ConceptoPagoId);
                var periodo = await db.ObtenerPorIdAsync<Periodo>(pago.PeriodoId);

                resultado.Add(new PagoPendienteDto(
                    pagoId: pago.Id,
                    concepto: concepto?.Nombre ?? "",
                    periodo: periodo?.Nombre ?? "",
                    matricula: alumno?.Matricula ?? "",
                    semestre: alumno?.Semestre ?? 0,
                    montoBase: pago.MontoBase,
                    descuentoBeca: pago.DescuentoPorBeca,
                    total: pago.Total,
                    fechaVencimiento: pago.Fecha,
                    referencia: pago.ReferenciaNumerica,
                    carrera: carrera?.Nombre ?? "",
                    nombreAlumno: alumno?.NombreCompleto ?? ""
                ));
            }

            return resultado.OrderBy(p => p.FechaVencimiento).ToList();
        }

        // ─────────────────────────────────────────────────────────────
        //  ADEUDOS (pagos de concepto "Adeudo Materia" no pagados)
        // ─────────────────────────────────────────────────────────────

        public async Task<List<Pago>> ObtenerAdeudosAsync(int alumnoId)
        {
            var db = DatabaseContext.Instance;
            var conceptos = await db.ObtenerTodosAsync<ConceptoPago>();
            var adeudo = conceptos.FirstOrDefault(c => c.Nombre.Contains("Adeudo"));

            if (adeudo == null) return new List<Pago>();

            var todosPagos = await db.ObtenerPagosPendientesAsync(alumnoId);
            var result = new List<Pago>();

            foreach (var pago in todosPagos.Where(p => p.ConceptoPagoId == adeudo.Id))
            {
                var concepto = await db.ObtenerPorIdAsync<ConceptoPago>(pago.ConceptoPagoId);
                var periodo = await db.ObtenerPorIdAsync<Periodo>(pago.PeriodoId);
                pago.ConceptoNombre = concepto?.Nombre ?? "";
                pago.PeriodoNombre = periodo?.Nombre ?? "";
                result.Add(pago);
            }

            return result;
        }

        // ─────────────────────────────────────────────────────────────
        //  PROCESAR PAGO
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Valida el bloqueo, valida la tarjeta y marca el pago como realizado.
        /// Devuelve (true, "") si todo fue bien, (false, mensaje) si hubo error.
        /// </summary>
        public async Task<(bool exito, string mensaje)> ProcesarPagoAsync(
            int pagoId, Tarjeta tarjeta)
        {
            var db = DatabaseContext.Instance;
            var pago = await db.ObtenerPorIdAsync<Pago>(pagoId);

            if (pago == null)
                return (false, "Pago no encontrado.");

            // Verificar bloqueo
            var bloqueo = await ObtenerBloqueoAsync(pago.AlumnoId);
            if (bloqueo.Bloqueado)
                return (false, "Pago bloqueado: " + bloqueo.ObtenerResumen());

            // Validar tarjeta
            if (!tarjeta.EsValida())
                return (false, "Los datos de la tarjeta no son válidos.");

            // Guardar tarjeta
            await db.InsertarAsync(tarjeta);

            // Marcar pago como pagado
            pago.MarcarComoPagado(usuarioId: 1);
            await db.ActualizarAsync(pago);

            return (true, string.Empty);
        }
    }
}