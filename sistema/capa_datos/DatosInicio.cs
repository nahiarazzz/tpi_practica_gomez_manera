using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace sistema.capa_datos
{
    class DatosInicio
    {
        public bool InicioSesion(string usuario, string contraseña)
        {
            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
            string sql="Select 1 from usuario where login=@usuario and psw=@contraseña limit 1";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contraseña", contraseña);

                object validacion = cmd.ExecuteScalar();
                return validacion != null;
            }
        }
    }
}       