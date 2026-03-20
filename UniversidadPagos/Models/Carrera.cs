using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Carrera")]
    public class Carrera : EntidadBase
    {
        [MaxLength(150), NotNull]
        public string Nombre { get; set; } = string.Empty;

        // ── Constructores ─────────────────────────────────────────────
        public Carrera() : base() { }

        public Carrera(string nombre, int usuarioCreador) : base()
        {
            Nombre         = nombre;
            UsuarioCreador = usuarioCreador;
        }

        // ── Métodos ───────────────────────────────────────────────────
        /// <summary>
        /// Actualiza el nombre de la carrera.
        /// </summary>
        public void ActualizarNombre(string nuevoNombre, int usuarioId)
        {
            Nombre = nuevoNombre;
            RegistrarModificacion(usuarioId);
        }

        public override string ToString() => Nombre;
    }
}
