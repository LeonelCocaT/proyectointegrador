using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace citasmedicas.DATOS
{
    public class Conexion
    {
        private string Base;
        private string Servidor;
        private string Usuario;
        private string Clave;
        private bool Seguridad;

        private static Conexion con = null;


        private Conexion()
        {
            this.Base = "citasmedicas";
            this.Servidor = "DellHS\\MSSQLSERVER01";
            this.Usuario = "DELLHS\\Dell";
            this.Seguridad = true;

        }
        public SqlConnection crearConexion()
            { SqlConnection cadena = new SqlConnection();

            try 
            {
                cadena.ConnectionString = "server=" + this.Servidor + "; Database=" + this.Base + ";";
                if (this.Seguridad)
                {
                    cadena.ConnectionString = cadena.ConnectionString + "Integrated Security = SSPI";
                }
                else
                {
                    cadena.ConnectionString = cadena.ConnectionString + "User Id =" + this.Usuario;
                }
            }
            catch (Exception ex)
            {
                cadena = null;
                throw ex;
            }
            return cadena;

        }

        public static Conexion getInstancia()
        {
            if (con == null)
            {
                con = new Conexion();
            }
            return con;
        }
    }

}
