using Microsoft.Data.SqlClient;
using System.Data;

namespace U1.InnerJoin_Views
{
    public partial class Form1 : Form
    {
        string stringConnection;
        Dictionary<int, string> vistas;

        public Form1()
        {
            InitializeComponent();
            stringConnection = @"Server=localhost\SQLEXPRESS;Database=AdventureWorks2022;Trusted_Connection=True;TrustServerCertificate=true;";
            // Diccionario: número -> nombre de vista
            vistas = new Dictionary<int, string>()
            {
                {1, "EmpleadoDepartamento"},
                {2, "NumeroTelefono"},
                {3, "NumeroTelefonoSimple"},
                {4, "HistorialEmpleadoDepartamento"},
                {5, "DireccionesNegocio"},
                {6, "PersonaCorreo"},
                {7, "ProductoSubcategoria"},
                {8, "DireccionEstado"},
                {9, "ClienteOrden"},
                {10, "TipoCambioMoneda"}
            };

            // Cargar números en ComboBox
            for (int i = 1; i <= vistas.Count; i++)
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
            string selectedView = vistas[selectedNumber];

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
