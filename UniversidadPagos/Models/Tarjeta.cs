using SQLite;
namespace UniversidadPagos.Models
{
    [Table("Tarjeta")]
    public class Tarjeta : EntidadBase
    {
        [MaxLength(150), NotNull]
        public string NombreTitular { get; set; } = string.Empty;

        [MaxLength(16), NotNull]
        public string NumeroTarjeta { get; set; } = string.Empty;

        [MaxLength(4), NotNull]
        public string FechaExpiracion { get; set; } = string.Empty;

        [MaxLength(4), NotNull]
        public string CVV { get; set; } = string.Empty;

        [MaxLength(30)]
        public string TipoTarjeta { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Banco { get; set; } = string.Empty;

        // ── Propiedades calculadas 
        /// <summary>
        /// Devuelve solo los últimos 4 dígitos para mostrar en UI.
        /// </summary>
        [Ignore]
        public string NumeroEnmascarado =>
             NumeroTarjeta.Length >= 4
                 ? $"•••• •••• •••• {NumeroTarjeta[^4..]}"
                 : NumeroTarjeta;

        /// <summary>
        /// Indica si la tarjeta ya expiró según MM/AA.
        /// </summary>
        public bool EstaVigente()
        {
            if (string.IsNullOrWhiteSpace(FechaExpiracion)) return false;
            if (FechaExpiracion.Length < 4) return false;

            if (!int.TryParse(FechaExpiracion[..2], out int mes)) return false;
            if (!int.TryParse(FechaExpiracion[2..], out int anio)) return false;

            if (mes < 1 || mes > 12) return false;

            var expiracion = new DateTime(2000 + anio, mes, 1)
                                 .AddMonths(1).AddDays(-1);
            return DateTime.Now <= expiracion;
        }

        //  Constructores 
        public Tarjeta() : base() { }

        public Tarjeta(string nombreTitular, string numeroTarjeta, string fechaExpiracion,
                       string cvv, string tipoTarjeta, string banco, int usuarioCreador) : base()
        {
            NombreTitular   = nombreTitular;
            NumeroTarjeta   = numeroTarjeta;
            FechaExpiracion = fechaExpiracion;
            CVV             = cvv;
            TipoTarjeta     = tipoTarjeta;
            Banco           = banco;
            UsuarioCreador  = usuarioCreador;
        }

        // Métodos 
        /// <summary>
        /// Valida que los datos básicos de la tarjeta sean correctos.
        /// </summary>
        public bool EsValida() =>
            !string.IsNullOrWhiteSpace(NombreTitular) &&
            NumeroTarjeta.Length == 16 &&
            FechaExpiracion.Length == 4 &&
            CVV.Length >= 3;
            //EstaVigente();

        public override string ToString() =>
            $"{TipoTarjeta} - {NumeroEnmascarado} - {NombreTitular}";
    }
}
