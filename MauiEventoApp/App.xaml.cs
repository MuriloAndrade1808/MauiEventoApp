
using MauiEventoApp.Models;

namespace MauiEventoApp
{
    public partial class App : Application
    {
        public List<Local> lista_locais = new List<Local>
        {
            new Local()
            {
                Descricao = "Paraíso Kids"
            },
            new Local()
            {
                Descricao = "Maravalle"
            },
            new Local()
            {
                Descricao = "Buffet LRN"
            },
            new Local()
            {
                Descricao = "Casa Prime"
            }
        };
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.CadastroEventos());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Height = 600;
            window.Width = 400;

            return window;
        }
    }
}
