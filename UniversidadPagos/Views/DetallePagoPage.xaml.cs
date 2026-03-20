using UniversidadPagos.Models;
using UniversidadPagos.ViewModels;

namespace UniversidadPagos.Views
{
    public partial class DetallePagoPage : ContentPage
    {
        public DetallePagoPage(PagoPendienteDto pago)
        {
            InitializeComponent();

            var vm = new DetallePagoViewModel(pago)
            {
                NavigateToTarjeta = p  => Navigation.PushAsync(new PagoTarjetaPage(p)),
                ShowAlert         = msg => DisplayAlertAsync("Referencia Bancaria", msg, "Entendido"),
                GoBack            = ()  => Navigation.PopAsync(),
            };

            BindingContext = vm;
        }
    }
}
