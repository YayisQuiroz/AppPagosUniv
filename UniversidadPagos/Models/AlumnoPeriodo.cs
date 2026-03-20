using SQLite;
namespace UniversidadPagos.Models
{
    [Table("AlumnoPeriodo")]
    public class AlumnoPeriodo : EntidadBase
    {
        [NotNull, Indexed]
        public int AlumnoId { get; set; }

        [NotNull, Indexed]
        public int PeriodoId { get; set; }

        [NotNull]
        public decimal PromedioSemestral { get; set; }

        //  Constructores 
        public AlumnoPeriodo() : base() { }

        public AlumnoPeriodo(int alumnoId, int periodoId, int usuarioCreador) : base()
        {
            AlumnoId       = alumnoId;
            PeriodoId      = periodoId;
            UsuarioCreador = usuarioCreador;
        }

        // Métodos
        /// <summary>
        /// Actualiza el promedio semestral del alumno en este periodo.
        /// </summary>
        public void ActualizarPromedio(decimal nuevoPromedio, int usuarioId)
        {
            PromedioSemestral = nuevoPromedio;
            RegistrarModificacion(usuarioId);
        }

        /// <summary>
        /// Indica si el alumno aprobó el semestre (promedio >= 70).
        /// </summary>
        public bool AprobóSemestre() => PromedioSemestral >= 70;

        public override string ToString() =>
            $"AlumnoId:{AlumnoId} - PeriodoId:{PeriodoId} - Promedio:{PromedioSemestral}";
    }
}
