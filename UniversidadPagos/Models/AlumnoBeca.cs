using SQLite;
namespace UniversidadPagos.Models
{
    [Table("AlumnoBeca")]
    public class AlumnoBeca : EntidadBase
    {
        [NotNull, Indexed]
        public int AlumnoPeriodoId { get; set; }

        [NotNull, Indexed]
        public int BecaId { get; set; }

        // Constructores 
        public AlumnoBeca() : base() { }

        public AlumnoBeca(int alumnoPeriodoId, int becaId, int usuarioCreador) : base()
        {
            AlumnoPeriodoId = alumnoPeriodoId;
            BecaId          = becaId;
            UsuarioCreador  = usuarioCreador;
        }

        public override string ToString() =>
            $"AlumnoPeriodoId:{AlumnoPeriodoId} - BecaId:{BecaId}";
    }
}
