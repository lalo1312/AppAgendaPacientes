using AppAgendaPacientes.Clases;
using AppAgendaPacientes.ClasesVista;
using Microsoft.Data.Sqlite;
using System.Collections.ObjectModel;

namespace AppAgendaPacientes;

public partial class PacientesPage : ContentPage
{
    private string ruta;
    public ObservableCollection<Paciente> ListaPaciente { get; set; }
    private Conexion con;
    public PacientesPage()
	{
		InitializeComponent();
        ruta = Path.Combine(FileSystem.AppDataDirectory, "Agenda.db");
        ListaPaciente = new ObservableCollection<Paciente>();
        con = new Conexion($"Data Source={ruta}");
        BindingContext = this;
        CargarPacientes();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        ListaPaciente.Clear();
        CargarPacientes();
    }

    private async void seleccionarPaciente(object sender, SelectionChangedEventArgs e)
    {
        

        if (e.CurrentSelection.Count > 0)
        {
            Paciente pacienteSeleccionado = e.CurrentSelection[0] as Paciente;

            string Opcion = await DisplayActionSheet("Opciones", "Cancelar", null, "Editar", "Eliminar");

            switch (Opcion)
            {
                case "Editar":
                    await Shell.Current.GoToAsync(nameof(AgregarPacientePage),
                     new Dictionary<string, object>
                     {
                         ["Paciente"] = pacienteSeleccionado
                     });
                    break;



                case "Eliminar":
                    bool confirmacion = await DisplayAlert("Confirmación", "¿Estás seguro de eliminar este paciente? \n Se Eliminaran todos sus Datos", "Sí", "No");
                    if (confirmacion)
                    {
                        string query1 = $"DELETE FROM Citas WHERE Pacienteid = {pacienteSeleccionado.Idpaciente}";
                        string query2 = $"DELETE FROM Pagos WHERE Pacienteid = {pacienteSeleccionado.Idpaciente}";
                        string query3 = $"DELETE FROM Pacientes WHERE Id = {pacienteSeleccionado.Idpaciente}";
                        con.comando(query1);
                        con.comando(query2);
                        con.comando(query3);
                        ListaPaciente.Remove(pacienteSeleccionado);
                    }
                    break;
            }
        }
    }

    public void btnBuscar_Clicked(object sender, EventArgs e)
    {
        string buscado = entryBuscar.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(buscado))
        {
            ListaPaciente.Clear();
            CargarPacientes();
        }
        else
        {
            ObservableCollection<Paciente> resultados = BuscarPaciente(buscado);
            ListaPaciente.Clear();
            foreach (var paciente in resultados)
            {
                ListaPaciente.Add(paciente);
            }
        }
    }

    public void onEntryBuscar_TextChanged(object sender, TextChangedEventArgs e)
    {
        string buscado = entryBuscar.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(buscado))
        {
            ListaPaciente.Clear();
            CargarPacientes();
        }
    }

    public void CargarPacientes()
    {

        SqliteDataReader reader = con.consulta(@"SELECT Id,
                                                 Nombre,
                                                 Edad,
                                                 Numero
                                                 FROM Pacientes");


        if (reader != null)
        {
            while (reader.Read())
            {
                Paciente paciente = new Paciente();

                paciente.Idpaciente = reader.GetInt32(0);
                paciente.Nombre = reader.GetString(1);
                paciente.Edad = reader.GetInt32(2);
                paciente.Numero = reader.GetString(3);
               

                ListaPaciente.Add(paciente);
            }
            reader.Close();
        }
    }

    private async void btnAgregar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("AgregarPacientePage");
    }

    public ObservableCollection<Paciente> BuscarPaciente(string buscado)
    {
        ObservableCollection<Paciente> resultados = new ObservableCollection<Paciente>();
        string busqueda = new string(buscado.ToLower().Where(c => char.IsLetter(c) || c == ' ').ToArray()).Trim();

        try
        {
            string query = @"SELECT Id,
                                    Nombre,
                                    Edad,
                                    Numero
                                    FROM Pacientes
                                    WHERE LOWER(Nombre) LIKE '%" + busqueda + "%'";

            SqliteDataReader reader = con.consulta(query);
            if (reader != null)
            {
                while (reader.Read())
                {
                    Paciente paciente = new Paciente();
                    paciente.Idpaciente = reader.GetInt32(0);
                    paciente.Nombre = reader.GetString(1);
                    paciente.Edad = reader.GetInt32(2);
                    paciente.Numero = reader.GetString(3);
                    resultados.Add(paciente);
                }

                reader.Close();
            }
        }
        catch (Exception ex) { DisplayAlert("Error", ex.Message, "OK"); }
        finally { con.CerrarConexion(); }

        return resultados;
    }
}