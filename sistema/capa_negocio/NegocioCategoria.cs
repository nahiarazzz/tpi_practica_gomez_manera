using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using sistema.capa_datos;
namespace sistema.capa_negocio
{
    class NegocioCategoria
    {
        DatosCategoria categoriaDatos = new DatosCategoria();
        public DataTable MostrarCategoria()
        {
            return
                categoriaDatos.MostrarCategoria();
        }

    }
}
