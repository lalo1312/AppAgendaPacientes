using System;
using System.Collections.Generic;
using System.Text;

namespace AppAgendaPacientes.Clases
{
    public class Paciente
    {
        private int idpaciente;
        private string nombre;
        private string numero;
        private int edad;

        public int Idpaciente 
        { 
            get {return idpaciente;}
            set { this.idpaciente = value; }  
        }

        public string Nombre 
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Numero 
        { 
            get { return numero; }
            set { numero = value;}
        }

        public int Edad 
        {
            get { return edad; }
            set { edad = value; }
        }

    }
}
