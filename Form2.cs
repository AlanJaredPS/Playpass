using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Playpass
{
    public partial class Form2 : Form
    {
        private string usuario;
        public Form2()
        {
            InitializeComponent();
            this.usuario = usuario;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Mostrar el formulario de registro de usuarios
            new Registro_de_usuarios().Show();
            this.Hide();

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            this.Close();

            // Mostrar el formulario principal (o cualquier otro formulario que quieras mostrar)
            Form1 formPrincipal = new Form1();
            formPrincipal.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            //Mostrar el formulario snacks
            new Snacks().Show();
            this.Hide();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            string usuario = Form1.Instance.AdminText;

            if ( usuario == "1") // Verificar si el usuario es administrador
            {
                // Abrir el siguiente formulario solo si es administrador
                new Administracion().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("No tienes permisos de Gerente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            
    }
}

