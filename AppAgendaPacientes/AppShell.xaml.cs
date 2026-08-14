namespace AppAgendaPacientes
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("PagosPage", typeof(PagosPage));
            Routing.RegisterRoute("CitasPage", typeof(CitasPage));
            Routing.RegisterRoute("PacientesPage", typeof(PacientesPage));
            //Agregar
            Routing.RegisterRoute("AgregarPagoPage", typeof (AgregarPagoPage));
            //Routing.RegisterRoute("AgregarCitaPage", typeof(AgregarCitaPage));
            Routing.RegisterRoute("AgregarPacientePage", typeof(AgregarPacientePage));
        }
    }
}
