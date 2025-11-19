using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sistema.Entidades
{
    class cliente
    {
        public string nombre_ap { get; set; }
        public int dni { get; set; }
        public string contacto { get; set; }
        public string descripcion { get; set; }
        public int estado { get; set; }
        public DateTime fecha_registro { get; set; }
    }
}
