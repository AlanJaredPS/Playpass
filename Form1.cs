using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System .Data.SqlClient;
using System.Data;

namespace Playpass
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=HP-ALAN\\SQLEXPRESS;Initial Catalog=Biblioteka;Integrated Security=True;TrustServerCertificate=True");

        public static Form1 Instance { get; private set;}
        public Form1()
        {
            InitializeComponent();
            Instance = this;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textUsuario_TextChanged(object sender, EventArgs e)
        {
            if (textUsuario.Text == "ID_Empleado") {
                textUsuario.Text = "ID_Empleado";
                textUsuario.ForeColor = System.Drawing.SystemColors.WindowText;
            }
        }
        private void TextBox1_Leave(object sender, EventArgs e)
        {
            // Cuando el TextBox pierde el foco, establece el texto de marcador de posición si no se ha ingresado ningún valor
            if (string.IsNullOrWhiteSpace(textUsuario.Text))
            {
                SetPlaceholderText();
            }
        }

        private void SetPlaceholderText()
        {
            textUsuario.Text = "ID empleado";
            textUsuario.ForeColor = System.Drawing.SystemColors.GrayText; // Cambia el color del texto a gris
        }

        private void textContraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //En esta parte se hace la conexion a la base de datos para utilizar idEmpleado y password de la tabla Empleado
            //cuando se ingresan los datos correctos se abre el formulario siguiente que es el Form2
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Empleado where idEmpleado = '" + textUsuario.Text + "' and password = '" + textContraseña.Text + "'";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count == 1)
            {
                //antes de entrar al form2 mostrar brevemente el formulario de Pantalla de carga
                //y esperar a que termine para mostrar el form2
                Form2 f2 = new Form2();
                pantalla_de_carga pc = new pantalla_de_carga(this, f2);
                pc.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
            con.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textUsuario_Enter(object sender, EventArgs e)
        {
            if (textUsuario.Text == "Id Empleado") {
                textUsuario.Text = "";
            }
        }

        private void textUsuario_Leave(object sender, EventArgs e)
        {
            if (textUsuario.Text == "") {
                textUsuario.Text = "Id Empleado";
            }
        }

        private void textContraseña_Enter(object sender, EventArgs e)
        {
            if (textContraseña.Text == "Contraseña")
            {
                textContraseña.Text = "";
                textContraseña.UseSystemPasswordChar = true;
            }
        }

        private void textContraseña_Leave(object sender, EventArgs e)
        {
            if (textContraseña.Text == "") {
                textContraseña.Text = "Contraseña";
                textContraseña.UseSystemPasswordChar = false;
            }
        }
        public string UsuarioText
        {
            get { return textUsuario.Text; }
        }
        public string AdminText
        {
            get { return textUsuario.Text; }
        }
    }
}
