using System;
using System.Collections.Generic;
using System.Text;

namespace AppAgendaPacientes.ClasesVista
{
    public class PagoVista
    {
        private int idPago;
        private int pacienteId;
        private string nombrePaciente;
        private int monto;
        private string concepto;
        private DateTime fecha;
        private bool pagado;

        public int IdPago
        {
            get { return idPago; }
            set { idPago = value; }
        }

        public int PacienteId
        {
            get { return pacienteId; }
            set { pacienteId = value; }
        }

        public string NombrePaciente
        {
            get { return nombrePaciente; }
            set { nombrePaciente = value; }
        }

        public int Monto
        {
            get { return monto; }
            set { monto = value; }
        }

        public string Concepto
        {
            get { return concepto; }
            set { concepto = value; }
        }

        public DateTime Fecha
        {
            get { return fecha; }
            set { fecha = value; }
        }

        public bool Pagado
        {
            get { return pagado; }
            set { pagado = value; }
        }

        public string EstadoPago
        {
            get
            {
                return pagado ? "🟢 Pagado" : "🔴 Pendiente";
            }
        }

        public string MontoTexto
        {
            get
            {
                return $"${Monto:N2}";
            }
        }

        public string FechaTexto
        {
            get
            {
                return Fecha.ToString("dd/MM/yyyy");
            }
        }

    }
}
