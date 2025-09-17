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
    public partial class Inventario : Form
    {
        SqlConnection con = new SqlConnection("Data Source=HP-ALAN\\SQLEXPRESS;Initial Catalog=Biblioteka;Integrated Security=True;TrustServerCertificate=True");

        public Inventario()
        {
            InitializeComponent();
        }

        private void Inventario_Load_1(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            // Verificar si la conexión está abierta y cerrarla si es necesario antes de abrir una nueva
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            string query = "SELECT * FROM INVENTARIO";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView1.AutoResizeColumns();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Este botón lo que hará será regresar al form anterior y cerrar este
            this.Close();
            Snacks formSnacks = new Snacks();
            formSnacks.Show();
        }

        // Limpieza de recursos
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (con != null && con.State == ConnectionState.Open)
            {
                con.Close(); // Asegurarse de cerrar la conexión al cerrar el formulario
            }
        }
    }
}