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
using System.Globalization;
using Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;

namespace Playpass
{
    public partial class Registro_de_usuarios : Form
    {
        SqlConnection con = new SqlConnection("Data Source=HP-ALAN\\SQLEXPRESS;Initial Catalog=Biblioteka;Integrated Security=True;TrustServerCertificate=True");

        private Control_de_tiempo controlDeTiempo;

        // Constructor que acepta la referencia a Control_de_tiempo
        public Registro_de_usuarios(Control_de_tiempo control_De_Tiempo = null)
        {
            InitializeComponent();
            this.controlDeTiempo = control_De_Tiempo ?? new Control_de_tiempo(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            controlDeTiempo.Show(); // Mostrar la instancia existente en lugar de crear una nueva
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            //me regresa al Form2 y cierra el actual
            Form2 formCentrodeControl = new Form2();
            formCentrodeControl.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string estacionSeleccionada = textBox12.Text; // Asumiendo que textBox12 contiene el número de estación

            // Verificar si la estación está ocupada
            if (controlDeTiempo.EstacionOcupada.ContainsKey(estacionSeleccionada) && controlDeTiempo.EstacionOcupada[estacionSeleccionada])
            {
                MessageBox.Show("La estación seleccionada está actualmente ocupada. Por favor, elija otra estación.");
                return;
            }
            // Este método guardará los datos del Cliente ingresados en los TextBox en la tabla CLIENTE
            try
            {
                con.Open();
                string query = "INSERT INTO CLIENTE (idCliente, NombreCliente, ApellidoP_Cliente, ApellidoM_Cliente) VALUES (@idCliente, @NombreCliente, @ApellidoP_Cliente, @ApellidoM_Cliente)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@idCliente", textBox8.Text);
                    cmd.Parameters.AddWithValue("@NombreCliente", textBox5.Text);
                    cmd.Parameters.AddWithValue("@ApellidoP_Cliente", textBox6.Text);
                    cmd.Parameters.AddWithValue("@ApellidoM_Cliente", textBox7.Text);

                    cmd.ExecuteNonQuery(); // Ejecutar el comando
                    MessageBox.Show("Cliente Registrado");
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el cliente: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close(); // Asegurar que la conexión se cierre si ocurre una excepción
                }
            }

            // Calcular y mostrar el precio, luego enviar los datos al DataGridView
            CalcularYMostrarPrecio();
            GenerarDocumentoExcel();
        }

        private void CalcularYMostrarPrecio()
        {
            DateTime inicio, fin;
            if (DateTime.TryParseExact(textBox9.Text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out inicio) &&
                DateTime.TryParseExact(textBox10.Text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out fin))
            {
                if (fin < inicio)
                {
                    fin = fin.AddDays(1); // Ajusta por si el fin es al día siguiente
                }

                TimeSpan duracion = fin - inicio;
                double tarifaPorHora = 40.0;
                double horas = duracion.TotalHours;
                double costo = horas * tarifaPorHora;

                label12.Text = $"${costo:0.00}";

                // Envía los datos al formulario Control de tiempo
                controlDeTiempo.AddDataToDataGridView(textBox12.Text, textBox9.Text, textBox10.Text, label12.Text);
            }
            else
            {
                MessageBox.Show("Por favor, ingrese la hora en formato HH:mm.");
            }
        }

        private void GenerarDocumentoExcel() 
        {
            Microsoft.Office.Interop.Excel.Application excel = null;
            Workbook workbook = null;
            Worksheet worksheet = null;

            try
            {
                string filePath = @"C:\Users\Jorge\Desktop\Universidad 6to semestre\Ingenieria de software\venta_de_consolas.xlsx"; // Reemplaza con la ruta de tu archivo

                excel = new Microsoft.Office.Interop.Excel.Application();
                if (System.IO.File.Exists(filePath))
                {
                    // Si el archivo existe, abrirlo
                    workbook = excel.Workbooks.Open(filePath);
                }
                else
                {
                    // Si el archivo no existe, crear uno nuevo
                    workbook = excel.Workbooks.Add(Type.Missing);
                    worksheet = (Worksheet)workbook.Sheets[1];
                    worksheet.Cells[1, 1] = "Fecha";
                    worksheet.Cells[1, 2] = "Estación";
                    worksheet.Cells[1, 3] = "Costo";
                }
                worksheet = (Worksheet)workbook.Sheets[1];

                // Encontrar la última fila con datos
                int fila = worksheet.Cells[worksheet.Rows.Count, 1].End(XlDirection.xlUp).Row + 1;

                // Añadir datos
                worksheet.Cells[fila, 1] =  DateTime.Now.ToString("yyyy-MM-dd");
                worksheet.Cells[fila, 2] =  textBox12.Text;
                worksheet.Cells[fila, 3] =  label12.Text;

                // Guardar y cerrar el archivo
                workbook.SaveAs(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Limpiar recursos
                if (workbook != null)
                {
                    workbook.Close();
                    Marshal.ReleaseComObject(workbook);
                }
                if (excel != null)
                {
                    excel.Quit();
                    Marshal.ReleaseComObject(excel);
                }
            }
        }
    }
}
