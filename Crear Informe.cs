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
    public partial class Crear_Informe : Form
    {
        public Crear_Informe()
        {
            InitializeComponent();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            //Regresar al form Administracion
            Administracion administracion = new Administracion();
            administracion.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Crear una aplicación de Excel.
            var excelApp = new Microsoft.Office.Interop.Excel.Application();
            if (excelApp == null)
            {
                MessageBox.Show("Excel no está instalado!");
                return;
            }

            // Agregar un nuevo libro de Excel.
            var workbook = excelApp.Workbooks.Add(Type.Missing);
            var worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;

            // Configuración de las cabeceras de las columnas.
            worksheet.Cells[1, 1] = "Nombre";
            worksheet.Cells[1, 2] = "Apellido Paterno";
            worksheet.Cells[1, 3] = "Apellido Materno";
            worksheet.Cells[1, 4] = "Fecha";
            worksheet.Cells[1, 5] = "Ingresos Consolas";
            worksheet.Cells[1, 6] = "Ingresos Snacks";
            worksheet.Cells[1, 7] = "Empleado de la semana";
            worksheet.Cells[1, 8] = "Juego de la semana";

            // Añadir los datos de los TextBox en la segunda fila.
            worksheet.Cells[2, 1] = textBox5.Text;
            worksheet.Cells[2, 2] = textBox6.Text;
            worksheet.Cells[2, 3] = textBox7.Text;
            worksheet.Cells[2, 4] = textBox9.Text;
            worksheet.Cells[2, 5] = textBox12.Text;
            worksheet.Cells[2, 6] = textBox14.Text;
            worksheet.Cells[2, 7] = textBox15.Text;
            worksheet.Cells[2, 8] = textBox16.Text;

            // Obtener el título para el nombre del archivo.
            string titulo = textBox8.Text;
            if (string.IsNullOrEmpty(titulo))
            {
                titulo = "Informe";
            }

            // Guardar el libro y cerrar.
            string filePath = $@"C:\Users\Jorge\Desktop\Universidad 6to semestre\Ingenieria de software\{titulo}.xlsx";
            workbook.SaveAs(filePath);
            workbook.Close(false);
            excelApp.Quit();

            // Liberar recursos.
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

            // Confirmación al usuario.
            MessageBox.Show($"Informe guardado como {titulo}.xlsx en C:\\Users\\Jorge\\Desktop\\Universidad 6to semestre\\Ingenieria de software\\");
        }
    }
}
