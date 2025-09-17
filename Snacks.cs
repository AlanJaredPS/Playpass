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
using System.Data.OleDb;
using Microsoft.Office.Interop.Excel;



namespace Playpass
{

    public partial class Snacks : Form
    {

        SqlConnection con = new SqlConnection("Data Source=HP-ALAN\\SQLEXPRESS;Initial Catalog=Biblioteka;Integrated Security=True;TrustServerCertificate=True");
       
        public Snacks()
        {
            InitializeComponent();
            ActualizarPreciosProductos();
            AsignarEventos();
        }



        private void pictureBox9_Click(object sender, EventArgs e)
        {
            this.Close();

            // Mostrar el formulario principal (o cualquier otro formulario que quieras mostrar)
            Form2 formCentrodeControl = new Form2();
            formCentrodeControl.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Inventario().Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }



        private Dictionary<string, Tuple<string, decimal>> preciosProductos = new Dictionary<string, Tuple<string, decimal>>();

        private void ActualizarPreciosProductos()
        {
            string sql = "SELECT idProducto, Nombre, PrecioUnitario FROM PRODUCTO";
            SqlCommand cmd = new SqlCommand(sql, con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            preciosProductos.Clear();

            while (reader.Read())
            {
                string idProducto = reader["idProducto"].ToString();
                string Nombre = reader["Nombre"].ToString();
                decimal precioUnitario = decimal.Parse(reader["PrecioUnitario"].ToString());

                preciosProductos[idProducto] = new Tuple<string, decimal>(Nombre, precioUnitario);
            }

            con.Close();
        }

        private void AsignarEventos()
        {
            pictureBox2.Click += (sender, e) => AgregarProducto("1", 1); // Asume que la cantidad es 1
            pictureBox10.Click += (sender, e) => AgregarProducto("2", 1);
            pictureBox3.Click += (sender, e) => AgregarProducto("3", 1);
            pictureBox4.Click += (sender, e) => AgregarProducto("4", 1);
            pictureBox1.Click += (sender, e) => AgregarProducto("5", 1);
            pictureBox5.Click += (sender, e) => AgregarProducto("7", 1);
            pictureBox6.Click += (sender, e) => AgregarProducto("12", 1);

        }

        private void AgregarProducto(string idproducto, int cantidad)
        {
            if (preciosProductos.ContainsKey(idproducto))
            {
                string nombreProducto = preciosProductos[idproducto].Item1;
                decimal precioUnitario = preciosProductos[idproducto].Item2;

                listBox1.Items.Add($"{nombreProducto} - ${precioUnitario} - {cantidad}");

                decimal total = 0;
                foreach (var item in listBox1.Items)
                {
                    string[] productoAgregado = item.ToString().Split('-');
                    total += decimal.Parse(productoAgregado[1].Replace("$", "")) * int.Parse(productoAgregado[2]);
                }

                labelTotal.Text = $"${total}";
            }
        }

        private void PagarOrden_Click(object sender, EventArgs e)
        {
            using (FormTecladoNumerico formTecladoNumerico = new FormTecladoNumerico())
            {
                formTecladoNumerico.ShowDialog();

                if (formTecladoNumerico.DialogResult == DialogResult.OK)
                {
                    decimal montoPagado = formTecladoNumerico.MontoPagado;
                    decimal total = decimal.Parse(labelTotal.Text.Replace("$", ""));

                    decimal cambio = montoPagado - total;

                    MessageBox.Show($"Cambio: ${cambio}");

                    foreach (var item in listBox1.Items)
                    {
                        string[] productoAgregado = item.ToString().Split('-');
                        string idProducto = productoAgregado[0];
                        int cantidad = int.Parse(productoAgregado[2]);

                        ActualizarInventario(idProducto, cantidad);
                    }
                }
            }

            GenerarDocumento();

            listBox1.Items.Clear();
            labelTotal.Text = "$0";
        }
        //metodo para generar un documento en excel con los datos de la venta
        //cada que se realice una venta se agregara un nuevo registro en el documento
        //este documento se podra observar en el formulario de Ventas
        private void GenerarDocumento()
        {
            try
            {
                string filePath = @"C:\Users\Jorge\Desktop\Universidad 6to semestre\Ingenieria de software\ventas.xlsx"; // Asegúrate de reemplazar esto con la ruta correcta de tu archivo

                Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel.Workbook workbook;
                Microsoft.Office.Interop.Excel.Worksheet sheet;

                if (System.IO.File.Exists(filePath))
                {
                    // Si el archivo existe, abrirlo
                    workbook = excel.Workbooks.Open(filePath);
                }
                else
                {
                    // Si el archivo no existe, crear uno nuevo
                    workbook = excel.Workbooks.Add(Type.Missing);
                }

                sheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets[1];

                int fila = sheet.Cells[sheet.Rows.Count, 1].End(Microsoft.Office.Interop.Excel.XlDirection.xlUp).Row + 1; // Encuentra la última fila con datos

                foreach (var item in listBox1.Items)
                {
                    string[] productoAgregado = item.ToString().Split('-');
                    sheet.Cells[fila, 1] = DateTime.Now.ToString("yyyy-MM-dd");
                    sheet.Cells[fila, 2] = productoAgregado[0];
                    sheet.Cells[fila, 3] = productoAgregado[1];
                    sheet.Cells[fila, 4] = productoAgregado[2];
                    fila++;
                }

                workbook.SaveAs(filePath); // Guardar el libro de trabajo, ya sea el existente o el nuevo
                workbook.Close(); // Cerrar el libro de trabajo
                excel.Quit(); // Salir de la aplicación de Excel
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ActualizarInventario(string idProducto, int cantidad)
        {
            string sql = $"UPDATE INVENTARIO SET CantidadDisponible = CantidadDisponible - {cantidad}, UltimaActualizacion = GETDATE() WHERE idProducto = {idProducto}";

            SqlCommand cmd = new SqlCommand(sql, con);
            con.Open();

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al ejecutar la consulta SQL: " + ex.Message);
            }

            con.Close();
        }

        private void LimpiarOrden_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void BorrarProducto_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);

                decimal total = 0;
                foreach (var item in listBox1.Items)
                {
                    string[] productoAgregado = item.ToString().Split('-');
                    total += decimal.Parse(productoAgregado[1].Replace("$", "")) * int.Parse(productoAgregado[2]);
                }

                labelTotal.Text = $"${total}";
            }

        }

    }
}


