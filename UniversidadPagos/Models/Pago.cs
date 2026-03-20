using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Pago")]
    public class Pago : EntidadBase
    {

        [NotNull, Indexed]
        public int AlumnoId { get; set; }

        [NotNull, Indexed]
        public int ConceptoPagoId { get; set; }

        [MaxLength(50), NotNull]
        public string ReferenciaNumerica { get; set; } = string.Empty;

        [NotNull]
        public decimal MontoBase { get; set; }

        [NotNull]
        public decimal DescuentoPorBeca { get; set; }

        [NotNull]
        public decimal Total { get; set; }

        [NotNull]
        public DateTime Fecha { get; set; }

        [NotNull, Indexed]
        public int PeriodoId { get; set; }

        [NotNull]
        public bool Pagado { get; set; } = false;

        // Campos de navegación para uso en UI
        [Ignore]
        public string ConceptoNombre { get; set; } = string.Empty;

        [Ignore]
        public string PeriodoNombre { get; set; } = string.Empty;

        // Propiedades calculadas 
        [Ignore]
        public bool EstaVencido => !Pagado && DateTime.Now > Fecha;

        [Ignore]
        public int DiasParaVencer => Pagado ? 0 : (Fecha - DateTime.Now).Days;

        // Constructores 
        public Pago() : base() { }

        public Pago(int alumnoId, int conceptoPagoId, int periodoId,
                    decimal montoBase, decimal descuentoPorBeca,
                    DateTime fecha, int usuarioCreador) : base()
        {
            AlumnoId           = alumnoId;
            ConceptoPagoId     = conceptoPagoId;
            PeriodoId          = periodoId;
            MontoBase          = montoBase;
            DescuentoPorBeca   = descuentoPorBeca;
            Total              = montoBase - descuentoPorBeca;
            Fecha              = fecha;
            ReferenciaNumerica = GenerarReferencia();
            UsuarioCreador     = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Marca el pago como realizado.
        /// </summary>
        public void MarcarComoPagado(int usuarioId)
        {
            Pagado = true;
            RegistrarModificacion(usuarioId);
        }

        /// <summary>
        /// Aplica un descuento adicional por beca y recalcula el total.
        /// </summary>
        public void AplicarDescuentoBeca(decimal descuento, int usuarioId)
        {
            DescuentoPorBeca = descuento;
            Total            = MontoBase - DescuentoPorBeca;
            RegistrarModificacion(usuarioId);
        }

        /// <summary>
        /// Genera una referencia numérica única basada en la fecha actual.
        /// </summary>
        private static string GenerarReferencia() =>
            $"REF-{DateTime.Now:yyyy}-{new Random().Next(10000, 99999)}";

        public override string ToString() =>
            $"{ReferenciaNumerica} - Total:{Total:N2} - {(Pagado ? "Pagado" : "Pendiente")}";
    }
}
