using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tutorial
{
    public partial class Buscar : Form
    {

        public delegate void ClientSelectedHandler(string clientName, string clientCedula, string clientProduct, string clientDesc);
        public event ClientSelectedHandler ClientSelected;
        public Buscar()
        {
            InitializeComponent();
            Actualizar();

        }


        SqlConnection conexion = ConexionBD.ObtenerConexion();

        public void Actualizar()
        {
            string consulta = "SELECT nombre AS NombreCompleto, cedula, producto, Descripcion FROM Clientes";
           
            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);

            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            
            dataGridView1.DataSource = dt;

            dataGridView1.Columns["cedula"].Visible = false;
            dataGridView1.Columns["producto"].Visible = false;
            dataGridView1.Columns["Descripcion"].Visible = false;

            if (dataGridView1.Columns.Contains("NombreCompleto"))
                dataGridView1.Columns["NombreCompleto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void FiltrarNombres(string filtro)
        {
            string consulta = "SELECT nombre AS NombreCompleto, cedula, producto, Descripcion FROM Clientes WHERE nombre LIKE @nombre";

            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            adaptador.SelectCommand.Parameters.AddWithValue("@Nombre", filtro + "%");
            DataTable dt = new DataTable();
            adaptador.Fill(dt);
            
            dataGridView1.DataSource = dt;

            dataGridView1.Columns["cedula"].Visible = false;
            dataGridView1.Columns["producto"].Visible = false;
            dataGridView1.Columns["Descripcion"].Visible = false;
            dataGridView1.Columns["NombreCompleto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            FiltrarNombres(textBox1.Text);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex >= 0)
                {
                    string clientName = dataGridView1.Rows[e.RowIndex].Cells["NombreCompleto"].Value.ToString();
                    string cedula = dataGridView1.Rows[e.RowIndex].Cells["cedula"].Value.ToString();
                    string Producto = dataGridView1.Rows[e.RowIndex].Cells["Producto"].Value.ToString();
                    string Descripcion = dataGridView1.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString();
                    ClientSelected?.Invoke(clientName, cedula, Producto, Descripcion);
                    this.Close();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
       
        
        //Drag Form
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

    }
}


