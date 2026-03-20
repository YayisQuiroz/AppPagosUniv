using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Documento")]
    public class Documento : EntidadBase
    {
        [MaxLength(150), NotNull]
        public string Nombre { get; set; } = string.Empty;

        [NotNull]
        public bool Obligatorio { get; set; }

        // ── Constructores ─────────────────────────────────────────────
        public Documento() : base() { }

        public Documento(string nombre, bool obligatorio, int usuarioCreador) : base()
        {
            Nombre         = nombre;
            Obligatorio    = obligatorio;
            UsuarioCreador = usuarioCreador;
        }

        // ── Métodos ───────────────────────────────────────────────────
        /// <summary>
        /// Cambia si el documento es obligatorio o no.
        /// </summary>
        public void CambiarObligatorio(bool obligatorio, int usuarioId)
        {
            Obligatorio = obligatorio;
            RegistrarModificacion(usuarioId);
        }

        public override string ToString() =>
            $"{Nombre} - {(Obligatorio ? "Obligatorio" : "Opcional")}";
    }
}
