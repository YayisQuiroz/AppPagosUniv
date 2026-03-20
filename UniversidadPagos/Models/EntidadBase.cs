using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversidadPagos.Models
{
    /// <summary>
    /// Clase base para todas las entidades del sistema.
    /// Contiene las propiedades de auditoría comunes a todas las tablas.
    /// </summary>
    public abstract class EntidadBase
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
        public int UsuarioCreador { get; set; }
        public int UsuarioModificador { get; set; }
        public bool Activo { get; set; } = true;

        protected EntidadBase()
        {
            FechaCreacion    = DateTime.Now;
            FechaModificacion = DateTime.Now;
            Activo           = true;
        }

        /// <summary>
        /// Marca la entidad como modificada actualizando fecha y usuario.
        /// </summary>
        public void RegistrarModificacion(int usuarioId)
        {
            FechaModificacion  = DateTime.Now;
            UsuarioModificador = usuarioId;
        }

        /// <summary>
        /// Desactiva lógicamente la entidad (borrado suave).
        /// </summary>
        public void Desactivar(int usuarioId)
        {
            Activo             = false;
            FechaModificacion  = DateTime.Now;
            UsuarioModificador = usuarioId;
        }

        /// <summary>
        /// Reactiva una entidad previamente desactivada.
        /// </summary>
        public void Reactivar(int usuarioId)
        {
            Activo             = true;
            FechaModificacion  = DateTime.Now;
            UsuarioModificador = usuarioId;
        }
    }
}
