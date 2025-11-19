using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using sistema.capa_datos;

namespace sistema.capa_negocio
{
    class NegocioUsuario
    {
        DatosInicio datosUsuario = new DatosInicio();
        public bool InicioSesion(string usuario, string contraseña)
        {
            return datosUsuario.InicioSesion(usuario, contraseña);
        }
    }
}
