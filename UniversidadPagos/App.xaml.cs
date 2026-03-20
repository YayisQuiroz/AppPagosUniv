using UniversidadPagos.Data;
using UniversidadPagos.Views;

namespace UniversidadPagos
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new LoadingPage())
            {
                BarBackgroundColor = Color.FromArgb("#0D1B6E"),
                BarTextColor       = Colors.White,
            };
        }

        protected override async void OnStart()
        {
            base.OnStart();

            try
            {
                await DatabaseContext.Instance.InicializarAsync();
            }
            catch (Exception ex)
            {
                // Muestra el error exacto en pantalla para poder diagnosticarlo
                MainPage = new ContentPage
                {
                    BackgroundColor = Colors.DarkRed,
                    Content = new ScrollView
                    {
                        Content = new Label
                        {
                            Text              = $"Error al inicializar la BD:\n\n{ex.Message}\n\n{ex.StackTrace}",
                            TextColor         = Colors.White,
                            FontSize          = 12,
                            Margin            = new Thickness(20),
                            VerticalOptions   = LayoutOptions.Center,
                        }
                    }
                };
                return;
            }

            // BD lista — navegar al Login
            MainPage = new NavigationPage(new LoginPage())
            {
                BarBackgroundColor = Color.FromArgb("#0D1B6E"),
                BarTextColor       = Colors.White,
            };
        }
    }
}
