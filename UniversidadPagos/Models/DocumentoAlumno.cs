using SQLite;
namespace UniversidadPagos.Models
{
    [Table("DocumentoAlumno")]
    public class DocumentoAlumno : EntidadBase
    {
        [NotNull, Indexed]
        public int AlumnoId { get; set; }

        [NotNull, Indexed]
        public int DocumentoId { get; set; }

        [NotNull]
        public bool Entregado { get; set; }

        // Constructores 
        public DocumentoAlumno() : base() { }

        public DocumentoAlumno(int alumnoId, int documentoId, int usuarioCreador) : base()
        {
            AlumnoId       = alumnoId;
            DocumentoId    = documentoId;
            Entregado      = false;
            UsuarioCreador = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Marca el documento como entregado.
        /// </summary>
        public void MarcarEntregado(int usuarioId)
        {
            Entregado = true;
            RegistrarModificacion(usuarioId);
        }

        /// <summary>
        /// Marca el documento como no entregado.
        /// </summary>
        public void MarcarNoEntregado(int usuarioId)
        {
            Entregado = false;
            RegistrarModificacion(usuarioId);
        }

        public override string ToString() =>
            $"AlumnoId:{AlumnoId} - DocumentoId:{DocumentoId} - {(Entregado ? "Entregado" : "Pendiente")}";
    }
}
