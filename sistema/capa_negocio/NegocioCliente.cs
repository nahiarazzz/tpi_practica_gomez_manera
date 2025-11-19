using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using sistema.capa_datos;

namespace sistema.capa_negocio
{
    class NegocioCliente
    {
        DatosClientes datos = new DatosClientes();
        public DataTable MostrarClientes()
        {
            return datos.MostrarClientes();
        }
        public void InsertarCliente(string nombre_ap,int dni, string contacto, string direccion,int estado)
        {
            datos.InsertarCliente(nombre_ap, dni,  contacto,  direccion, estado);
        }
        public bool EditarCliente(int id_cliente, string nombre_ap, int dni, string contacto, string direccion, int estado)
        {
            return datos.EditarCliente(id_cliente, nombre_ap, dni, contacto, direccion, estado);
        }
        public void EliminarCliente(int id_cliente)
        {
            datos.EliminarCliente(id_cliente);
        }

    }
}
