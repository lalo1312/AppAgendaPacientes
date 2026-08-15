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
        datePickerTotal.Date = DateTime.Today;
        ruta = Path.Combine(FileSystem.AppDataDirectory, "Agenda.db");
        ListaPagos = new ObservableCollection<PagoVista>();
        con = new Conexion($"Data Source={ruta}");
        BindingContext = this;
        //probarconsulta();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        lblTotalDia.Text = "$0.00";
        ListaPagos.Clear();
        CargarPagos();
    }

    private async void seleccionarPago(object sender, SelectionChangedEventArgs e)
    {
        await DisplayAlert("Prueba", "Entró al evento", "OK");

        if (e.CurrentSelection.Count > 0)
        {
            PagoVista pagoSeleccionado = e.CurrentSelection[0] as PagoVista;
            
            string Opcion = await DisplayActionSheet("Opciones", "Cancelar", null, "Editar", "Eliminar");

            switch (Opcion) 
            {
                case "Editar":
                    await Shell.Current.GoToAsync(nameof(AgregarPagoPage),
                     new Dictionary<string, object>
                   {
                        ["Pago"] = pagoSeleccionado
                   });
                    break;



                case "Eliminar":
                    bool confirmacion = await DisplayAlert("Confirmación", "¿Estás seguro de eliminar este pago?", "Sí", "No");
                    if (confirmacion)
                    {
                        string query = $"DELETE FROM Pagos WHERE Id = {pagoSeleccionado.IdPago}";
                        con.comando(query);
                        ListaPagos.Remove(pagoSeleccionado);
                    }
                    break;
            }


        }
    }

    public void datePickerTotal_DateSelected(object sender, DateChangedEventArgs e) 
    {

        DateTime fechaSeleccionada = (DateTime)datePickerTotal.Date;

        ListaPagos.Clear();
        ActualizarTotalDia(fechaSeleccionada);
        CargarPagosPorFecha(fechaSeleccionada);
    }
    public  void btnBuscar_Clicked(object sender, EventArgs e)
    {
        string buscado = entryBuscar.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(buscado))
        {
            ListaPagos.Clear();
            CargarPagos();
        }
        else
        {
            ObservableCollection<PagoVista> resultados = BuscarPagos(buscado);
            ListaPagos.Clear();
            foreach (var pago in resultados)
            {
                ListaPagos.Add(pago);
            }
        }
    }


    public void onEntryBuscar_TextChanged(object sender, TextChangedEventArgs e) 
    {
        string buscado = entryBuscar.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(buscado)) 
        { 
            ListaPagos.Clear();
            CargarPagos();
        }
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


    public void ActualizarTotalDia(DateTime fechaSeleccionada) 
    {
        string fecha = fechaSeleccionada.ToString("yyyy-MM-dd");

        string query = $@"
        SELECT COALESCE(SUM(Monto), 0)
        FROM Pagos
        WHERE DATE(Fecha) = '{fecha}' and EstadoPago = 1";

        using var reader = con.consulta(query);

        if (reader.Read())
        {
            double total = reader.GetDouble(0);

            lblTotalDia.Text = $"${total:F2}";
        }
    }
    public void CargarPagosPorFecha(DateTime fecha)
    {
        string fechaFormateada = fecha.ToString("yyyy-MM-dd");
        string query = $@"
            SELECT P.Id,
                   P.PacienteId,
                   Pa.Nombre,
                   P.Monto,
                   P.Concepto,
                   P.Fecha,
                   P.EstadoPago
            FROM Pagos P
            INNER JOIN Pacientes Pa ON P.PacienteId = Pa.Id
            WHERE DATE(P.Fecha) = '{fechaFormateada}'";
        SqliteDataReader reader = con.consulta(query);
        if (reader != null)
        {
            while (reader.Read())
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


    public ObservableCollection<PagoVista> BuscarPagos(string buscado) 
    {
        ObservableCollection<PagoVista> resultados = new ObservableCollection<PagoVista>();
        string busqueda = new string( buscado.ToLower().Where(c => char.IsLetter(c) || c == ' ').ToArray()).Trim();

        try
        {
            string query = @"SELECT P.Id, P.PacienteId, Pa.Nombre,
                 P.Monto, P.Concepto,
                 P.Fecha, P.EstadoPago
                 FROM Pagos P
                 INNER JOIN Pacientes Pa
                 ON P.PacienteId = Pa.Id
                 WHERE LOWER(Pa.Nombre) LIKE '%" + busqueda + "%'";

            SqliteDataReader reader = con.consulta(query);
            if (reader != null)
            {
                while (reader.Read())
                {
                    PagoVista pago = new PagoVista();
                    pago.IdPago = reader.GetInt32(0);
                    pago.PacienteId = reader.GetInt32(1);
                    pago.NombrePaciente = reader.GetString(2);
                    pago.Monto = reader.GetInt32(3);
                    pago.Concepto = reader.GetString(4);
                    pago.Fecha = DateTime.Parse(reader.GetString(5));
                    pago.Pagado = reader.GetInt32(6) == 1;
                    resultados.Add(pago);
                }

                reader.Close();
            }
        }
        catch (Exception ex) { DisplayAlert("Error", ex.Message, "OK"); }
        finally { con.CerrarConexion(); }
        
        return resultados;
    }
}