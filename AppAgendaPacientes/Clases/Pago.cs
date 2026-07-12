using System;
using System.Collections.Generic;
using System.Text;

namespace AppAgendaPacientes.Clases
{
    class Pago
    {
        private int idPago;
        private int idPaciente;
        private int monto;
        private string concepto;
        private DateTime fecha;
        private bool estadopago;

        public int IdPago
        {
            get { return idPago; }
            set { idPago = value; }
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

        public bool EstadoPago
        {
            get { return estadopago; }
            set { estadopago = value; }
        }

        public int IdPaciente
        {
            get { return idPaciente; }
            set { idPaciente = value; }
        }


    }
}
