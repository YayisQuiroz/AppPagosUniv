using SQLite;
namespace UniversidadPagos.Models
{
    [Table("TipoUsuario")]
    public class TipoUsuario : EntidadBase
    {
        [MaxLength(100), NotNull]
        public string Descripcion { get; set; } = string.Empty;

        // Constructores 
        public TipoUsuario() : base() { }

        public TipoUsuario(string descripcion, int usuarioCreador) : base()
        {
            Descripcion    = descripcion;
            UsuarioCreador = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Actualiza la descripción del tipo de usuario.
        /// </summary>
        public void ActualizarDescripcion(string nuevaDescripcion, int usuarioId)
        {
            Descripcion = nuevaDescripcion;
            RegistrarModificacion(usuarioId);
        }

        public override string ToString() => Descripcion;
    }
}
