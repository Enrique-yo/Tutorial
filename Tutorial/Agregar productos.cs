using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Tutorial
{
    public partial class Agregar_productos : Form
    {
        // Evento opcional existente eliminado aquí (no usado para esta solución).
        private int selectedId = -1;
        private SqlConnection conexion = ConexionBD.ObtenerConexion();

        public Agregar_productos()
        {
            InitializeComponent();

            // Forzar selección de fila completa y solo una selección
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ClearSelection();
            dataGridView1.ReadOnly = true;

            // Enlazar eventos
            this.Load += Agregar_productos_Load;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick; // suscripción para doble click
            Agregar.Click += Agregar_Click;
            Modificar.Click += Modificar_Click;
            Eliminar.Click += Eliminar_Click;
            Limpiar.Click += Limpiar_Click;

            Actualizar();
        }

        private void Agregar_productos_Load(object sender, EventArgs e)
        {
            // Nada adicional por ahora
        }

        // Carga los productos en el DataGridView
        public void Actualizar()
        {
            try
            {
                string consulta = "SELECT id, nombre AS Nombre, precio AS Precio, Descripcion, tipo AS Tipo FROM Productos";
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
                DataTable dt = new DataTable();
                adaptador.Fill(dt);

                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Contains("id"))
                    dataGridView1.Columns["id"].Visible = false;

                if (dataGridView1.Columns.Contains("Nombre"))
                    dataGridView1.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Seleccionar la fila completa al hacer clic
                row.Selected = true;

                if (row.Cells["id"].Value != null && int.TryParse(row.Cells["id"].Value.ToString(), out int id))
                    selectedId = id;
                else
                    selectedId = -1;

                textBox1.Text = row.Cells["Nombre"].Value?.ToString() ?? string.Empty;   // Nombre
                textBox2.Text = row.Cells["Tipo"].Value?.ToString() ?? string.Empty;     // Tipo
                textBox3.Text = row.Cells["Precio"].Value?.ToString() ?? string.Empty;   // Precio
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nuevo: al hacer doble click enviar nombre, precio y descripción a FacturaPDF (si está abierta)
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                row.Selected = true;

                string nombre = row.Cells["Nombre"].Value?.ToString() ?? string.Empty;
                string precio = row.Cells["Precio"].Value?.ToString() ?? string.Empty;
                string descripcion = row.Cells["Descripcion"].Value?.ToString() ?? string.Empty;

                // Buscar instancia abierta de FacturaPDF y llamar a su método público que acepta descripción
                foreach (Form openForm in Application.OpenForms)
                {
                    if (openForm is FacturaPDF factura)
                    {
                        factura.SetProductFromAgregar(nombre, precio, descripcion); // ahora con descripción
                        break;
                    }
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al enviar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            selectedId = -1;
            dataGridView1.ClearSelection();
        }

        private void Agregar_Click(object sender, EventArgs e)
        {
            string nombre = textBox1.Text.Trim();
            string tipo = textBox2.Text.Trim();
            string precioText = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(precioText, out decimal precio))
            {
                MessageBox.Show("Precio inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = ConexionBD.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Productos (nombre, precio, Descripcion, tipo) VALUES (@nombre, @precio, @desc, @tipo)", conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@desc", DBNull.Value);
                    cmd.Parameters["@desc"].Value = string.IsNullOrEmpty(textBox3.Text) ? (object)DBNull.Value : (object)textBox3.Text;
                    cmd.Parameters.AddWithValue("@tipo", tipo);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                Actualizar();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Modificar_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("Seleccione un producto para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombre = textBox1.Text.Trim();
            string tipo = textBox2.Text.Trim();
            string precioText = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(precioText, out decimal precio))
            {
                MessageBox.Show("Precio inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("¿Desea guardar los cambios en el producto seleccionado?", "Confirmar modificación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = ConexionBD.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("UPDATE Productos SET nombre = @nombre, precio = @precio, tipo = @tipo WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        MessageBox.Show("No se encontró el producto para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                Actualizar();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Eliminar_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("¿Desea eliminar el producto seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = ConexionBD.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Productos WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                Actualizar();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
