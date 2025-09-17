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
    public partial class Administracion : Form
    {
        public Administracion()
        {
            InitializeComponent();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            //regresar al formulario anterior
            new Form2().Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //este boton me llevara al formulario Actualizar_inventario
            Actualizar_inventario actualizar = new Actualizar_inventario();
            actualizar.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //este boton me llevara al formulario Horarios_empleados
            Horarios_Empleados horarios = new Horarios_Empleados();
            horarios.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Este boton me llevara al formulario Crear_Informe
            Crear_Informe informe = new Crear_Informe();
            informe.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Este boton me mandara al formulario Contacto
            Contacto contacto = new Contacto();
            contacto.Show();
            this.Hide();

        }
    }
}
