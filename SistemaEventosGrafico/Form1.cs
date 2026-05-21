using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // <--- El conector que instalamos

namespace SistemaEventosGrafico
{
    public partial class Form1 : Form
    {
        // Cadena de conexión a tu MySQL local
        private string cadenaConexion = "Server=localhost;Database=sistemaeventos;Uid=root;Pwd=root;";

        public Form1()
        {
            InitializeComponent();
            CargarAsistentes(); // Carga los datos en la tabla apenas abre la ventana
        }

        // ===================================================
        // READ: Leer datos y cargarlos en la tabla (Grid)
        // ===================================================
        private void CargarAsistentes()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    conexion.Open();
                    string query = "SELECT id_asistente, documento, nombres, apellidos, correo FROM asistente";
                    MySqlDataAdapter adaptador = new MySqlDataAdapter(query, conexion);
                    DataTable dt = new DataTable();
                    adaptador.Fill(dt);

                    // Supongamos que tu tabla visual se llama 'dgvAsistentes' (DataGridView)
                    dgvAsistentes.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer la base de datos: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================================================
        // CREATE: Registrar un nuevo asistente con Validaciones
        // ===================================================
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validaciones del Backend (Exigido por la rúbrica para el 35%)
            if (string.IsNullOrWhiteSpace(txtDoc.Text) || string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtApe.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios para el registro.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                {
                    conexion.Open();
                    string query = "INSERT INTO asistente (documento, nombres, apellidos, correo) VALUES (@doc, @nom, @ape, @correo)";

                    using (MySqlCommand comando = new MySqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@doc", txtDoc.Text.Trim());
                        comando.Parameters.AddWithValue("@nom", txtNom.Text.Trim());
                        comando.Parameters.AddWithValue("@ape", txtApe.Text.Trim());
                        comando.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());

                        comando.ExecuteNonQuery();
                        MessageBox.Show("¡Asistente registrado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LimpiarFormulario();
                        CargarAsistentes(); // Recarga la tabla en vivo
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Captura errores específicos de MySQL (como llaves duplicadas)
                MessageBox.Show("Error de integridad en la Base de Datos. Posible documento duplicado.\nDetalle: " + ex.Message, "Error de Inserción", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================================================
        // DELETE: Borrar el asistente seleccionado
        // ===================================================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvAsistentes.CurrentRow == null)
            {
                MessageBox.Show("Por favor, selecciona un asistente de la tabla.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtiene el ID de la fila seleccionada
            string idAsistente = dgvAsistentes.CurrentRow?.Cells["id_asistente"]?.Value?.ToString() ?? "0";
            DialogResult resultado = MessageBox.Show("¿Seguro que deseas eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question); if (resultado == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
                    {
                        conexion.Open();
                        string query = "DELETE FROM asistente WHERE id_asistente = @id";

                        using (MySqlCommand comando = new MySqlCommand(query, conexion))
                        {
                            comando.Parameters.AddWithValue("@id", idAsistente);
                            comando.ExecuteNonQuery();

                            MessageBox.Show("Registro eliminado del sistema.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarAsistentes();
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    // Esto maneja lo que hablábamos de las restricciones de integridad (Foreign Keys)
                    MessageBox.Show("No se puede eliminar el asistente porque tiene datos asociados (ej. una Reserva activa).\nCausa: " + ex.Message, "Restricción de Integridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LimpiarFormulario()
        {
            txtDoc.Clear();
            txtNom.Clear();
            txtApe.Clear();
            txtCorreo.Clear();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}