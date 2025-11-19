using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sistema.Entidades
{
    class producto
    {
        public int CodProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int IdCategoria { get; set; }
        public int StockActual { get; set; }
        public int StockMin { get; set; }
        public int Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
 