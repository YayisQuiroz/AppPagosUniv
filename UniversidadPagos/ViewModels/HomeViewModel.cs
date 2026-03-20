using System.Collections.ObjectModel;
using UniversidadPagos.Models;
using UniversidadPagos.Services;

namespace UniversidadPagos.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        // ── Propiedades del alumno ────────────────────────────────────
        private string _nombreAlumno = string.Empty;
        public string NombreAlumno
        {
            get => _nombreAlumno;
            set => SetProperty(ref _nombreAlumno, value);
        }

        private string _matriculaAlumno = string.Empty;
        public string MatriculaAlumno
        {
            get => _matriculaAlumno;
            set => SetProperty(ref _matriculaAlumno, value);
        }

        // ── Bloqueo ───────────────────────────────────────────────────
        private bool _estaBloqueado;
        public bool EstaBloqueado
        {
            get => _estaBloqueado;
            set => SetProperty(ref _estaBloqueado, value);
        }

        private string _motivoBloqueo = string.Empty;
        public string MotivoBloqueo
        {
            get => _motivoBloqueo;
            set => SetProperty(ref _motivoBloqueo, value);
        }

        private string _detalleBloqueo = string.Empty;
        public string DetalleBloqueo
        {
            get => _detalleBloqueo;
            set
            {
                SetProperty(ref _detalleBloqueo, value);
                OnPropertyChanged(nameof(HasDetalleBloqueo));
            }
        }

        public bool HasDetalleBloqueo => !string.IsNullOrWhiteSpace(_detalleBloqueo);

        // ── Tabs ──────────────────────────────────────────────────────
        private bool _mostrarPagos = true;
        public bool MostrarPagos
        {
            get => _mostrarPagos;
            set => SetProperty(ref _mostrarPagos, value);
        }

        private bool _mostrarAdeudos;
        public bool MostrarAdeudos
        {
            get => _mostrarAdeudos;
            set => SetProperty(ref _mostrarAdeudos, value);
        }

        // ── Listas ───────────────────────────────────────────────────
        public ObservableCollection<PagoPendienteDto> PagosPendientes { get; } = new();
        public ObservableCollection<Pago>             Adeudos         { get; } = new();

        private bool _sinPagos;
        public bool SinPagos
        {
            get => _sinPagos;
            set => SetProperty(ref _sinPagos, value);
        }

        private bool _sinAdeudos;
        public bool SinAdeudos
        {
            get => _sinAdeudos;
            set => SetProperty(ref _sinAdeudos, value);
        }

        // ── Bloqueo info interna ──────────────────────────────────────
        public BloqueoInfo BloqueoActual { get; private set; } = new();

        // ── Comandos ─────────────────────────────────────────────────
        public RelayCommand                   TabPagosCommand   { get; }
        public RelayCommand                   TabAdeudosCommand { get; }
        public RelayCommand                   LogoutCommand     { get; }
        public RelayCommand<PagoPendienteDto> PagarCommand      { get; }

        // ── Navegación ────────────────────────────────────────────────
        public Func<Task>?                       NavigateToLogin   { get; set; }
        public Func<PagoPendienteDto, Task>?     NavigateToDetalle { get; set; }
        public Func<string, Task>?               ShowAlert         { get; set; }
        public Func<string, string, Task<bool>>? ShowConfirm       { get; set; }

        public HomeViewModel()
        {
            TabPagosCommand   = new RelayCommand(OnTabPagos);
            TabAdeudosCommand = new RelayCommand(OnTabAdeudos);
            LogoutCommand     = new RelayCommand(async () => await OnLogoutAsync());
            PagarCommand      = new RelayCommand<PagoPendienteDto>(
                                    async p => await OnPagarAsync(p));
        }

        // ── Cargar datos (llamado desde OnAppearing de la View) ───────
        // Ahora es async porque PagoService usa SQLite
        public async Task CargarAsync()
        {
            IsBusy = true;

            var alumno = AuthService.Instance.AlumnoActual!;
            NombreAlumno    = alumno.NombreCompleto;
            MatriculaAlumno = $"Matrícula: {alumno.Matricula}";

            // ── Bloqueo ───────────────────────────────────────────────
            BloqueoActual = await PagoService.Instance.ObtenerBloqueoAsync(alumno.Id);
            EstaBloqueado = BloqueoActual.Bloqueado;
            MotivoBloqueo = BloqueoActual.ObtenerResumen();

            var detalles = new List<string>();
            if (BloqueoActual.MateriasEspecial.Any())
                detalles.Add("Materias especiales: " +
                    string.Join(", ", BloqueoActual.MateriasEspecial));
            if (BloqueoActual.DocumentosFaltantes.Any())
                detalles.Add("Documentos faltantes: " +
                    string.Join(", ", BloqueoActual.DocumentosFaltantes));
            DetalleBloqueo = string.Join("\n", detalles);

            // ── Pagos pendientes ──────────────────────────────────────
            PagosPendientes.Clear();
            var pagos = await PagoService.Instance.ObtenerPagosPendientesAsync(alumno.Id);
            foreach (var p in pagos)
                PagosPendientes.Add(p);
            SinPagos = PagosPendientes.Count == 0;

            // ── Adeudos ───────────────────────────────────────────────
            Adeudos.Clear();
            var adeudos = await PagoService.Instance.ObtenerAdeudosAsync(alumno.Id);
            foreach (var a in adeudos)
                Adeudos.Add(a);
            SinAdeudos = Adeudos.Count == 0;

            IsBusy = false;
        }

        // ── Tabs ──────────────────────────────────────────────────────
        private void OnTabPagos()
        {
            MostrarPagos   = true;
            MostrarAdeudos = false;
        }

        private void OnTabAdeudos()
        {
            MostrarPagos   = false;
            MostrarAdeudos = true;
        }

        // ── Pagar ─────────────────────────────────────────────────────
        private async Task OnPagarAsync(PagoPendienteDto? pago)
        {
            if (pago == null) return;

            if (BloqueoActual.Bloqueado)
            {
                string motivos = string.Join("\n• ", BloqueoActual.Motivos);
                if (ShowAlert != null)
                    await ShowAlert(
                        $"⛔ Pago Bloqueado\n\n• {motivos}\n\n" +
                        "Contacta a Control Escolar para regularizarte.");
                return;
            }

            if (NavigateToDetalle != null)
                await NavigateToDetalle(pago);
        }

        // ── Logout ────────────────────────────────────────────────────
        private async Task OnLogoutAsync()
        {
            if (ShowConfirm != null)
            {
                bool confirm = await ShowConfirm("Cerrar Sesión", "¿Deseas cerrar sesión?");
                if (!confirm) return;
            }

            AuthService.Instance.Logout();

            if (NavigateToLogin != null)
                await NavigateToLogin();
        }
    }
}
