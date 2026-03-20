namespace UniversidadPagos.Models
{
    /// <summary>
    /// DTO usado en la pantalla Home para mostrar pagos pendientes con contexto completo.
    /// No hereda de EntidadBase porque es un objeto de transferencia, no una entidad de BD.
    /// </summary>
    public class PagoPendienteDto
    {
        public int PagoId { get; set; }
        public string Concepto { get; set; } = string.Empty;
        public string Periodo { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public int Semestre { get; set; }
        public decimal MontoBase { get; set; }
        public decimal DescuentoBeca { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string ReferenciaNumerica { get; set; } = string.Empty;
        public string Carrera { get; set; } = string.Empty;
        public string NombreAlumno { get; set; } = string.Empty;

        // Constructores 
        public PagoPendienteDto() { }

        public PagoPendienteDto(int pagoId, string concepto, string periodo,
                                string matricula, int semestre, decimal montoBase,
                                decimal descuentoBeca, decimal total,
                                DateTime fechaVencimiento, string referencia,
                                string carrera, string nombreAlumno)
        {
            PagoId             = pagoId;
            Concepto           = concepto;
            Periodo            = periodo;
            Matricula          = matricula;
            Semestre           = semestre;
            MontoBase          = montoBase;
            DescuentoBeca      = descuentoBeca;
            Total              = total;
            FechaVencimiento   = fechaVencimiento;
            ReferenciaNumerica = referencia;
            Carrera            = carrera;
            NombreAlumno       = nombreAlumno;
        }

        // Propiedades calculadas 
        public bool TieneDescuento => DescuentoBeca > 0;

        public bool EstaVencido => DateTime.Now > FechaVencimiento;

        public int DiasParaVencer => (FechaVencimiento - DateTime.Now).Days;

        public override string ToString() =>
            $"{ReferenciaNumerica} - {Concepto} - ${Total:N2}";
    }

    /// <summary>
    /// Contiene los motivos por los cuales se bloquea el pago de un alumno.
    /// No hereda de EntidadBase porque es un objeto de resultado, no una entidad de BD.
    /// </summary>
    public class BloqueoInfo
    {
        public bool Bloqueado { get; set; }
        public List<string> Motivos { get; set; } = new();
        public List<string> MateriasEspecial { get; set; } = new();
        public List<string> DocumentosFaltantes { get; set; } = new();

        // ── Constructores ─────────────────────────────────────────────
        public BloqueoInfo()
        {
            Bloqueado            = false;
            Motivos              = new List<string>();
            MateriasEspecial     = new List<string>();
            DocumentosFaltantes  = new List<string>();
        }

        // ── Métodos ───────────────────────────────────────────────────
        /// <summary>
        /// Agrega un motivo de bloqueo y activa la bandera Bloqueado.
        /// </summary>
        public void AgregarMotivo(string motivo)
        {
            Motivos.Add(motivo);
            Bloqueado = true;
        }

        /// <summary>
        /// Devuelve todos los motivos concatenados en un solo texto.
        /// </summary>
        public string ObtenerResumen() =>
            string.Join("\n", Motivos);

        public override string ToString() =>
            Bloqueado ? $"Bloqueado: {ObtenerResumen()}" : "Sin bloqueos";
    }
}
