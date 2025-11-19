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
    public partial class FormVentas : Form
    {
        NegocioVentas negocioventas = new NegocioVentas();
        DatosVentas datos = new DatosVentas();

        public FormVentas()

        {
            InitializeComponent();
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


        private void ticketToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form ticket = new FormTicket();
            ticket.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormClientes clientes = new FormClientes();
            clientes.Show();
            this.Close();
        }

        private void productosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormProductos productos = new FormProductos();
            productos.Show();
            this.Close();
        }

        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            FormHome home = new FormHome();
            home.Show();
            this.Close();
        }

        private void FormVentas_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void txtDni_TextChanged(object sender, EventArgs e)
        {


            long dni = Convert.ToInt64(txtDni.Text);
            int id_cliente = datos.BuscarClienteDni(dni);

  
        }

        private void CrearTicket_Click(object sender, EventArgs e)
        {
            long dni = Convert.ToInt64(txtDni.Text);
            int id_cliente = datos.BuscarClienteDni(dni);
            int id_usuario = 1;
            decimal total = 0;
            int nuevoId = datos.CrearTicket(id_cliente, id_usuario, total, "Efectivo");

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }


    }
}
