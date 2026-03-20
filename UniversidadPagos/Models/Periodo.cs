using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Periodo")]
    public class Periodo : EntidadBase
    {
        [MaxLength(100), NotNull]
        public string Nombre { get; set; } = string.Empty;

        [NotNull]
        public DateTime FechaInicio { get; set; }

        [NotNull]
        public DateTime FechaFin { get; set; }

        // Constructores 
        public Periodo() : base() { }

        public Periodo(string nombre, DateTime fechaInicio,
                       DateTime fechaFin, int usuarioCreador) : base()
        {
            Nombre         = nombre;
            FechaInicio    = fechaInicio;
            FechaFin       = fechaFin;
            UsuarioCreador = usuarioCreador;
        }

        //  Métodos 
        /// <summary>
        /// Indica si el periodo está actualmente en curso.
        /// </summary>
        public bool EstaVigente() =>
            DateTime.Now >= FechaInicio && DateTime.Now <= FechaFin;

        /// <summary>
        /// Indica si una fecha dada cae dentro del periodo.
        /// </summary>
        public bool ContienesFecha(DateTime fecha) =>
            fecha >= FechaInicio && fecha <= FechaFin;

        /// <summary>
        /// Devuelve la duración del periodo en días.
        /// </summary>
        public int DuracionEnDias() =>
            (FechaFin - FechaInicio).Days;

        public override string ToString() => Nombre;
    }
}
