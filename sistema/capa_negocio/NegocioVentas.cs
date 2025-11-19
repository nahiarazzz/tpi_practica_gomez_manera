using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using sistema.capa_datos;

namespace sistema.capa_negocio
{
    class NegocioVentas
    {
        DatosVentas datosVentas = new DatosVentas();

        public int BuscarIdCliente(long dni)
        {
            return datosVentas.BuscarClienteDni(dni);
        }

        public int GenerarTicket(int id_cliente,  int id_usuario, decimal total, string pago)
        {
            return datosVentas.CrearTicket(id_cliente,id_usuario, total, pago);
        }
    }
}
