using UniversidadPagos.ViewModels;

namespace UniversidadPagos.Views
{
    public partial class HomePage : ContentPage
    {
        private readonly HomeViewModel _vm;

        public HomePage()
        {
            InitializeComponent();

            _vm = new HomeViewModel
            {
                NavigateToLogin   = () => Navigation.PopToRootAsync(),
                NavigateToDetalle = pago => Navigation.PushAsync(new DetallePagoPage(pago)),
                ShowAlert         = msg  => DisplayAlertAsync("⛔ Pago Bloqueado", msg, "Entendido"),
                ShowConfirm       = (title, msg) => DisplayAlertAsync(title, msg, "Sí", "No"),
            };

            BindingContext = _vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            // CargarAsync porque ahora consulta SQLite
            await _vm.CargarAsync();
        }
    }
}
