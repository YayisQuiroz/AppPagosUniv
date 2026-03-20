using UniversidadPagos.ViewModels;

namespace UniversidadPagos.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly LoginViewModel _vm;

        public LoginPage()
        {
            InitializeComponent();

            _vm = new LoginViewModel
            {
                NavigateToHome = () => Navigation.PushAsync(new HomePage())
            };

            BindingContext = _vm;
        }
    }
}
