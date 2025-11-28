using MauiAppProjetoCerto.Models;

namespace MauiAppProjetoCerto
{
    public partial class Cadastro : ContentPage
    {
        public Cadastro()
        {
            InitializeComponent();
        }

        private async void Button_Salvar_Clicked(object sender, EventArgs e)
        {
            try
            {
                Usuario u = new Usuario
                {
                    Nome = txt_nome.Text,
                    DataNascimento = dtp_nascimento.Date,
                    Email = txt_email.Text,
                    Senha = txt_senha.Text
                };

                await App.DbHelper.InsertUsuario(u);

                await DisplayAlert("Sucesso", "Conta criada!", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private async void Button_Voltar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}