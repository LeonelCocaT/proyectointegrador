using citasmedicas.ENTIDADES;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace citasmedicas.DATOS
{
    public class Dpacientes
    {
 

        public DataTable Listar()
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection SqlCon = new SqlConnection();

            try
            {
                SqlCon = Conexion.getInstancia().crearConexion();
                SqlCommand comando = new SqlCommand("paciente_listar", SqlCon);
                comando.CommandType = CommandType.StoredProcedure;
                SqlCon.Open();
                Resultado = comando.ExecuteReader();
                Tabla.Load(Resultado);
                return Tabla;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
        }
        public DataTable Buscar(String Valor)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection SqlCon = new SqlConnection();

            try
            {
                SqlCon = Conexion.getInstancia().crearConexion();
                SqlCommand comando = new SqlCommand("paciente_buscar", SqlCon);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@valor",SqlDbType.VarChar).Value = Valor;
                SqlCon.Open();
                Resultado = comando.ExecuteReader();
                Tabla.Load(Resultado);
                return Tabla;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
        }
        public string Insertar(datosPaciente Obj)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon = Conexion.getInstancia().crearConexion();
                SqlCommand comando = new SqlCommand("paciente_insertar", SqlCon);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = Obj.Fecha;
                comando.Parameters.Add("@nombres", SqlDbType.VarChar).Value = Obj.nombres;
                comando.Parameters.Add("@apellidos", SqlDbType.VarChar).Value = Obj.apellidos;
                comando.Parameters.Add("@direccion", SqlDbType.VarChar).Value = Obj.direccion;
                comando.Parameters.Add("@edad", SqlDbType.VarChar).Value = Obj.edad;
                comando.Parameters.Add("@PA", SqlDbType.VarChar).Value = Obj.PA;
                comando.Parameters.Add("@temp", SqlDbType.VarChar).Value = Obj.temp;
                comando.Parameters.Add("@peso", SqlDbType.VarChar).Value = Obj.peso;
                SqlCon.Open();
                rpta = comando.ExecuteNonQuery() == 1 ? "OK" : "NO SE PUEDE INGRESAR EL REGISTRO"; 

            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;

        }

        public string Actualizar(datosPaciente Obj)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon = Conexion.getInstancia().crearConexion();
                SqlCommand comando = new SqlCommand("paciente_actualizar", SqlCon);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@id_paciente", SqlDbType.Int).Value = Obj.id_paciente;
                comando.Parameters.Add("@Fecha", SqlDbType.DateTime).Value = Obj.Fecha;
                comando.Parameters.Add("@nombres", SqlDbType.VarChar).Value = Obj.nombres;
                comando.Parameters.Add("@apellidos", SqlDbType.VarChar).Value = Obj.apellidos;
                comando.Parameters.Add("@direccion", SqlDbType.VarChar).Value = Obj.direccion;
                comando.Parameters.Add("@edad", SqlDbType.VarChar).Value = Obj.edad;
                comando.Parameters.Add("@PA", SqlDbType.VarChar).Value = Obj.PA;
                comando.Parameters.Add("@temp", SqlDbType.VarChar).Value = Obj.temp;
                comando.Parameters.Add("@peso", SqlDbType.VarChar).Value = Obj.peso;
                SqlCon.Open();
                rpta = comando.ExecuteNonQuery() == 1 ? "OK" : "NO SE PUEDE ACTUALIZAR EL REGISTRO";

            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;

        }

        public string Eliminar(int id)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon = Conexion.getInstancia().crearConexion();
                SqlCommand comando = new SqlCommand("paciente_eliminar", SqlCon);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@id_paciente", SqlDbType.Int).Value = id;
               
                SqlCon.Open();
                rpta = comando.ExecuteNonQuery() == 1 ? "OK" : "NO SE PUEDE ELIMINAR EL REGISTRO";

            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;

        
    }

}
    }
