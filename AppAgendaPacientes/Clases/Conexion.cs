using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using System.Data;


namespace AppAgendaPacientes.Clases
{
     class Conexion
    {
        private string cadConexion;
        SqliteConnection conexion;

        public Conexion(string cadConex) 
        {
            cadConexion = cadConex;
        }
        public bool conectar() 
        {
            try
            {
                conexion = new SqliteConnection(cadConexion);
                conexion.Open();
                return true;
            }
            catch { return false; }
        }

        public SqliteDataReader consulta(string consul) 
        {
            if (conectar()) 
            {
                try
                {
                    SqliteCommand comando = new SqliteCommand(consul, conexion);
                    return comando.ExecuteReader();
                }
                catch(Exception ex) 
                { 
                    Console.WriteLine(ex.Message);
                    conexion.Close();
                }
            }
          
            return null;
        }



        public bool comando(string comand) 
        {
            if (conectar()) 
            {
                try
                {
                    SqliteCommand consul = new SqliteCommand(comand, conexion);
                    consul.ExecuteNonQuery();
                    conexion.Close();
                    return true;
                }
                catch (Exception ex)
                {
                    conexion.Close();
                    throw;
                }
            }
            return false;

        }

        public void CerrarConexion()
        {
            if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }
        }
    }
}
