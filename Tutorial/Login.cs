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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        SqlConnection conexion = ConexionBD.ObtenerConexion();

        private void button1_Click(object sender, EventArgs e)
        {
            //Abre la conexion
            conexion.Open();

            string consultaUsuario = "SELECT * FROM iniciar WHERE usuario = @usuario AND contraseña = @contraseña";
            SqlCommand comandoUsuario = new SqlCommand(consultaUsuario, conexion);
            comandoUsuario.Parameters.AddWithValue("@usuario", textBox1.Text);
            comandoUsuario.Parameters.AddWithValue("@contraseña", textBox2.Text);

            SqlDataReader lector = comandoUsuario.ExecuteReader();

            bool usuarioEncontrado = false;

            if (lector.HasRows)
            {
                lector.Read();
                string usuarioBD = lector["usuario"].ToString();
                string contraseñaBD = lector["contraseña"].ToString();

                if (string.Equals(textBox1.Text, usuarioBD, StringComparison.Ordinal) && string.Equals(textBox2.Text, contraseñaBD, StringComparison.Ordinal))
                {
                    String Nusuario = lector["nombre"].ToString();
                    Usuario inicio = new Usuario(Nusuario);
                    inicio.Show();
                    this.Hide();
                    usuarioEncontrado = true;

                }
            }
            lector.Close();

            if (!usuarioEncontrado)
            {
                string consultaAdmin = "SELECT * FROM iniciarAdmin WHERE usuario = @usuario AND contraseña = @contraseña";
                SqlCommand comandoAdmin = new SqlCommand(consultaAdmin, conexion);
                comandoAdmin.Parameters.AddWithValue("@usuario", textBox1.Text);
                comandoAdmin.Parameters.AddWithValue("@contraseña", textBox2.Text);

                lector = comandoAdmin.ExecuteReader();

                if (lector.HasRows)
                {
                    lector.Read();
                    string usuarioBD = lector["usuario"].ToString();
                    string contraseñaBD = lector["contraseña"].ToString();


                    if (string.Equals(textBox1.Text, usuarioBD, StringComparison.Ordinal) && string.Equals(textBox2.Text, contraseñaBD, StringComparison.Ordinal))
                    {
                        String Nusuario = lector["nombre"].ToString();
                        Admin iniAdmin = new Admin(Nusuario);
                        iniAdmin.Show();
                        this.Hide();
                        usuarioEncontrado = true;

                    }
                }

                lector.Close();

                if (!usuarioEncontrado)
                {
                    MessageBox.Show("Usuario o contraseña incorrecta");
                }
               
            }
            conexion.Close();

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Register ir = new Register();
            ir.Show();
            this.Hide();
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
