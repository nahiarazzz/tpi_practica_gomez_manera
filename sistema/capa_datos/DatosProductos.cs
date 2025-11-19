using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace sistema.capa_datos
{
    public class DatosProductos
        {
            public DataTable MostrarProductos()
            {
                DataTable tabla = new DataTable();

                using (MySqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string query = "SELECT * FROM producto";
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(tabla);
                }

                return tabla;
            }
        public void InsertarProducto(int cod, string nombre, string descripcion, decimal precio, int id_categoria, int stockActual, int stockMin, int estado)
        {
            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
                string sql = "INSERT INTO producto (cod_producto, nombre, descripcion, precio_unitario, id_categoria, stock_actual, stock_min, estado, fecha_registro) " +
                             "VALUES (@cod, @nombre, @desc, @precio, @cat, @stockA, @stockM, @estado, NOW())";

                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@cod", cod);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@desc", descripcion);
                cmd.Parameters.AddWithValue("@precio", precio);
                cmd.Parameters.AddWithValue("@cat", id_categoria);
                cmd.Parameters.AddWithValue("@stockA", stockActual);
                cmd.Parameters.AddWithValue("@stockM", stockMin);
                cmd.Parameters.AddWithValue("@estado", estado);

                cmd.ExecuteNonQuery();
            }
        }

        
       public bool EditarProducto(int id, int cod, string nombre, string descripcion, decimal precio, int id_categoria, int stockActual, int stockMin, int estado)
                {
                    try
                    {
                        using (MySqlConnection conexion = Conexion.ObtenerConexion())
                        {
                            string query = "UPDATE producto SET cod_producto=@cod, nombre=@nombre, descripcion=@descripcion, precio_unitario=@precio, id_categoria=@cat, stock_actual=@stockA, stock_min=@stockM, estado=@estado WHERE id_producto=@id";

                            MySqlCommand cmd = new MySqlCommand(query, conexion);

                            cmd.Parameters.AddWithValue("@cod", cod);
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            cmd.Parameters.AddWithValue("@descripcion", descripcion);
                            cmd.Parameters.AddWithValue("@precio", precio);
                            cmd.Parameters.AddWithValue("@cat", id_categoria);
                            cmd.Parameters.AddWithValue("@stockA", stockActual);
                            cmd.Parameters.AddWithValue("@stockM", stockMin);
                            cmd.Parameters.AddWithValue("@estado", estado);
                            cmd.Parameters.AddWithValue("@id", id);

                            int filasAfectadas = cmd.ExecuteNonQuery();
                            return filasAfectadas > 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Error al editar producto: " + ex.Message);
                    }
                }
            
      

        public void EliminarProducto(int id)
        {
            using (MySqlConnection conexion = Conexion.ObtenerConexion())
            {
                string sql = "DELETE FROM producto WHERE id_producto=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@id", id);
       
                cmd.ExecuteNonQuery();
             
            }
        }

        }
}
