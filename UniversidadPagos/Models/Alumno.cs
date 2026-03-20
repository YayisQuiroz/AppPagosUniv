using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Alumno")]
    public class Alumno : EntidadBase
    {
        [MaxLength(20), NotNull, Indexed]
        public string Matricula { get; set; } = string.Empty;

        [MaxLength(100), NotNull]
        public string Nombres { get; set; } = string.Empty;

        [MaxLength(100), NotNull]
        public string Apellidos { get; set; } = string.Empty;

        [NotNull, Indexed]
        public int CarreraId { get; set; }

        [NotNull]
        public int Semestre { get; set; }

        [NotNull]
        public decimal PromedioGeneral { get; set; }

        [Ignore]
        public string NombreCompleto => $"{Nombres} {Apellidos}";

        [Ignore]
        public bool TieneBuenPromedio => PromedioGeneral >= 90;

        // Constructores 
        public Alumno() : base() { }

        public Alumno(string matricula, string nombres, string apellidos,
                      int carreraId, int semestre, int usuarioCreador) : base()
        {
            Matricula      = matricula;
            Nombres        = nombres;
            Apellidos      = apellidos;
            CarreraId      = carreraId;
            Semestre       = semestre;
            UsuarioCreador = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Actualiza el promedio general del alumno.
        /// </summary>
        public void ActualizarPromedio(decimal nuevoPromedio, int usuarioId)
        {
            PromedioGeneral = nuevoPromedio;
            RegistrarModificacion(usuarioId);
        }

        /// <summary>
        /// Avanza al alumno al siguiente semestre.
        /// </summary>
        public void AvanzarSemestre(int usuarioId)
        {
            Semestre++;
            RegistrarModificacion(usuarioId);
        }

        /// <summary>
        /// Indica si el alumno ya está en su último semestre (semestre 9+).
        /// </summary>
        public bool EstaEnUltimoSemestre() => Semestre >= 9;

        public override string ToString() => $"{Matricula} - {NombreCompleto}";
    }
}
