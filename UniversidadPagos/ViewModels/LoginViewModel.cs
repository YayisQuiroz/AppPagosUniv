using UniversidadPagos.Services;

namespace UniversidadPagos.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        // ── Propiedades enlazadas ─────────────────────────────────────
        private string _matricula = string.Empty;
        public string Matricula
        {
            get => _matricula;
            set
            {
                SetProperty(ref _matricula, value);
                EntrarCommand.RaiseCanExecuteChanged();
            }
        }

        private string _contrasena = string.Empty;
        public string Contrasena
        {
            get => _contrasena;
            set
            {
                SetProperty(ref _contrasena, value);
                EntrarCommand.RaiseCanExecuteChanged();
            }
        }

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

        // ── Comandos ─────────────────────────────────────────────────
        public RelayCommand EntrarCommand { get; }

        // ── Navegación ────────────────────────────────────────────────
        public Func<Task>? NavigateToHome { get; set; }

        public LoginViewModel()
        {
            EntrarCommand = new RelayCommand(
                execute:    async () => await OnEntrarAsync(),
                canExecute: () => !string.IsNullOrWhiteSpace(Matricula)
                                && !string.IsNullOrWhiteSpace(Contrasena)
                                && !IsBusy);
        }

        private async Task OnEntrarAsync()
        {
            IsBusy       = true;
            ErrorMessage = string.Empty;
            EntrarCommand.RaiseCanExecuteChanged();

            // LoginAsync consulta SQLite en lugar de listas hardcodeadas
            var alumno = await AuthService.Instance.LoginAsync(
                Matricula.Trim(), Contrasena);

            IsBusy = false;
            EntrarCommand.RaiseCanExecuteChanged();

            if (alumno == null)
            {
                ErrorMessage = "Matrícula o contraseña incorrectos.";
                return;
            }

            if (NavigateToHome != null)
                await NavigateToHome();
        }
    }
}
