using System;
using System.Collections.Generic;
using System.Text;

namespace AppAgendaPacientes.Clases
{
    public class Cita
    {
        private Paciente paciente;
        private DateTime fechaHora;
        private string motivo;

        public Paciente Paciente 
        { 
            get { return paciente; }
            set { paciente = value; }
        }
        
        public DateTime FechaHora
        {
            get { return fechaHora; }
            set { fechaHora = value; }
        }
        public string Motivo { 
            get { return motivo; }
            set { motivo = value; }
        }


    }
}
