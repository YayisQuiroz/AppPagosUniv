using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Beca")]
    public class Beca : EntidadBase
    {
        [MaxLength(100), NotNull]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Descripcion { get; set; } = string.Empty;

        [NotNull]
        public decimal Porcentaje { get; set; }

        // Constructores 
        public Beca() : base() { }

        public Beca(string nombre, string descripcion,
                    decimal porcentaje, int usuarioCreador) : base()
        {
            Nombre         = nombre;
            Descripcion    = descripcion;
            Porcentaje     = porcentaje;
            UsuarioCreador = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Calcula el monto de descuento que aplica sobre un monto base.
        /// </summary>
        public decimal CalcularDescuento(decimal montoBase) =>
            montoBase * (Porcentaje / 100);

        /// <summary>
        /// Calcula el monto final después de aplicar la beca.
        /// </summary>
        public decimal AplicarBeca(decimal montoBase) =>
            montoBase - CalcularDescuento(montoBase);

        public override string ToString() => $"{Nombre} ({Porcentaje}%)";
    }
}
