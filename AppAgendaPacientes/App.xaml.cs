
using AppAgendaPacientes.Clases;
using Microsoft.Extensions.DependencyInjection;

namespace AppAgendaPacientes
{
    public partial class App : Application
    {
        public static string ruta;
        private static Conexion con;
        public App()
        {
            InitializeComponent();
            ruta = Path.Combine(FileSystem.AppDataDirectory, "Agenda.db");
            con = new Conexion($"Data Source={ruta}");
            BorrarTablas();
            CrearBaseDatos();
            insertarprueba();

        }

        private void CrearBaseDatos()
        {
            
            con.comando("PRAGMA foreign_keys = ON;");

            con.comando(@"
            CREATE TABLE IF NOT EXISTS Pacientes(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nombre TEXT,
            Numero TEXT,
            Edad INTEGER )");

            con.comando(@"
            CREATE TABLE IF NOT EXISTS Citas(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PacienteId INTEGER,
            FechaHora TEXT,
            Motivo TEXT,
            FOREIGN KEY(PacienteId) REFERENCES Pacientes(Id))");

            con.comando(@"
            CREATE TABLE IF NOT EXISTS Pagos(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PacienteId INTEGER,
            Monto INTEGER,
            Concepto TEXT,
            Fecha TEXT,
            EstadoPago INTEGER,
            FOREIGN KEY(PacienteId) REFERENCES Pacientes(Id))");
        }

        public void insertarprueba()
        {
            con.comando("insert into Pacientes (Nombre,Numero,Edad) values ('John Doe', '123456789', 30)");
            con.comando("insert into Pacientes (Nombre,Numero,Edad) values ('Alicia', '125556789', 22)");
            con.comando("insert into Pacientes (Nombre,Numero,Edad) values ('Alicia valenzuela', '125556789', 22)");
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        private void BorrarTablas()
        {
            con.comando("PRAGMA foreign_keys = OFF;");

            con.comando("DROP TABLE IF EXISTS Pagos;");
            con.comando("DROP TABLE IF EXISTS Citas;");
            con.comando("DROP TABLE IF EXISTS Pacientes;");

            con.comando("PRAGMA foreign_keys = ON;");
        }
    }
}