using System.Collections.ObjectModel;

namespace MauiAppProjetoCerto
{
    public partial class ListagemHistorico : ContentPage
    {
        public ListagemHistorico()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CarregarDados();
        }

        private async Task CarregarDados()
        {
            var lista = await App.DbHelper.GetAllHistorico();
            lista_historico.ItemsSource = lista;
        }

        private async void Button_Filtrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                DateTime inicio = dtp_inicio.Date;
                DateTime fim = dtp_fim.Date;

                if (inicio > fim)
                {
                    await DisplayAlert("Erro", "A data inicial não pode ser maior que a final.", "OK");
                    return;
                }

                var listaFiltrada = await App.DbHelper.FiltrarHistorico(inicio, fim);
                lista_historico.ItemsSource = listaFiltrada;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private async void Button_Limpar_Clicked(object sender, EventArgs e)
        {
            await CarregarDados();
        }
    }
}