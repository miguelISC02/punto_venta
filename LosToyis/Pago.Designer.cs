namespace LosToyis
{
    partial class Pago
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pago));
            label1 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            lblTotal = new Label();
            lblCambio = new Label();
            btnCancelar = new DigBit.RJControls.Btnradius();
            btnAceptar = new DigBit.RJControls.Btnradius();
            lblProductos = new Label();
            txtPago = new TextBox();
            dgvVenta = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Ebrima", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(131, 14);
            label1.Name = "label1";
            label1.Size = new Size(223, 30);
            label1.TabIndex = 0;
            label1.Text = "PASTELERÍA ARENAL";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Ebrima", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 348);
            label5.Name = "label5";
            label5.Size = new Size(67, 25);
            label5.TabIndex = 4;
            label5.Text = "Total: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Ebrima", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 382);
            label6.Name = "label6";
            label6.Size = new Size(63, 25);
            label6.TabIndex = 5;
            label6.Text = "Pago:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Ebrima", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 420);
            label7.Name = "label7";
            label7.Size = new Size(85, 25);
            label7.TabIndex = 6;
            label7.Text = "Cambio:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Ebrima", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(98, 348);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 21);
            lblTotal.TabIndex = 7;
            // 
            // lblCambio
            // 
            lblCambio.AutoSize = true;
            lblCambio.Font = new Font("Ebrima", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCambio.Location = new Point(98, 424);
            lblCambio.Name = "lblCambio";
            lblCambio.Size = new Size(0, 21);
            lblCambio.TabIndex = 9;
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
            btnCancelar.Location = new Point(319, 440);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(58, 40);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "X";
            btnCancelar.TextColor = Color.White;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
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
            btnAceptar.Location = new Point(396, 440);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(58, 40);
            btnAceptar.TabIndex = 11;
            btnAceptar.Text = "✔";
            btnAceptar.TextColor = Color.White;
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // lblProductos
            // 
            lblProductos.AutoSize = true;
            lblProductos.Location = new Point(12, 108);
            lblProductos.Name = "lblProductos";
            lblProductos.Size = new Size(0, 15);
            lblProductos.TabIndex = 12;
            // 
            // txtPago
            // 
            txtPago.Location = new Point(81, 387);
            txtPago.Name = "txtPago";
            txtPago.Size = new Size(134, 23);
            txtPago.TabIndex = 13;
            txtPago.TextChanged += txtPago_TextChanged_1;
            // 
            // dgvVenta
            // 
            dgvVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVenta.Location = new Point(12, 60);
            dgvVenta.Name = "dgvVenta";
            dgvVenta.Size = new Size(451, 276);
            dgvVenta.TabIndex = 14;
            // 
            // Pago
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            ClientSize = new Size(475, 504);
            Controls.Add(dgvVenta);
            Controls.Add(txtPago);
            Controls.Add(lblProductos);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(lblCambio);
            Controls.Add(lblTotal);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Pago";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pago";
            ((System.ComponentModel.ISupportInitialize)dgvVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lblTotal;
        private Label lblCambio;
        private DigBit.RJControls.Btnradius btnCancelar;
        private DigBit.RJControls.Btnradius btnAceptar;
        private Label lblProductos;
        private TextBox txtPago;
        private DataGridView dgvVenta;
    }
}