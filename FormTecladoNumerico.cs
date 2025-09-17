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
    public partial class FormTecladoNumerico : Form
    {
        public FormTecladoNumerico()
        {
            InitializeComponent();
        }
        //Diseñar un teclado numérico para ingresar el dinero con el que se pagará y el cambio que se dará
        //
        public decimal MontoPagado { get; private set; }

        //evitar que el label se mueva al cambiar el valor
        private void label21_Click(object sender, EventArgs e)
        {
            //evitar que el label se mueva al cambiar el valor



        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //Cada que presione un boton se irá sumando el valor de la etiqueta
            MontoPagado = MontoPagado * 10 + 1;            

            //Cada que se presione un boton se ira sumando al label
             label21.Text = MontoPagado.ToString();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10 + 2;
            label21.Text = MontoPagado.ToString();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10 + 3;
            label21.Text = MontoPagado.ToString();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10 + 4;
            label21.Text = MontoPagado.ToString();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10 + 5;
            label21.Text = MontoPagado.ToString();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10 + 6;
            label21.Text = MontoPagado.ToString();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10 + 7;
            label21.Text = MontoPagado.ToString();
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10 + 8;
            label21.Text = MontoPagado.ToString();
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10 + 9;
            label21.Text = MontoPagado.ToString();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            MontoPagado = MontoPagado * 10;
            label21.Text = MontoPagado.ToString();
        }

        private void buttonC_Click_1(object sender, EventArgs e)
        {
            MontoPagado = 0;
            label21.Text = MontoPagado.ToString();
        }

        private void FormTecladoNumerico_Load_1(object sender, EventArgs e)
        {
            MontoPagado = 0;
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
