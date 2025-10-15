using citasmedicas.DATOS;
using citasmedicas.ENTIDADES;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace citasmedicas.NEGOCIOS
{
    public class Npaciente
    {
        public static DataTable Listar()
        {
            Dpacientes dpaciente = new Dpacientes();
            return dpaciente.Listar();
        }

        public static DataTable Buscar(string valor)
        {
            Dpacientes dpaciente = new Dpacientes();
            return dpaciente.Buscar(valor);
        }
        public static string Insertar(DateTime Fecha, string nombres, string apellidos, string direccion,
            string edad, string PA, string temp, string peso)
        {
            Dpacientes datos = new Dpacientes();

            datosPaciente Obj = new datosPaciente();
            Obj.Fecha = Fecha;
            Obj.nombres = nombres;
            Obj.apellidos = apellidos;
            Obj.direccion = direccion;
            Obj.edad = edad;
            Obj.PA = PA;
            Obj.temp = temp;
            Obj.peso = peso;
            return datos.Insertar(Obj);
        }

        public static string Actualizar(int id, DateTime Fecha, string nombreAnt, string nombres, string apellidos, string direccion,
            string edad, string PA, string temp, string peso)
        {
            Dpacientes datos = new Dpacientes();

            datosPaciente Obj = new datosPaciente();
            if (nombreAnt.Equals(nombres))
            {
                Obj.id_paciente = id;
                Obj.Fecha = Fecha;
                Obj.nombres = nombres;
                Obj.apellidos = apellidos;
                Obj.direccion = direccion;
                Obj.edad = edad;
                Obj.PA = PA;
                Obj.temp = temp;
                Obj.peso = peso;
                return datos.Actualizar(Obj);
            }
            else
            {
                Obj.id_paciente = id;
                Obj.Fecha = Fecha;
                Obj.nombres = nombres;
                Obj.apellidos = apellidos;
                Obj.direccion = direccion;
                Obj.edad = edad;
                Obj.PA = PA;
                Obj.temp = temp;
                Obj.peso = peso;
                return datos.Actualizar(Obj);
            }

        }
        public static string Eliminar(int id)
        {
            Dpacientes dpaciente = new Dpacientes();
            return dpaciente.Eliminar(id);
        }


    }
}
