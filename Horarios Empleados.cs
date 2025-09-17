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
    public partial class Horarios_Empleados : Form
    {
        public Horarios_Empleados()
        {
            InitializeComponent();
        }

        private void Horarios_Empleados_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'bibliotekaDataSet.HORARIO' Puede moverla o quitarla según sea necesario.
            this.hORARIOTableAdapter.Fill(this.bibliotekaDataSet.HORARIO);

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            //Este boton me va a regresar al formulario Administracion
            Administracion administracion = new Administracion();
            administracion.Show();
            this.Hide();
        }

        private void btnDescargar_Click(object sender, EventArgs e)
        {
            GuardarCambios();  // Llama a este método para guardar los cambios en la base de datos
            ExportarAExcel();  // Llama a este método para exportar los datos a Excel
        }

        private void GuardarCambios()
        {
            try
            {
                this.Validate();
                this.hORARIOBindingSource.EndEdit();
                this.hORARIOTableAdapter.Update(this.bibliotekaDataSet.HORARIO);
                MessageBox.Show("Horarios actualizados con éxito.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los cambios: " + ex.Message);
            }
        }

        private void ExportarAExcel()
        {
            var excelApp = new Microsoft.Office.Interop.Excel.Application();
            var workbook = excelApp.Workbooks.Add(Type.Missing);
            var worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;

            // Añade las cabeceras
            for (int i = 1; i < dataGridView1.Columns.Count + 1; i++)
            {
                worksheet.Cells[1, i] = dataGridView1.Columns[i - 1].HeaderText;
            }

            // Añade las filas
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    worksheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                }
            }

            // Guarda el Excel
            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                workbook.SaveAs(saveFileDialog.FileName);
                excelApp.Quit();
                MessageBox.Show("Horarios exportados a Excel con éxito.");
            }
            else
            {
                excelApp.Quit();
            }
        }
    }
}
