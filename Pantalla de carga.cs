using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace Playpass
{
    public partial class pantalla_de_carga : Form
    {
        SqlConnection con = new SqlConnection("Data Source=HP-ALAN\\SQLEXPRESS;Initial Catalog=Biblioteka;Integrated Security=True;TrustServerCertificate=True");
        public pantalla_de_carga()
        {
            InitializeComponent();
        }
       

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1) this.Opacity += 0.05;
            progressBar1.Value += 1;
            if (progressBar1.Value == 100)
            {
                timer1.Stop();
                this.Hide();
                f2.Show();
                timer2.Start();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            this.Opacity -= 0.01;
            if (this.Opacity == 0)
            {
                timer2.Stop();
                this.Close();
            }
        }

        private void pantalla_de_carga_Load(object sender, EventArgs e)
        {
            //El labelUsuario.Text debe ser igual al nombreEmpleado de la tabla Empleado de la base de datos Biblioteka
            //En base al idEmpleado que se ingrese en el Form1
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select nombreEmpleado from Empleado where idEmpleado = '" + Form1.Instance.UsuarioText + "'";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                labelUsuario.Text = dr["nombreEmpleado"].ToString();
            }
            con.Close();

            
            this.Opacity = 0.0;
            progressBar1.Value = 0;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            timer1.Start();
        }

        private Form2 f2;
        public pantalla_de_carga(Form owner , Form2 f2)
        {
            InitializeComponent();
            this.Owner = owner;
            this.f2 = f2;
        }
    }
}
