using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tutorial
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        SqlConnection conexion = ConexionBD.ObtenerConexion();

        private void button1_Click(object sender, EventArgs e)
        {

            if (radioButton1.Checked)
            {
                if (string.IsNullOrEmpty(textBox1.Text) ||
                    string.IsNullOrEmpty(textBox2.Text) ||
                    string.IsNullOrEmpty(textBox3.Text) ||
                    string.IsNullOrEmpty(textBox4.Text) ||
                    string.IsNullOrEmpty(textBox5.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos.");
                    return;
                }
                else
                {
                    if (textBox5.Text.Length < 8 || !textBox5.Text.Any(char.IsUpper) || !textBox5.Text.Any(char.IsDigit))
                    {
                        MessageBox.Show("La contraseña debe tener al menos 8 caracteres, una mayuscula y un numero");
                        return;
                    }
                    else
                    {
                        if (textBox1.Text.Length != 4)
                        {
                            MessageBox.Show("La cedula debe tener exactamente 4 digitos");
                            return;
                        }

                        conexion.Open();
                        //Consulta para verificar si la ceula ua existe en la base de datos
                        string consultaExistencia = "SELECT COUNT(*) FROM iniciar WHERE cedula = @Cedula";
                        SqlCommand ComandoExistencia = new SqlCommand(consultaExistencia, conexion);
                        ComandoExistencia.Parameters.AddWithValue("@Cedula", textBox1.Text);

                        int cantidad = (int)ComandoExistencia.ExecuteScalar();
                        if (cantidad > 0)
                        {
                            MessageBox.Show("La cedula ingresada ya existe en la base de datos");
                            conexion.Close();
                            return;

                        }

                        string consulta = "INSERT INTO iniciar VALUES (@Valor1, @Valor2, @Valor3, @Valor4, @Valor5)";
                        SqlCommand Comando = new SqlCommand(consulta, conexion);
                        Comando.Parameters.AddWithValue("@Valor1", textBox1.Text);
                        Comando.Parameters.AddWithValue("@Valor2", textBox2.Text);
                        Comando.Parameters.AddWithValue("@Valor3", textBox3.Text);
                        Comando.Parameters.AddWithValue("@Valor4", textBox4.Text);
                        Comando.Parameters.AddWithValue("@Valor5", textBox5.Text);

                        Comando.ExecuteNonQuery();

                        conexion.Close();

                        textBox1.Text = "";
                        textBox2.Text = "";
                        textBox3.Text = "";
                        textBox4.Text = "";
                        textBox5.Text = "";
                        MessageBox.Show("Usuario agregado correctamente");
                    }

                }

            }

            else if (radioButton2.Checked)
            {
               
                    if (string.IsNullOrEmpty(textBox1.Text) ||
                        string.IsNullOrEmpty(textBox2.Text) ||
                        string.IsNullOrEmpty(textBox3.Text) ||
                        string.IsNullOrEmpty(textBox4.Text) ||
                        string.IsNullOrEmpty(textBox5.Text))
                    {
                        MessageBox.Show("Por favor, complete todos los campos.");
                        return;
                    }
                    else
                    {
                        if (textBox5.Text.Length < 8 || !textBox5.Text.Any(char.IsUpper) || !textBox5.Text.Any(char.IsDigit))
                        {
                            MessageBox.Show("La contraseña debe tener al menos 8 caracteres, una mayuscula y un numero");
                            return;
                        }
                        else
                        {
                            if (textBox1.Text.Length != 4)
                            {
                                MessageBox.Show("La cedula debe tener exactamente 4 digitos");
                                return;
                            }

                            conexion.Open();
                            //Consulta para verificar si la ceula ua existe en la base de datos
                            string consultaExistencia = "SELECT COUNT(*) FROM iniciarAdmin WHERE cedula = @Cedula";
                            SqlCommand ComandoExistencia = new SqlCommand(consultaExistencia, conexion);
                            ComandoExistencia.Parameters.AddWithValue("@Cedula", textBox1.Text);

                            int cantidad = (int)ComandoExistencia.ExecuteScalar();
                            if (cantidad > 0)
                            {
                                MessageBox.Show("La cedula ingresada ya existe en la base de datos");
                                conexion.Close();
                                return;

                            }

                            string consulta = "INSERT INTO iniciarAdmin VALUES (@Valor1, @Valor2, @Valor3, @Valor4, @Valor5)";
                            SqlCommand Comando = new SqlCommand(consulta, conexion);
                            Comando.Parameters.AddWithValue("@Valor1", textBox1.Text);
                            Comando.Parameters.AddWithValue("@Valor2", textBox2.Text);
                            Comando.Parameters.AddWithValue("@Valor3", textBox3.Text);
                            Comando.Parameters.AddWithValue("@Valor4", textBox4.Text);
                            Comando.Parameters.AddWithValue("@Valor5", textBox5.Text);

                            Comando.ExecuteNonQuery();

                            conexion.Close();

                            textBox1.Text = "";
                            textBox2.Text = "";
                            textBox3.Text = "";
                            textBox4.Text = "";
                            textBox5.Text = "";
                            MessageBox.Show("Usuario agregado correctamente");
                        }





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

        private void button2_Click_1(object sender, EventArgs e)
        {
            Login ir = new Login();
            ir.Show();
            this.Hide();

        }
    }
}
