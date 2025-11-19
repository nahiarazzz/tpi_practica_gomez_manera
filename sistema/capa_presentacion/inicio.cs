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

namespace sistema.capa_presentacion
{
    public partial class inicio : Form

    {
        NegocioUsuario negocio = new NegocioUsuario();
        public inicio()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void inicio_Load(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contraseña = txtContraseña.Text.Trim();
            bool ingresar = negocio.InicioSesion(usuario, contraseña);
            if (ingresar)
            {
                FormHome home = new FormHome();
                home.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Error al ingresar","Error");
            }

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
