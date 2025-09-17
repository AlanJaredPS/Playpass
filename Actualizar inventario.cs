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
    public partial class Actualizar_inventario : Form
    {
        SqlConnection con = new SqlConnection("Data Source=HP-ALAN\\SQLEXPRESS;Initial Catalog=Biblioteka;Integrated Security=True;TrustServerCertificate=True");

        public Actualizar_inventario()
        {
            InitializeComponent();
            LlenarColumnaProducto();
        }

        private void LlenarColumnaProducto()
        {
            // Mapeo de productos a sus IDs
            Dictionary<string, int> productoIds = new Dictionary<string, int>
        {
            { "CocaCola", 7 },
            { "Agua", 12 },
            { "Papas F", 1 },
            { "Salchipulpos", 4 },
            { "Hamburguesa", 5 },
            { "Nachos", 3 },
            { "Hotdogs", 2 }  // Asumiendo que el ID del producto Hotdogs es 3
        };

            try
            {
                con.Open();
                foreach (var item in productoIds)
                {
                    string query = $"SELECT CantidadDisponible FROM INVENTARIO WHERE idProducto = {item.Value}";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string cantidadDisponible = reader["CantidadDisponible"].ToString();

                        dataGridView1.Rows.Add(
                            item.Key,
                            cantidadDisponible, // Usando CantidadDisponible para Cantidad_Total
                            cantidadDisponible, // Usando CantidadDisponible para Cantidad_Disponible
                            "", // Columna Altas
                            ""  // Columna Bajas
                        );
                    }
                    reader.Close(); // Importante cerrar el reader después de cada iteración
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos del inventario: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Este botón lo que hará será regresar al form anterior y cerrar este
            Administracion admin = new Administracion();
            admin.Show();
            this.Hide();
        }

        private void GuardarDatos_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow) // Asegúrate de no incluir la fila de nueva adición
                    {
                        string producto = row.Cells["Producto"].Value.ToString();
                        int idProducto = GetProductId(producto);

                        int altas, bajas;

                        if (!int.TryParse(row.Cells["Altas"].Value?.ToString(), out altas))
                        {
                            altas = 0; // Si el valor no se puede convertir a int, se usa 0
                        }

                        if (!int.TryParse(row.Cells["Bajas"].Value?.ToString(), out bajas))
                        {
                            bajas = 0; // Si el valor no se puede convertir a int, se usa 0
                        }

                        string updateQuery = @"
                    UPDATE INVENTARIO SET 
                        CantidadDisponible = CantidadDisponible + @Altas - @Bajas
                    WHERE idProducto = @IdProducto";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@Altas", altas);
                            cmd.Parameters.AddWithValue("@Bajas", bajas);
                            cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                MessageBox.Show("Inventario actualizado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el inventario: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        // Método auxiliar para obtener el ID del producto basado en el nombre
        private int GetProductId(string productName)
{
    switch (productName)
    {
        case "CocaCola": return 7;
        case "Agua": return 12;
        case "Papas F": return 1;
        case "Salchipulpos": return 4;
        case "Hamburguesa": return 5;
        case "Nachos": return 3;
        case "Hotdogs": return 2;
        default: return 0; // Considera manejar esta situación de manera adecuada
    }
        }
    }
}
