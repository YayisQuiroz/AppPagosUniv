using UniversidadPagos.Models;
using UniversidadPagos.Services;

namespace UniversidadPagos.ViewModels
{
    public class ComprobanteViewModel : BaseViewModel
    {
        private readonly PagoPendienteDto _pago;
        private readonly Tarjeta _tarjeta;

        // ── Propiedades del comprobante ───────────────────────────────
        public string NombreHeader => AuthService.Instance.AlumnoActual?.NombreCompleto ?? "";
        public string FechaPago => $"Fecha de pago: {DateTime.Now:dd/MM/yyyy HH:mm}";
        public string Referencia => _pago.ReferenciaNumerica;
        public string TotalTexto => $"${_pago.Total:N2}";
        public string Matricula => _pago.Matricula;
        public string NombreAlumno => _pago.NombreAlumno;
        public string Concepto => _pago.Concepto;
        public string Periodo => _pago.Periodo;
        public string Carrera => _pago.Carrera;
        public string SemestreTexto => _pago.Semestre.ToString();

        private string _metodoUsado = string.Empty;
        public string MetodoUsado
        {
            get => _metodoUsado;
            set => SetProperty(ref _metodoUsado, value);
        }

        // ── Comandos ─────────────────────────────────────────────────
        public RelayCommand DescargarCommand { get; }
        public RelayCommand InicioCommand { get; }

        // ── Navegación ───────────────────────────────────────────────
        public Func<Task>? NavigateToHome { get; set; }
        public Func<string, string, Task>? ShowAlertAsync { get; set; }

        public ComprobanteViewModel(PagoPendienteDto pago, Tarjeta tarjeta)
        {
            _pago = pago;
            _tarjeta = tarjeta;

            var ultimos4 = tarjeta.NumeroTarjeta.Length >= 4
                ? tarjeta.NumeroTarjeta[^4..]
                : tarjeta.NumeroTarjeta;
            MetodoUsado = $"{tarjeta.TipoTarjeta} •••• {ultimos4}  —  {tarjeta.NombreTitular}";

            DescargarCommand = new RelayCommand(async () => await OnDescargarAsync());
            InicioCommand = new RelayCommand(async () => await OnInicioAsync());
        }

        // ─────────────────────────────────────────────────────────────
        //  DESCARGAR PDF
        // ─────────────────────────────────────────────────────────────
        private async Task OnDescargarAsync()
        {
            IsBusy = true;

            try
            {
                // Generar el PDF
                var ruta = await PdfService.Instance
                    .GenerarComprobanteAsync(_pago, _tarjeta);

                // Abrir el PDF con la app predeterminada del dispositivo
                await Launcher.OpenAsync(
                    new OpenFileRequest
                    {
                        File = new ReadOnlyFile(ruta)
                    });
            }
            catch (Exception ex)
            {
                if (ShowAlertAsync != null)
                    await ShowAlertAsync("Error", $"No se pudo generar el PDF:\n{ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnInicioAsync()
        {
            if (NavigateToHome != null)
                await NavigateToHome();
        }
    }
}
