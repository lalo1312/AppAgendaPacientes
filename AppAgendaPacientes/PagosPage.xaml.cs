namespace AppAgendaPacientes;

using AppAgendaPacientes.Clases;
using AppAgendaPacientes.ClasesVista;
using Microsoft.Data.Sqlite;
using System.Collections.ObjectModel;

public partial class PagosPage : ContentPage
{
    private string ruta;
    public ObservableCollection<PagoVista> ListaPagos { get; set; }
    private Conexion con;
    public PagosPage()
	{
		InitializeComponent();
        ruta = Path.Combine(FileSystem.AppDataDirectory, "Agenda.db");
        ListaPagos = new ObservableCollection<PagoVista>();
        con = new Conexion($"Data Source={ruta}");
        BindingContext = this;
        CargarPagos();
        //probarconsulta();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        ListaPagos.Clear();
        CargarPagos();
    }

    
    public  void CargarPagos()
    {

        SqliteDataReader reader = con.consulta(@"SELECT P.Id,
                                                 P.PacienteId,
                                                 Pa.Nombre,
                                                 P.Monto,
                                                 P.Concepto,
                                                 P.Fecha,
                                                 P.EstadoPago
                                                 FROM Pagos P INNER JOIN Pacientes Pa
                                                 ON P.PacienteId = Pa.Id");


        /*string idpago = $"{reader.GetInt32(0)}";
        string pacienteid = $"{reader.GetInt32(1)}";
        string nombrepaciente = $"{reader.GetString(2)}";
        string monto = $"{reader.GetInt32(3)}";
        string concepto = $"{reader.GetString(4)}";
        string fecha = $"{reader.GetString(5)}";
        string estadopago = $"{reader.GetInt32(6)}";

        string mensaje = $"IdPago: {idpago}, PacienteId: {pacienteid}, NombrePaciente: {nombrepaciente}, Monto: {monto}, Concepto: {concepto}, Fecha: {fecha}, EstadoPago: {estadopago}";
         DisplayAlert("prueba", mensaje, "OK");*/


        if (reader != null) 
            {
                while(reader.Read())
                {
                    PagoVista pago = new PagoVista();

                    pago.IdPago = reader.GetInt32(0);
                    pago.PacienteId = reader.GetInt32(1);
                    pago.NombrePaciente = reader.GetString(2);
                    pago.Monto = reader.GetInt32(3);
                    pago.Concepto = reader.GetString(4);
                    pago.Fecha = DateTime.Parse(reader.GetString(5));
                    pago.Pagado = reader.GetInt32(6) == 1;

                    ListaPagos.Add(pago);
                }
                reader.Close();
            }
        }


    private async void btnAgregar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("AgregarPagoPage");
    }
    

    public void probarconsulta()
    {
        // Usamos 'using' para asegurar que el reader se cierre correctamente al terminar
        using (SqliteDataReader reader = con.consulta(@"SELECT P.Id, 
                                                           P.PacienteId, 
                                                           Pa.Nombre, 
                                                           P.Monto, 
                                                           P.Concepto, 
                                                           P.Fecha, 
                                                           P.EstadoPago 
                                                    FROM Pagos P 
                                                    INNER JOIN Pacientes Pa ON P.PacienteId = Pa.Id"))
        {
            // 1. Validamos que no sea nulo Y que contenga al menos un registro
            if (reader != null && reader.Read())
            {
                // 2. Procesamos los resultados del registro actual
                string idpago = reader.GetInt32(0).ToString();
                string pacienteid = reader.GetInt32(1).ToString();
                string nombrepaciente = reader.GetString(2);
                string monto = reader.GetInt32(3).ToString();
                string concepto = reader.GetString(4);
                string fecha = reader.GetString(5);
                string estadopago = reader.GetInt32(6).ToString();

                string mensaje = $"IdPago: {idpago}, PacienteId: {pacienteid}, NombrePaciente: {nombrepaciente}, Monto: {monto}, Concepto: {concepto}, Fecha: {fecha}, EstadoPago: {estadopago}";

                DisplayAlert("prueba", mensaje, "OK");
            }
            else
            {
                DisplayAlert("prueba", "No se encontraron registros.", "OK");
            }
        } // Aquí el 'using' cierra el reader automáticamente, ya no necesitas reader.Close()
    }
  
}