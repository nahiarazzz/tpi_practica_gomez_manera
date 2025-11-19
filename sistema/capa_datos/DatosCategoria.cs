using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace sistema.capa_datos
{
    class DatosCategoria
    {
        public DataTable MostrarCategoria()
        {
            DataTable tabla = new DataTable();
            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
                string sql = "select id_categoria, nombre from categoria";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
          
            }
        }
    }

