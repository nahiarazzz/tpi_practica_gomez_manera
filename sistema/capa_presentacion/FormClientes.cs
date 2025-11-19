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
using sistema.Entidades;

namespace sistema.capa_presentacion
{
    public partial class FormClientes : Form
    {
        NegocioCliente negocio = new NegocioCliente();
        public FormClientes()
        {
            InitializeComponent();
        }
        private void FormClientes_Load(object sender, EventArgs e)
        {
            DataGridView1.DataSource = negocio.MostrarClientes();
        }
        private void LimpiarCampos()
        {
            txtNombreA.Clear();
            txtDni.Clear();
            txtContacto.Clear();
            txtDireccion.Clear();
            txtEstado.Clear();
        }
        private void MostrarClientes()
        {
            DataGridView1.DataSource = negocio.MostrarClientes();
        }

 

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
               
                string nombre_ap = txtNombreA.Text;
                int dni = int.Parse(txtDni.Text);
                string contacto = txtContacto.Text;
                string direccion = txtDireccion.Text;
                int estado = int.Parse(txtEstado.Text);

                negocio.InsertarCliente(nombre_ap, dni, contacto, direccion, estado);

                MessageBox.Show("cliente guardado correctamente.");
                MostrarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el cliente: " + ex.Message);
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DataGridView1.SelectedRows.Count > 0)
                {
                    int id_cliente = Convert.ToInt32(DataGridView1.CurrentRow.Cells["id_cliente"].Value);
                    string nombre_ap = txtNombreA.Text;
                    int dni = int.Parse(txtDni.Text);
                    string contacto= txtContacto.Text;
                    string direccion = txtDireccion.Text;
                    int estado = int.Parse(txtEstado.Text);

                    bool editado = negocio.EditarCliente(id_cliente, nombre_ap, dni, contacto, direccion, estado);

                    if (editado)
                    {
                        MessageBox.Show("cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MostrarClientes();  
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
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < DataGridView1.Rows.Count)
            {
                DataGridViewRow fila = DataGridView1.Rows[e.RowIndex];
                txtNombreA.Text = DataGridView1.Rows[e.RowIndex].Cells["nombre_ap"].Value.ToString();
                txtDni.Text = DataGridView1.Rows[e.RowIndex].Cells["dni"].Value.ToString();
                txtContacto.Text = DataGridView1.Rows[e.RowIndex].Cells["contacto"].Value.ToString();
                txtDireccion.Text = DataGridView1.Rows[e.RowIndex].Cells["direccion"].Value.ToString();
                txtEstado.Text = DataGridView1.Rows[e.RowIndex].Cells["estado"].Value.ToString();
                DataGridView1.Rows[e.RowIndex].Selected = true;

            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (DataGridView1.SelectedRows.Count > 0)
            {
                int id_cliente = Convert.ToInt32(DataGridView1.SelectedRows[0].Cells["id_cliente"].Value);
                DialogResult confirmar = MessageBox.Show("¿Seguro que querés eliminar al cliente?",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmar == DialogResult.Yes)
                {
                    negocio.EliminarCliente(id_cliente);
                    MessageBox.Show("cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarClientes();
                }
            }
        }

        private void buscar(string texto) 
        { 
            if (DataGridView1.DataSource == null)
        return;

        DataView dv = ((DataTable)DataGridView1.DataSource).DefaultView;

        dv.RowFilter = "nombre_ap LIKE '%" + texto + "%' ";
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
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
       private void ventasToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
            Form ventas = new FormVentas();
            ventas.Show();
            this.Close();
        }


        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
        
            Form productos = new FormProductos();
            productos.Show();
            this.Close();
        }

        private void ticketToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form ticket = new FormTicket();
            ticket.Show();
        }





       
    }
}
