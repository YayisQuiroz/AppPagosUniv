using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Materia")]
    public class Materia : EntidadBase
    {
        [MaxLength(150), NotNull]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Descripcion { get; set; } = string.Empty;

        // Constructores 
        public Materia() : base() { }

        public Materia(string nombre, string descripcion, int usuarioCreador) : base()
        {
            Nombre         = nombre;
            Descripcion    = descripcion;
            UsuarioCreador = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Actualiza el nombre y descripción de la materia.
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
