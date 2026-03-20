using SQLite;
namespace UniversidadPagos.Models
{
    [Table("MateriaAlumno")]
    public class MateriaAlumno : EntidadBase
    {
        [NotNull, Indexed]
        public int AlumnoPeriodoId { get; set; }

        [NotNull, Indexed]
        public int MateriaId { get; set; }

        [NotNull]
        public int Oportunidad { get; set; }

        [NotNull]
        public bool Aprobada { get; set; }

        [NotNull]
        public decimal Calificacion { get; set; }

        // Propiedades calculadas
        /// <summary>
        /// Oportunidad 6 = ESPECIAL → bloquea el pago del alumno.
        /// </summary>
        [Ignore]
        public bool EsEspecial => Oportunidad >= 6;

        [Ignore]
        public bool EsUltimaOportunidad => Oportunidad == 5;

        // Constructores 
        public MateriaAlumno() : base() { }

        public MateriaAlumno(int alumnoPeriodoId, int materiaId, int usuarioCreador) : base()
        {
            AlumnoPeriodoId = alumnoPeriodoId;
            MateriaId       = materiaId;
            Oportunidad     = 1;
            Aprobada        = false;
            Calificacion    = 0;
            UsuarioCreador  = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Registra la calificación obtenida y evalúa si fue aprobada (>= 70).
        /// </summary>
        public void RegistrarCalificacion(decimal calificacion, int usuarioId)
        {
            Calificacion = calificacion;
            Aprobada     = calificacion >= 70;
            RegistrarModificacion(usuarioId);
        }

        /// <summary>
        /// Avanza a la siguiente oportunidad cuando el alumno reprueba.
        /// </summary>
        public void AvanzarOportunidad(int usuarioId)
        {
            Oportunidad++;
            Aprobada     = false;
            Calificacion = 0;
            RegistrarModificacion(usuarioId);
        }

        public override string ToString() =>
            $"MateriaId:{MateriaId} - Op:{Oportunidad} - Cal:{Calificacion} - {(Aprobada ? "Aprobada" : "Reprobada")}";
    }
}
