using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace sistema.capa_datos
{
    class DatosClientes
    {
        public DataTable MostrarClientes()
        {
            DataTable tabla = new DataTable();

            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM cliente";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(tabla);
            }

            
            return tabla;
        }
        public void InsertarCliente(string nombre_ap, int dni, string contacto, string direccion, int estado)
        {//nombre_ap varchar(100) dni bigint contacto varchar(50) direccion varchar(60) estado int fecha_registro timestamp
            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
                string sql = "INSERT INTO cliente (nombre_ap,dni,contacto, direccion,estado, fecha_registro) " +
                             "VALUES (@nombreA, @dni, @contacto, @direccion, @estado, NOW())";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@nombreA", nombre_ap);
                cmd.Parameters.AddWithValue("@dni", dni);
                cmd.Parameters.AddWithValue("@contacto", contacto);
                cmd.Parameters.AddWithValue("@direccion",direccion);
                cmd.Parameters.AddWithValue("@estado", estado);

                cmd.ExecuteNonQuery();
            }
        }
        public void EliminarCliente(int id_cliente)
        {
            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
                string sql = "delete from cliente where id_cliente=@id_cliente";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@id_cliente", id_cliente);

                cmd.ExecuteNonQuery();
            }
        }
        public bool EditarCliente(int id_cliente, string nombre_ap, int dni, string contacto, string direccion, int estado)
        {
            try
            {
                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string query = "UPDATE cliente SET nombre_ap=@nombre_ap, dni=@dni, contacto=@contacto, direccion=@direccion, estado=@estado WHERE id_cliente=@id_cliente";

                    MySqlCommand cmd = new MySqlCommand(query, conexion);

                    cmd.Parameters.AddWithValue("@nombre_ap", nombre_ap);
                    cmd.Parameters.AddWithValue("@dni", dni);
                    cmd.Parameters.AddWithValue("@contacto", contacto);
                    cmd.Parameters.AddWithValue("@direccion", direccion);
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@id_cliente", id_cliente);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar cliente: " + ex.Message);
            }
        }

 
    }
}
