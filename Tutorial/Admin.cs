using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tutorial
{
    public partial class Admin : Form
    {

        private Button currentBTN;

        public string Nusuario { get; }

        private Panel leftBorderBTN;
        private Form currentChildForm;
        public Admin(string Nusuario)
        {
            InitializeComponent();
            this.Nusuario = Nusuario;
           label1.Text = Nusuario;

            leftBorderBTN = new Panel();
            leftBorderBTN.Size = new Size(7, 60);
            BIR.Controls.Add(leftBorderBTN);
        }

        private void ActivateButoon(object senderBTN, Color color)
        {
            if (senderBTN != null)
            {
                DisableButton();
                currentBTN = (Button)senderBTN;
                currentBTN.BackColor = Color.FromArgb(37, 36, 81);
                currentBTN.ForeColor = color;
                currentBTN.TextAlign = ContentAlignment.MiddleCenter;
                //currentBTN.iconColor = color;
                currentBTN.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBTN.ImageAlign = ContentAlignment.MiddleCenter;

                //Left border button
                leftBorderBTN.BackColor = color;
                leftBorderBTN.Location = new Point(0, currentBTN.Location.Y);
                leftBorderBTN.Visible = true;
                leftBorderBTN.BringToFront();
            }

        }

        public void DisableButton()
        {
            if (currentBTN != null)
            {
                currentBTN.BackColor = Color.FromArgb(31, 30, 68);
                currentBTN.ForeColor = Color.Gainsboro;
                currentBTN.TextAlign = ContentAlignment.MiddleLeft;
                //currentBTN.IconColor = Color.Gainsboro;
                currentBTN.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBTN.ImageAlign = ContentAlignment.MiddleLeft;

            }
        }
        private void OpenchildForm(Form childForm)
        {
            //open only form
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }

            currentChildForm = childForm;
            //End
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            BIR.Controls.Add(childForm);
            BIR.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            label1.Text = childForm.Text;
        }

        private struct RGBColors
        {
            public static Color color1 = Color.FromArgb(172, 126, 241);
            public static Color color2 = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(249, 88, 155);
            public static Color color6 = Color.FromArgb(24, 161, 251);
        }

        //Drag Form
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
         
        private void BAR_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
         }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ActivateButoon(sender, RGBColors.color2);
            OpenchildForm(new ADDUSER());
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ActivateButoon(sender, RGBColors.color1);
            OpenchildForm(new FacturaPDF());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }
    }
}
