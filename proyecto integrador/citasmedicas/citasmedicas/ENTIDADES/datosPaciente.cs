using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace citasmedicas.ENTIDADES
{
    public class datosPaciente
    {

        public int id_paciente { get; set; }
        public DateTime Fecha { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string direccion { get; set; }
        public string edad { get; set; }
        public string PA { get; set; }
        public string temp { get; set; }
        public string peso { get; set; }


    }
}
