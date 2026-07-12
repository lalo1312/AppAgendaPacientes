namespace AppAgendaPacientes;

using AppAgendaPacientes.Clases;
using Microsoft.Data.Sqlite;

public partial class AgregarPagoPage : ContentPage
{
    private Conexion con;
    public AgregarPagoPage()
	{
		InitializeComponent();

        pickerFecha.Date = DateTime.Now;
        string ruta = Path.Combine(FileSystem.AppDataDirectory, "Agenda.db");
        con = new Conexion($"Data Source={ruta}");
        LlenarPkPaciente();

    }

    public  async void OnGuardarClicked(object sender, EventArgs e)
    {
        // Lógica para guardar el pago
        if (!ValidarCampos())
            return;

        try
        {
            Paciente paciente = (Paciente)pkPaciente.SelectedItem;

            string concepto;

            if (string.IsNullOrWhiteSpace(entryConcepto.Text))
                concepto = "Sin concepto";
            else
                concepto = entryConcepto.Text.Trim();

            int pagado = swPagado.IsToggled ? 1 : 0;
            int montoEntero = Convert.ToInt32(decimal.Parse(entryMonto.Text.Trim()));

            string consulta = $"INSERT INTO Pagos(PacienteId, Monto, Concepto, Fecha, EstadoPago) " +
                              $"VALUES({paciente.Idpaciente}, {montoEntero}, '{concepto}', '{pickerFecha.Date:yyyy-MM-dd}', {pagado})";




            if (con.comando(consulta))
            {
                await DisplayAlert("Éxito", "El pago fue guardado correctamente.", "OK");
                await Navigation.PopAsync();
            }
            else 
            { 
                await DisplayAlert("Error", "No se pudo guardar el pago.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    public bool ValidarCampos()
    {
        
        if (string.IsNullOrWhiteSpace(entryMonto.Text))
        {
            DisplayAlert("Error", "El monto no puede estar vacío.", "OK");
            return false;
        }
        if (!decimal.TryParse(entryMonto.Text, out decimal monto) || monto <= 0)
        {
            DisplayAlert("Error", "El monto debe ser un número positivo.", "OK");
            return false;
        }
        if (pickerFecha.Date > DateTime.Now)
        {
            DisplayAlert("Error", "La fecha no puede ser futura.", "OK");
            return false;
        }
        if (pkPaciente.SelectedIndex == -1)
        {
            DisplayAlert("Error", "Seleccione un paciente.", "OK");
            return false;
        }
        return true;
    }

    public void LlenarPkPaciente()
    {
        pkPaciente.ItemsSource = ObtenerPacientes();
        pkPaciente.ItemDisplayBinding = new Binding("Nombre");
    }

    public List<Paciente> ObtenerPacientes()
    {
        List<Paciente> lista = new List<Paciente>();

        SqliteDataReader reader = con.consulta("SELECT Id, Nombre FROM Pacientes");

        while (reader.Read())
        {
            Paciente p = new Paciente();

            p.Idpaciente = reader.GetInt32(0);
            p.Nombre = reader.GetString(1);

            lista.Add(p);
        }

        reader.Close();
        con.CerrarConexion();

        return lista;
    }

  
}