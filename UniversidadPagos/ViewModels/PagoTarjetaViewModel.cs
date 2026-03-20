using UniversidadPagos.Models;
using UniversidadPagos.Services;

namespace UniversidadPagos.ViewModels
{
    public class PagoTarjetaViewModel : BaseViewModel
    {
        private readonly PagoPendienteDto _pago;

        // Header 
        public string NombreHeader => AuthService.Instance.AlumnoActual?.NombreCompleto ?? "";
        public string TotalResumen => $"${_pago.Total:N2}";

        // Campos del formulario 
        private string _titular = string.Empty;
        public string Titular
        {
            get => _titular;
            set
            {
                SetProperty(ref _titular, value);
                TitularPreview = string.IsNullOrWhiteSpace(value)
                    ? "NOMBRE DEL TITULAR"
                    : value.ToUpper();
            }
        }

        private string _numero = string.Empty;
        public string Numero
        {
            get => _numero;
            set
            {
                SetProperty(ref _numero, value);
                ActualizarNumeroPreview(value);
            }
        }

        private string _expiracion = string.Empty;
        public string Expiracion
        {
            get => _expiracion;
            set
            {
                SetProperty(ref _expiracion, value);
                ExpPreview = string.IsNullOrWhiteSpace(value) ? "MM/AA" : value;
            }
        }

        private string _cvv = string.Empty;
        public string CVV
        {
            get => _cvv;
            set => SetProperty(ref _cvv, value);
        }

        // ── Preview de tarjeta ────────────────────────────────────────
        private string _numeroPreview = "•••• •••• •••• ••••";
        public string NumeroPreview
        {
            get => _numeroPreview;
            set => SetProperty(ref _numeroPreview, value);
        }

        private string _titularPreview = "NOMBRE DEL TITULAR";
        public string TitularPreview
        {
            get => _titularPreview;
            set => SetProperty(ref _titularPreview, value);
        }

        private string _expPreview = "MM/AA";
        public string ExpPreview
        {
            get => _expPreview;
            set => SetProperty(ref _expPreview, value);
        }

        // ── Error ─────────────────────────────────────────────────────
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                SetProperty(ref _errorMessage, value);
                OnPropertyChanged(nameof(HasError));
            }
        }
        public bool HasError => !string.IsNullOrWhiteSpace(_errorMessage);

        private string _textoBtnConfirmar = "Confirmar Pago 💳";
        public string TextoBtnConfirmar
        {
            get => _textoBtnConfirmar;
            set => SetProperty(ref _textoBtnConfirmar, value);
        }

        // ── Comandos ─────────────────────────────────────────────────
        public RelayCommand ConfirmarCommand { get; }
        public RelayCommand BackCommand      { get; }

        // ── Navegación ───────────────────────────────────────────────
        public Func<PagoPendienteDto, Tarjeta, Task>? NavigateToComprobante { get; set; }
        public Func<Task>? GoBack { get; set; }

        public PagoTarjetaViewModel(PagoPendienteDto pago)
        {
            _pago = pago;

            ConfirmarCommand = new RelayCommand(
                execute:    async () => await OnConfirmarAsync(),
                canExecute: () => !IsBusy);

            BackCommand = new RelayCommand(
                async () => { if (GoBack != null) await GoBack(); });
        }

        // ── Helpers ───────────────────────────────────────────────────
        private void ActualizarNumeroPreview(string raw)
        {
            var digits  = raw?.Replace(" ", "") ?? "";
            var preview = "";
            for (int i = 0; i < 16; i++)
            {
                if (i > 0 && i % 4 == 0) preview += " ";
                preview += i < digits.Length ? digits[i] : '•';
            }
            NumeroPreview = preview;
        }

        private static string DeterminarTipo(string numero)
        {
            if (numero.StartsWith("4")) return "Visa";
            if (numero.StartsWith("5")) return "Mastercard";
            if (numero.StartsWith("3")) return "American Express";
            return "Otro";
        }

        // ── Confirmar pago ────────────────────────────────────────────
        private async Task OnConfirmarAsync()
        {
            ErrorMessage = string.Empty;

            // ── Validaciones ──────────────────────────────────────────
            var titular    = Titular?.Trim()          ?? "";
            var numero     = Numero?.Replace(" ", "") ?? "";
            var expiracion = Expiracion?.Trim()       ?? "";
            var cvv        = CVV?.Trim()               ?? "";

            if (string.IsNullOrWhiteSpace(titular))
            {
                ErrorMessage = "⚠ El nombre del titular es requerido.";
                return;
            }
            if (numero.Length < 16)
            {
                ErrorMessage = "⚠ Ingresa los 16 dígitos de la tarjeta.";
                return;
            }
            if (expiracion.Length < 4)
            {
                ErrorMessage = "⚠ Ingresa la fecha de expiración (MM/AA).";
                return;
            }
            if (cvv.Length < 3)
            {
                ErrorMessage = "⚠ El CVV debe tener al menos 3 dígitos.";
                return;
            }

            // ── Procesar ──────────────────────────────────────────────
            IsBusy            = true;
            TextoBtnConfirmar = "Procesando…";
            ConfirmarCommand.RaiseCanExecuteChanged();

            var tarjeta = new Tarjeta(
                nombreTitular:   titular,
                numeroTarjeta:   numero,
                fechaExpiracion: expiracion,
                cvv:             cvv,
                tipoTarjeta:     DeterminarTipo(numero),
                banco:           "Banco Simulado",
                usuarioCreador:  1);

            // ProcesarPagoAsync guarda en SQLite y valida el bloqueo
            var (exito, mensaje) = await PagoService.Instance
                .ProcesarPagoAsync(_pago.PagoId, tarjeta);

            IsBusy = false;
            ConfirmarCommand.RaiseCanExecuteChanged();

            if (!exito)
            {
                ErrorMessage      = $"⚠ {mensaje}";
                TextoBtnConfirmar = "Confirmar Pago ";
                return;
            }

            if (NavigateToComprobante != null)
                await NavigateToComprobante(_pago, tarjeta);
        }
    }
}
