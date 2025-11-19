using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;


namespace sistema.capa_datos
{
    class DatosVentas
    {
        public int BuscarClienteDni (long dni)
        {
            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
            int id=-1;
            string sql="select id_cliente from cliente where dni=@dni limit 1";
            MySqlCommand cmd = new MySqlCommand(sql, conexion);
            {
            cmd.Parameters.AddWithValue("@dni", dni);
                var result =cmd.ExecuteScalar();
                if (result !=null)
                {
                id=Convert.ToInt32(result);
                }
            }
            return id;
            }
        }
        public int CrearTicket(int id_cliente, int id_usuario, decimal total, string pago)
        {
            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
                int nuevoId = 0;

                string sql = @"INSERT INTO ticket (id_usuario, id_cliente, total, pago, estado, fecha_registro)
                             VALUES (@idUsuario, @idCliente, @total, @pago, 1, NOW());
                             SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);

                {
                    cmd.Parameters.AddWithValue("@idCliente", id_cliente);
                    cmd.Parameters.AddWithValue("@idUsuario", id_usuario);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@pago", pago);

                    nuevoId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                return nuevoId;
            }
        }

    }
    
}
