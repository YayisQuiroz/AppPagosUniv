using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Usuario")]
    public class Usuario : EntidadBase
    {
        [NotNull, Indexed]
        public int TipoUsuarioId { get; set; }

        [MaxLength(150), NotNull]
        public string Correo { get; set; } = string.Empty;

        [MaxLength(20), NotNull, Indexed]
        public string Matricula { get; set; } = string.Empty;

        [MaxLength(255), NotNull]
        public string Contrasena { get; set; } = string.Empty;

        // Constructores 
        public Usuario() : base() { }

        public Usuario(int tipoUsuarioId, string correo, string matricula,
                       string contrasena, int usuarioCreador) : base()
        {
            TipoUsuarioId  = tipoUsuarioId;
            Correo         = correo;
            Matricula      = matricula;
            Contrasena     = contrasena;
            UsuarioCreador = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Valida si la contraseña ingresada coincide con la almacenada.
        /// </summary>
        public bool ValidarContrasena(string contrasena) =>
            Contrasena == contrasena;

        /// <summary>
        /// Actualiza el correo electrónico del usuario.
        /// </summary>
        public void ActualizarCorreo(string nuevoCorreo, int usuarioId)
        {
            Correo = nuevoCorreo;
            RegistrarModificacion(usuarioId);
        }

        /// <summary>
        /// Cambia la contraseña del usuario.
        /// </summary>
        public void CambiarContrasena(string nuevaContrasena, int usuarioId)
        {
            Contrasena = nuevaContrasena;
            RegistrarModificacion(usuarioId);
        }

        public override string ToString() => $"{Matricula} - {Correo}";
    }
}
