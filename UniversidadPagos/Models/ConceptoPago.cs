using SQLite;
namespace UniversidadPagos.Models
{
    [Table("ConceptoPago")]
    public class ConceptoPago : EntidadBase
    {
        [MaxLength(100), NotNull]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Descripcion { get; set; } = string.Empty;

        // ── Constructores ─────────────────────────────────────────────
        public ConceptoPago() : base() { }

        public ConceptoPago(string nombre, string descripcion, int usuarioCreador) : base()
        {
            Nombre         = nombre;
            Descripcion    = descripcion;
            UsuarioCreador = usuarioCreador;
        }

        // ── Métodos ───────────────────────────────────────────────────
        /// <summary>
        /// Actualiza el nombre y descripción del concepto de pago.
        /// </summary>
        public void Actualizar(string nombre, string descripcion, int usuarioId)
        {
            Nombre      = nombre;
            Descripcion = descripcion;
            RegistrarModificacion(usuarioId);
        }

        public override string ToString() => Nombre;
    }
}
