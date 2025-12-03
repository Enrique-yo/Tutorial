namespace Tutorial
{
    partial class Admin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.BER = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.BIR = new System.Windows.Forms.Panel();
            this.BAR = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.BER.SuspendLayout();
            this.BAR.SuspendLayout();
            this.SuspendLayout();
            // 
            // BER
            // 
            this.BER.BackColor = System.Drawing.SystemColors.ControlDark;
            this.BER.Controls.Add(this.button2);
            this.BER.Controls.Add(this.button1);
            this.BER.Cursor = System.Windows.Forms.Cursors.Default;
            this.BER.Dock = System.Windows.Forms.DockStyle.Left;
            this.BER.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BER.Location = new System.Drawing.Point(0, 49);
            this.BER.Name = "BER";
            this.BER.Size = new System.Drawing.Size(194, 631);
            this.BER.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(12, 239);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(142, 82);
            this.button2.TabIndex = 1;
            this.button2.Text = "Creacion PDF";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(12, 131);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(142, 83);
            this.button1.TabIndex = 0;
            this.button1.Text = "Agregar usuario";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // BIR
            // 
            this.BIR.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BIR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BIR.Location = new System.Drawing.Point(194, 49);
            this.BIR.Name = "BIR";
            this.BIR.Size = new System.Drawing.Size(1245, 631);
            this.BIR.TabIndex = 2;
            // 
            // BAR
            // 
            this.BAR.Controls.Add(this.button4);
            this.BAR.Controls.Add(this.button3);
            this.BAR.Controls.Add(this.label1);
            this.BAR.Dock = System.Windows.Forms.DockStyle.Top;
            this.BAR.Location = new System.Drawing.Point(0, 0);
            this.BAR.Name = "BAR";
            this.BAR.Size = new System.Drawing.Size(1439, 49);
            this.BAR.TabIndex = 0;
            this.BAR.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BAR_MouseDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(423, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Usuario";
            // 
            // button4
            // 
            this.button4.Image = global::Tutorial.Properties.Resources.rayita;
            this.button4.Location = new System.Drawing.Point(1353, 9);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(34, 33);
            this.button4.TabIndex = 3;
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Image = global::Tutorial.Properties.Resources.close_28dp_000000_FILL0_wght400_GRAD0_opsz24;
            this.button3.Location = new System.Drawing.Point(1393, 9);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(34, 33);
            this.button3.TabIndex = 2;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1439, 680);
            this.Controls.Add(this.BIR);
            this.Controls.Add(this.BER);
            this.Controls.Add(this.BAR);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Admin";
            this.Text = "Admin";
            this.BER.ResumeLayout(false);
            this.BAR.ResumeLayout(false);
            this.BAR.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel BAR;
        private System.Windows.Forms.Panel BER;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel BIR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
    }
}