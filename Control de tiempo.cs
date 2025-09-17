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
    public partial class Control_de_tiempo : Form
    {
        private Registro_de_usuarios registroDeUsuarios;

        public Control_de_tiempo(Registro_de_usuarios registro_De_Usuarios = null)
        {
            InitializeComponent();
            DatosColumna();
            this.registroDeUsuarios = registro_De_Usuarios ?? new Registro_de_usuarios(this);
        }

        private Dictionary<string, DateTime> tiemposFinalizacion = new Dictionary<string, DateTime>();


        private void pictureBox8_Click(object sender, EventArgs e)
        {
            //este boton va a cerrar y me mandara a el form Registro de usuario sin desechar este formulario para poder volver a el
            registroDeUsuarios.Show();
            this.Hide();

        }
        public Dictionary<string, bool> EstacionOcupada = new Dictionary<string, bool>();

        private void DatosColumna()
        {
            for (int i = 1; i <= 8; i++)
            {
                dataGridView2.Rows.Add(i.ToString());
                EstacionOcupada[i.ToString()] = false;  // Inicialmente todas las estaciones están desocupadas
            }
        }

        public void AddDataToDataGridView(string estacion, string inicio, string fin, string precio)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["Estacion"].Value.ToString().Equals(estacion))
                {
                    row.Cells["Inicio"].Value = inicio;
                    row.Cells["Fin"].Value = fin;
                    row.Cells["Precio"].Value = precio;
                    row.DefaultCellStyle.BackColor = Color.Red; // Ocupado

                    // Calcular y establecer el tiempo de finalización
                    if (DateTime.TryParse(fin, out DateTime tiempoFin))
                    {
                        tiemposFinalizacion[estacion] = tiempoFin;
                    }

                    return;
                }
            }
            MessageBox.Show($"Estación {estacion} no encontrada.");
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            List<string> estacionesParaLimpiar = new List<string>();

            foreach (var estacion in tiemposFinalizacion)
            {
                if (now >= estacion.Value)
                {
                    MessageBox.Show($"La estación {estacion.Key} se ha desocupado.");
                    estacionesParaLimpiar.Add(estacion.Key);
                }
            }

            // Limpia las estaciones que han terminado su tiempo asignado
            foreach (var estacion in estacionesParaLimpiar)
            {
                tiemposFinalizacion.Remove(estacion);
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    // Asegúrate de que la celda no es null antes de acceder a Value
                    if (row.Cells["Estacion"].Value != null && row.Cells["Estacion"].Value.ToString() == estacion)
                    {
                        // Código para limpiar o actualizar la fila
                        row.Cells["Inicio"].Value = "";
                        row.Cells["Fin"].Value = "";
                        row.Cells["Precio"].Value = "";
                        row.DefaultCellStyle.BackColor = Color.Green; // Marcar como disponible
                    }
                }
            }

        }

        private void Control_de_tiempo_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void Control_de_tiempo_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }
    }
}
