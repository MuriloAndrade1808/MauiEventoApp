using MauiEventoApp.Models;
namespace MauiEventoApp.Views;

public partial class CadastroEventos : ContentPage
{
    App PropriedadesApp;
	public CadastroEventos()
	{
		InitializeComponent();
        PropriedadesApp = (App)Application.Current;

        pck_local.ItemsSource = PropriedadesApp.lista_locais;

        dtpck_inicio.MinimumDate = DateTime.Now;
        dtpck_inicio.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dtpck_termino.MinimumDate = dtpck_inicio.Date.AddDays(1);
        dtpck_termino.MaximumDate = dtpck_inicio.Date.AddMonths(6);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Evento ev = new Evento
            {
                LocalSelecionado = (Local)pck_local.SelectedItem,
                QntPart = Convert.ToInt32(stp_part.Value),
                DataInicio = dtpck_inicio.Date,
                DataTermino = dtpck_termino.Date,
                ValorPart = Convert.ToInt32(cost_pck.Text),
                NomeEvento = name_pck.Text,
            };
            await Navigation.PushAsync(new EventoCadastrado()
            {
                BindingContext = ev
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private void Button_Clicked_1(object sender, EventArgs e)
    {
        try
        {
            Navigation.PushAsync(new Sobre());
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private void dtpck_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_inicio = elemento.Date;

        dtpck_termino.MinimumDate = dtpck_inicio.Date.AddDays(1);
        dtpck_termino.MaximumDate = dtpck_inicio.Date.AddMonths(6);
    }
}