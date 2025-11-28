namespace MauiAppProjetoCerto
{
    public partial class Login : ContentPage
    {
        public Login()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                string email = txt_email.Text;
                string senha = txt_senha.Text;

                var usuario = await App.DbHelper.ValidarLogin(email, senha);

                if (usuario != null)
                {

                    App.Current.MainPage = new NavigationPage(new PaginaPrevisao());

                }
                else
                {
                    await DisplayAlert("Erro", "E-mail ou senha incorretos.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", "Ocorreu um erro: " + ex.Message, "OK");
            }
        }

        private async void Button_Cadastrar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Cadastro());
        }
    }
}