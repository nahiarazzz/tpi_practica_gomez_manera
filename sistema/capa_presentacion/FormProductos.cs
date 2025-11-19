using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using sistema.capa_negocio;
using sistema.capa_datos;


namespace sistema.capa_presentacion
{
    public partial class FormProductos : Form
    {
        NegocioProductos negocio = new NegocioProductos();
        NegocioCategoria categoria= new NegocioCategoria();
        public FormProductos()
        {
            InitializeComponent();
        }

        private void FormProductos_Load(object sender, EventArgs e)
        {
            CargarCategorias(); 
            DataGridView1.DataSource = negocio.MostrarProductos();
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < DataGridView1.Rows.Count)
            {
                DataGridViewRow fila = DataGridView1.Rows[e.RowIndex];
                txtCodigo.Text = DataGridView1.Rows[e.RowIndex].Cells["cod_producto"].Value.ToString();
                txtNombre.Text = DataGridView1.Rows[e.RowIndex].Cells["nombre"].Value.ToString();
                txtDescripcion.Text = DataGridView1.Rows[e.RowIndex].Cells["descripcion"].Value.ToString();
                txtPrecio.Text = DataGridView1.Rows[e.RowIndex].Cells["precio_unitario"].Value.ToString();
                //txtCategoria.Text = DataGridView1.Rows[e.RowIndex].Cells["id_categoria"].Value.ToString();
                txtStock.Text = DataGridView1.Rows[e.RowIndex].Cells["stock_actual"].Value.ToString();
                txtStockMin.Text = DataGridView1.Rows[e.RowIndex].Cells["stock_min"].Value.ToString();
                txtEstado.Text = DataGridView1.Rows[e.RowIndex].Cells["estado"].Value.ToString();
                cmbCategoria.SelectedValue = fila.Cells["id_categoria"].Value;
                DataGridView1.Rows[e.RowIndex].Selected = true;
                
            }

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int cod = int.Parse(txtCodigo.Text);
                string nombre = txtNombre.Text;
                string descripcion = txtDescripcion.Text;
                decimal precio = decimal.Parse(txtPrecio.Text);
               // int categoria = int.Parse(txtCategoria.Text);
                int stock = int.Parse(txtStock.Text);
                int stockMin = int.Parse(txtStockMin.Text);
                int estado = int.Parse(txtEstado.Text);
                int id_categoria = Convert.ToInt32(cmbCategoria.SelectedValue);
                //negocio.InsertarProducto(cod, nombre, descripcion, precio,categoria, id_categoria, stock, stockMin, estado);
                negocio.InsertarProducto(cod, nombre, descripcion, precio, id_categoria, stock, stockMin, estado);

                MessageBox.Show("Producto guardado correctamente.");
                MostrarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el producto: " + ex.Message);
            }
        }


        private void LimpiarCampos()
        {

            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtStockMin.Clear();
            cmbCategoria.SelectedIndex = -1;
            txtEstado.Clear();
        }
        private void MostrarProductos()
        {
            DataGridView1.DataSource = negocio.MostrarProductos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DataGridView1.SelectedRows.Count > 0)
                {

                    int id = Convert.ToInt32(DataGridView1.CurrentRow.Cells["id_producto"].Value);

                    // Leemos los valores desde los TextBox
                    int codigo = int.Parse(txtCodigo.Text);
                    string nombre = txtNombre.Text;
                    string descripcion = txtDescripcion.Text;
                    decimal precio = Convert.ToDecimal(txtPrecio.Text);
                    int id_categoria = Convert.ToInt32(cmbCategoria.SelectedValue);
                    int stock = Convert.ToInt32(txtStock.Text);
                    int stockMin = Convert.ToInt32(txtStockMin.Text);
                    int estado = int.Parse(txtEstado.Text);

                    bool editado = negocio.EditarProducto(id, codigo, nombre, descripcion, precio, id_categoria, stock, stockMin, estado);

                    if (editado)
                    {
                        MessageBox.Show("Producto editado correctamente.", "modificado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MostrarProductos(); 
                        LimpiarCampos();  
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Seleccioná un producto para editar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex){
            
                MessageBox.Show("Error al editar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (DataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(DataGridView1.SelectedRows[0].Cells["id_producto"].Value);

                DialogResult confirmar = MessageBox.Show("Eliminar producto?",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmar == DialogResult.Yes)
                {
                    negocio.EliminarProducto(id);
                    MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarProductos();
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void ventasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
            Form ventas = new FormVentas();
            ventas.Show();
        }

        private void ticketToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form ticket = new FormTicket();
            ticket.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
            Form clientes = new FormClientes();
            clientes.Show();

        }
        private void buscar(string texto)
        {
            if (DataGridView1.DataSource == null)
                return;

            DataView dv = ((DataTable)DataGridView1.DataSource).DefaultView;

            dv.RowFilter = "nombre LIKE '%" + texto + "%' ";
        }


        private void txtBuscar_TextChanged_1(object sender, EventArgs e)
        {
            buscar(txtBuscar.Text);
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show("¿Esta seguro que desea salir?",
        "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (salir == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormHome home = new FormHome();
            home.Show();
            this.Close();
        }
        private void CargarCategorias()
        {
            DataTable tabla = categoria.MostrarCategoria();
            cmbCategoria.DataSource = tabla;
            cmbCategoria.DisplayMember = "nombre";
            cmbCategoria.ValueMember
                = "id_categoria";
            cmbCategoria.SelectedIndex = -1;
        }



    }
}
