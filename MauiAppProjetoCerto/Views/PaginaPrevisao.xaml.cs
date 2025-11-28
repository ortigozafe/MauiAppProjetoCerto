using MauiAppProjetoCerto.Models;
using MauiAppProjetoCerto.Services;

namespace MauiAppProjetoCerto
{
    public partial class PaginaPrevisao : ContentPage
    {
        public PaginaPrevisao()
        {
            InitializeComponent();
        }

        private async void Button_Clicked_Previsao(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        
                        string info = $"Clima: {t.description}\n" +
                                      $"Mínima: {t.temp_min}°C\n" +
                                      $"Máxima: {t.temp_max}°C";

                        lbl_res.Text = info;

                       
                        Historico h = new Historico
                        {
                            Cidade = txt_cidade.Text,
                            DataConsulta = DateTime.Now,
                            Temperatura = t.temp_max ?? 0,
                            DescricaoClima = t.description
                        };

                        await App.DbHelper.InsertHistorico(h);
                    }
                    else
                    {
                        lbl_res.Text = "Cidade não encontrada ou erro na API.";
                    }
                }
                else
                {
                    await DisplayAlert("Aviso", "Digite o nome da cidade", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private async void Button_Historico_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ListagemHistorico());
        }

        private void Button_Logout_Clicked(object sender, EventArgs e)
        {
            App.Current.MainPage = new NavigationPage(new Login());
        }
    }
}