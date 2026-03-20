using UniversidadPagos.Models;
using UniversidadPagos.ViewModels;

namespace UniversidadPagos.Views
{
    public partial class ComprobantePage : ContentPage
    {
        private readonly ComprobanteViewModel _vm;

        public ComprobantePage(PagoPendienteDto pago, Tarjeta tarjeta)
        {
            InitializeComponent();

            _vm = new ComprobanteViewModel(pago, tarjeta)
            {
                NavigateToHome = async () =>
                {
                    await Navigation.PopToRootAsync();
                    await Navigation.PushAsync(new HomePage());
                },
                ShowAlertAsync = (title, msg) => DisplayAlertAsync(title, msg, "Aceptar"),
            };

            BindingContext = _vm;
        }

        protected override bool OnBackButtonPressed()
        {
            _vm.InicioCommand.Execute(null);
            return true;
        }
    }
}
