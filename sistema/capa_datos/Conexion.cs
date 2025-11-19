using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace sistema.capa_datos
{
    public class Conexion
    {
        private static string cadena = "datasource=127.0.0.1;port=3306;username=root;password=1234;database=sistema;";
        public static MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(cadena);
            try
            {
                conexion.Open();
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error al conectar con la base de datos: " + ex.Message);
            }
            return conexion;
        }
    }
}
