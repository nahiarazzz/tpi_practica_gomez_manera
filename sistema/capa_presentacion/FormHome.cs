using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sistema.capa_presentacion
{
    public partial class FormHome : Form
    {
        public FormHome()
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

        private void button1_Click(object sender, EventArgs e)
        {
            FormProductos productos = new FormProductos();
            productos.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormClientes clientes = new FormClientes();
            clientes.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormVentas ventas = new FormVentas();
            ventas.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormTicket ticket = new FormTicket();
            ticket.Show();


        }

        private void FormHome_Load(object sender, EventArgs e)
        {

        }
    }
}
