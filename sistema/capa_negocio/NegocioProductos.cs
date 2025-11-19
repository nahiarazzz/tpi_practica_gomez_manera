using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using sistema.capa_datos;

namespace sistema.capa_negocio
{
    public class NegocioProductos
    {
        DatosProductos datos = new DatosProductos();

        public DataTable MostrarProductos()
        {
            return datos.MostrarProductos();
        }
        public void InsertarProducto(int cod, string nombre, string descripcion, decimal precio, int id_categoria, int stockActual, int stockMin, int estado)
        {
            datos.InsertarProducto(cod, nombre, descripcion, precio, id_categoria, stockActual, stockMin, estado);
        }
        public bool EditarProducto(int id, int cod, string nombre, string descripcion, decimal precio, int id_categoria, int stockActual, int stockMin, int estado)
        {
            return datos.EditarProducto(id, cod, nombre, descripcion, precio, id_categoria, stockActual, stockMin, estado);
        }
        public void EliminarProducto(int id)
        {
            datos.EliminarProducto(id);
        }
       
    }
}
