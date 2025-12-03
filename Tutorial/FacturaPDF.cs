using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tutorial
{
    public partial class FacturaPDF : Form
    {
        public FacturaPDF()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Buscar buscar = new Buscar();
            buscar.ClientSelected += new Buscar.ClientSelectedHandler(OnClientSelected);
            buscar.ShowDialog();
        }

        private void OnClientSelected(string clientName, string clientCedula, string clientProduct, string clientDesc)
        {
            Clientname.Text = clientName;
            Documento.Text = clientCedula;
            Product.Text = clientProduct;
            Descrip.Text = clientDesc;
        }

        // Método público para recibir producto desde Agregar_productos (doble click), ahora con descripción
        public void SetProductFromAgregar(string productName, string price, string description)
        {
            // Asigna nombre, precio y descripción a los TextBox correspondientes
            Product.Text = productName;
            PrecioP.Text = price;
            ProductDesc.Text = description;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string Precio = PrecioP.Text;
            string Descrip = ProductDesc.Text;
            string cant = numericUpDown1.Text;

            if (!string.IsNullOrWhiteSpace(Precio) &&
                !string.IsNullOrWhiteSpace(Descrip) &&
                !string.IsNullOrWhiteSpace(cant))
            {
                decimal precio = 0;
                bool existe_Producto = false;
                bool existe_Descripcion = false;

                if (!decimal.TryParse(PrecioP.Text, out precio))
                {
                    MessageBox.Show("Precio - Formato moneda incorrecto", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

                if (!existe_Producto && !existe_Descripcion)
                {
                    dataGridView1.Rows.Add(new object[] {

                        numericUpDown1.Value.ToString(),
                        ProductDesc.Text,
                        precio.ToString("0.00"),
                        (numericUpDown1.Value * precio).ToString("0.00")

                    });
                    PrecioTotal();
                    limpiar();

                }

            }
            else
            {
                MessageBox.Show("Ingresa un producto con su precio.");
            }
        }

        public void PrecioTotal()
        {
            decimal total = 0;

            if (dataGridView1.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                    total += Convert.ToDecimal(row.Cells["Valor"].Value.ToString());
            }
            decimal itbis = (total * 18) / 100;
            textBox9.Text = total.ToString("0.00");
            textBox10.Text = itbis.ToString("0.00");
            textBox11.Text = (itbis + total).ToString("0.00");

        }

        public void limpiar()
        {
            ProductDesc.Text = "";
            PrecioP.Text = "";
            numericUpDown1.Value = 1;
        }

        private void cambioo()
        {
            if (textBox11.Text.Trim() == "")
            {
                MessageBox.Show("No hay productos para la venta", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            decimal pagacon;
            decimal total = Convert.ToDecimal(textBox11.Text);

            if (textBox12.Text.Trim() == "")
            {
                textBox13.Text = "N2";
                return;
            }

            if (decimal.TryParse(textBox12.Text.Trim(), out pagacon))
            {
                if (pagacon < total)
                {
                    MessageBox.Show("Esta cantidad es menor al total");
                    textBox13.Text = "0.00";
                }
                else 
                {
                    decimal cambio = pagacon - total;
                    textBox13.Text = cambio.ToString("N2");
                }
            }
            else
            {
                textBox13.Text = "0.00";
            }

            if (decimal.TryParse(textBox12.Text, out decimal number))
            {
                textBox12.Text = number.ToString("N2");
            }

            else if (!String.IsNullOrEmpty(textBox12.Text))
            {
                MessageBox.Show("ingresa un numero valido.");
                textBox12.Text = string.Empty;
            }
        }

        private void textBox11_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            { 
                e.Handled = false;
            }
            else
            {
                if (PrecioP.Text.Trim().Length > 0 && e.KeyChar.ToString() == ".")
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
                
                
            }

        }

        private void textBox12_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                cambioo();
                textBox13.Focus();
            }
        }

        private void textBox12_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                e.Handled |= false;
            }
            else
            {
                if (textBox12.Text.Trim().Length == 0 && e.KeyChar.ToString() == ".")
                {
                    e.Handled = true;
                }
                else
                {
                    if (char.IsControl(e.KeyChar) && e.KeyChar.ToString() == ".")
                    {
                        e.Handled = false;
                    }
                    else
                    {
                        e.Handled = true;
                    }
                }
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Agregar_productos ir = new Agregar_productos();
            ir.Show();
        }

         /*private void button4_Click(object sender, EventArgs e)
         {
             SaveFileDialog saveFile = new SaveFileDialog();
             saveFile.FileName = string.Format("(0).pdf", DateTime.Now.ToString("ddMMyyyyHHmmss"));
             saveFile.DefaultExt = "pdf";
             saveFile.Filter = "Archivos.PDF (*.pdf) |*.pdf|Todos los archivos (*.*)|*.*";

             string PaginaHTML_Texto = Properties.Resources.FM.ToString();
             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@CLIENTE", Documento.Text);
             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@DOCUMENTO", Clientname.Text);
             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@FECHA", DateTime.Now.ToString("dd/MM/yyyy"));

             string filas = string.Empty;
             string monto = textBox9.Text;
             string itbis = textBox10.Text;
             string total = textBox11.Text;
             string produc = Product.Text;
             string descr = ProductDesc.Text;

             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@FILAS", filas);
             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@PRODUCTO", produc);
             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@DESCRIPCION", descr);
             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@MONTO", monto);
             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@IMPUESTO", itbis);
             PaginaHTML_Texto = PaginaHTML_Texto.Replace("@TOTAL", total);


             if (saveFile.ShowDialog() == DialogResult.OK)
             {
                 using (FileStream stream = new FileStream(saveFile.FileName, FileMode.Create))
                 {
                     Document pdfDoc = new Document(PageSize.A4, 25, 25, 25);

                     PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                     pdfDoc.Open();
                     pdfDoc.Add(new Phrase(""));

                     iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(Properties.Resources.JBM, System.Drawing.Imaging.ImageFormat.Png);
                         img.ScaleToFit(60, 60);
                     img.Alignment = iTextSharp.text.Image.UNDERLYNING;

                     img.SetAbsolutePosition(pdfDoc.LeftMargin, pdfDoc.Top - 60);
                     pdfDoc.Add(img);

                     using (StringReader sr = new StringReader(PaginaHTML_Texto))
                     {
                         XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                     }

                     pdfDoc.Close();
                     stream.Close();
                 }
             }
         }*/
    }
}
