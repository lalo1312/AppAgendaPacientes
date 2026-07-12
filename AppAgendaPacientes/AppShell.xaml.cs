namespace AppAgendaPacientes
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("PagosPage", typeof(PagosPage));
            Routing.RegisterRoute("CitasPage", typeof(CitasPage));
            Routing.RegisterRoute("AgregarPagoPage", typeof (AgregarPagoPage));
        }
    }
}
