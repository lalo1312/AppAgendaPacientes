namespace AppAgendaPacientes
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnPacientes_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PacientesPage());
        }

        private async void btnCitas_Clicked(object sender, EventArgs e)
        {
             await Shell.Current.GoToAsync("CitasPage");
        }

        private async void btnPagos_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("PagosPage");
        }

    }
}
