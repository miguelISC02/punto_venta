namespace LosToyis
{
    partial class Corte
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Corte));
            label1 = new Label();
            label2 = new Label();
            lblFechaCorte = new Label();
            lblNombreUsuario = new Label();
            label6 = new Label();
            lblTotalVentas = new Label();
            btnAceptar = new DigBit.RJControls.Btnradius();
            btnCancelar = new DigBit.RJControls.Btnradius();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(37, 37);
            label1.Name = "label1";
            label1.Size = new Size(267, 29);
            label1.TabIndex = 0;
            label1.Text = "PASTELERIA ARENAL";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 66);
            label2.Name = "label2";
            label2.Size = new Size(301, 30);
            label2.TabIndex = 1;
            label2.Text = "------------------------------------";
            // 
            // lblFechaCorte
            // 
            lblFechaCorte.AutoSize = true;
            lblFechaCorte.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaCorte.Location = new Point(45, 106);
            lblFechaCorte.Name = "lblFechaCorte";
            lblFechaCorte.Size = new Size(82, 30);
            lblFechaCorte.TabIndex = 2;
            lblFechaCorte.Text = "Fecha";
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreUsuario.Location = new Point(92, 160);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(199, 30);
            lblNombreUsuario.TabIndex = 3;
            lblNombreUsuario.Text = "Nombre Usuario";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 227);
            label6.Name = "label6";
            label6.Size = new Size(71, 30);
            label6.TabIndex = 5;
            label6.Text = "Total";
            // 
            // lblTotalVentas
            // 
            lblTotalVentas.AutoSize = true;
            lblTotalVentas.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalVentas.Location = new Point(207, 221);
            lblTotalVentas.Name = "lblTotalVentas";
            lblTotalVentas.Size = new Size(108, 30);
            lblTotalVentas.TabIndex = 6;
            lblTotalVentas.Text = "Cantdad";
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(4, 116, 60);
            btnAceptar.BackgroundColor = Color.FromArgb(4, 116, 60);
            btnAceptar.Bordercolor = Color.FromArgb(4, 116, 60);
            btnAceptar.BorderRadius = 10;
            btnAceptar.Bordersize = 0;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Ebrima", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(169, 312);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(58, 40);
            btnAceptar.TabIndex = 13;
            btnAceptar.Text = "✔";
            btnAceptar.TextColor = Color.White;
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.DarkRed;
            btnCancelar.BackgroundColor = Color.DarkRed;
            btnCancelar.Bordercolor = Color.FromArgb(4, 116, 60);
            btnCancelar.BorderRadius = 10;
            btnCancelar.Bordersize = 0;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Ebrima", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(92, 312);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(58, 40);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "X";
            btnCancelar.TextColor = Color.White;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 256);
            label3.Name = "label3";
            label3.Size = new Size(301, 30);
            label3.TabIndex = 14;
            label3.Text = "------------------------------------";
            // 
            // Corte
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            ClientSize = new Size(327, 529);
            Controls.Add(label3);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(lblTotalVentas);
            Controls.Add(label6);
            Controls.Add(lblNombreUsuario);
            Controls.Add(lblFechaCorte);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Corte";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Corte";
            Load += Corte_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblFechaCorte;
        private Label lblNombreUsuario;
        private Label label6;
        private Label lblTotalVentas;
        private DigBit.RJControls.Btnradius btnAceptar;
        private DigBit.RJControls.Btnradius btnCancelar;
        private Label label3;
    }
}