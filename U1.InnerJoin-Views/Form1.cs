using Microsoft.Data.SqlClient;
using System.Data;

namespace U1.InnerJoin_Views
{
    public partial class Form1 : Form
    {
        string stringConnection;

        public Form1()
        {
            InitializeComponent();
            stringConnection = @"Server=localhost\SQLEXPRESS;Database=AdventureWorks2022;Trusted_Connection=True;TrustServerCertificate=true;";
            for (int i = 1; i <= 10; i++)
            {
                cbxNumbers.Items.Add(i);
            }

            cbxNumbers.SelectedIndex = 0;

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (cbxNumbers.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un número de vista.");
                return;
            }

            int selectedNumber = Convert.ToInt32(cbxNumbers.SelectedItem);
            string selectedView = "";

            // Elegir la vista según el número
            switch (selectedNumber)
            {
                case 1: selectedView = "EmpleadoDepartamento"; break;
                case 2: selectedView = "NumeroTelefono"; break;
                case 3: selectedView = "NumeroTelefonoSimple"; break;
                case 4: selectedView = "HistorialEmpleadoDepartamento"; break;
                case 5: selectedView = "DireccionesNegocio"; break;
                case 6: selectedView = "PersonaCorreo"; break;
                case 7: selectedView = "ProductoSubcategoria"; break;
                case 8: selectedView = "DireccionEstado"; break;
                case 9: selectedView = "ClienteOrden"; break;
                case 10: selectedView = "TipoCambioMoneda"; break;
                default:
                    MessageBox.Show("Número no válido.");
                    return;
            }

            using (SqlConnection connection = new SqlConnection(stringConnection))
            {
                try
                {
                    string query = $"SELECT * FROM {selectedView}";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();

                    // Abrir conexión
                    connection.Open();
                    MessageBox.Show("Connection opened");

                    adapter.Fill(dt);
                    dgvData.DataSource = dt;

                    // Cerrar conexión
                    connection.Close();
                    MessageBox.Show("Connection closed");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void cbxNumbers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
