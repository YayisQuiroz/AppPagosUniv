using UniversidadPagos.Models;
using UniversidadPagos.ViewModels;

namespace UniversidadPagos.Views
{
    public partial class PagoTarjetaPage : ContentPage
    {
        public PagoTarjetaPage(PagoPendienteDto pago)
        {
            InitializeComponent();

            var vm = new PagoTarjetaViewModel(pago)
            {
                NavigateToComprobante = (p, t) => Navigation.PushAsync(new ComprobantePage(p, t)),
                GoBack = () => Navigation.PopAsync(),
            };

            BindingContext = vm;
        }
    }
}
