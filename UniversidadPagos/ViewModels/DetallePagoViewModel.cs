using UniversidadPagos.Models;
using UniversidadPagos.Services;

namespace UniversidadPagos.ViewModels
{
    public class DetallePagoViewModel : BaseViewModel
    {
        private readonly PagoPendienteDto _pago;

        // ── Datos de la ficha ─────────────────────────────────────────
        public string Referencia    => _pago.ReferenciaNumerica;
        public string TotalTexto    => $"${_pago.Total:N2}";
        public string Matricula     => _pago.Matricula;
        public string NombreAlumno  => _pago.NombreAlumno;
        public string Concepto      => _pago.Concepto;
        public string Periodo       => _pago.Periodo;
        public string FechaVenc     => _pago.FechaVencimiento.ToString("dd/MM/yyyy");
        public string SemestreTexto => _pago.Semestre.ToString();
        public string NombreHeader  => AuthService.Instance.AlumnoActual?.NombreCompleto ?? "";

        private bool _tieneBeca;
        public bool TieneBeca
        {
            get => _tieneBeca;
            set => SetProperty(ref _tieneBeca, value);
        }

        private string _textoBeca = string.Empty;
        public string TextoBeca
        {
            get => _textoBeca;
            set => SetProperty(ref _textoBeca, value);
        }

        // ── Método de pago seleccionado ───────────────────────────────
        private bool _metodoBanco;          // false = tarjeta (default)
        public bool MetodoBanco
        {
            get => _metodoBanco;
            set
            {
                SetProperty(ref _metodoBanco, value);
                OnPropertyChanged(nameof(MetodoTarjeta));
                OnPropertyChanged(nameof(TextoBotonPagar));
            }
        }
        public bool MetodoTarjeta
        {
            get => !_metodoBanco;
            set => MetodoBanco = !value;
        }

        public string TextoBotonPagar => MetodoBanco
            ? "Ver Referencia Bancaria "
            : "Continuar con Tarjeta ";

        // ── Comandos ─────────────────────────────────────────────────
        public RelayCommand SeleccionarTarjetaCommand { get; }
        public RelayCommand SeleccionarBancoCommand   { get; }
        public RelayCommand PagarCommand              { get; }
        public RelayCommand BackCommand               { get; }

        // ── Navegación ───────────────────────────────────────────────
        public Func<PagoPendienteDto, Task>? NavigateToTarjeta { get; set; }
        public Func<string, Task>? ShowAlert { get; set; }
        public Func<Task>? GoBack { get; set; }

        public DetallePagoViewModel(PagoPendienteDto pago)
        {
            _pago = pago;

            SeleccionarTarjetaCommand = new RelayCommand(() => MetodoTarjeta = true);
            SeleccionarBancoCommand   = new RelayCommand(() => MetodoBanco   = true);
            PagarCommand              = new RelayCommand(async () => await OnPagar());
            BackCommand               = new RelayCommand(async () => { if (GoBack != null) await GoBack(); });

            CargarBeca();
        }

        private void CargarBeca()
        {
            if (_pago.DescuentoBeca > 0)
            {
                TieneBeca = true;
                TextoBeca = $"🎓 Descuento por beca: -${_pago.DescuentoBeca:N2}  " +
                            $"(Monto base: ${_pago.MontoBase:N2})";
            }
        }

        private async Task OnPagar()
        {
            if (MetodoBanco)
            {
                if (ShowAlert != null)
                    await ShowAlert(
                        $"Acude a cualquier banco y proporciona:\n\n" +
                        $" Referencia: {_pago.ReferenciaNumerica}\n" +
                        $" Monto: ${_pago.Total:N2}\n\n" +
                        $"El pago se reflejará en 24–48 horas hábiles.");
            }
            else
            {
                if (NavigateToTarjeta != null)
                    await NavigateToTarjeta(_pago);
            }
        }
    }
}
