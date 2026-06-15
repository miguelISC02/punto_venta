namespace LosToyis
{
    partial class PagoPerecedero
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PagoPerecedero));
            dgvVenta = new DataGridView();
            txtPago = new TextBox();
            btnAceptar = new DigBit.RJControls.Btnradius();
            btnCancelar = new DigBit.RJControls.Btnradius();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label1 = new Label();
            lblTotal = new Label();
            lblCambio = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).BeginInit();
            SuspendLayout();
            // 
            // dgvVenta
            // 
            dgvVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVenta.Location = new Point(12, 65);
            dgvVenta.Name = "dgvVenta";
            dgvVenta.Size = new Size(451, 276);
            dgvVenta.TabIndex = 22;
            // 
            // txtPago
            // 
            txtPago.Location = new Point(81, 392);
            txtPago.Name = "txtPago";
            txtPago.Size = new Size(134, 23);
            txtPago.TabIndex = 21;
            txtPago.TextChanged += txtPago_TextChanged;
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
            btnAceptar.Location = new Point(396, 445);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(58, 40);
            btnAceptar.TabIndex = 20;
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
            btnCancelar.Location = new Point(319, 445);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(58, 40);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "X";
            btnCancelar.TextColor = Color.White;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Ebrima", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 425);
            label7.Name = "label7";
            label7.Size = new Size(85, 25);
            label7.TabIndex = 18;
            label7.Text = "Cambio:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Ebrima", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 387);
            label6.Name = "label6";
            label6.Size = new Size(63, 25);
            label6.TabIndex = 17;
            label6.Text = "Pago:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Ebrima", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 353);
            label5.Name = "label5";
            label5.Size = new Size(67, 25);
            label5.TabIndex = 16;
            label5.Text = "Total: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Ebrima", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(131, 19);
            label1.Name = "label1";
            label1.Size = new Size(223, 30);
            label1.TabIndex = 15;
            label1.Text = "PASTELERÍA ARENAL";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(85, 356);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(61, 22);
            lblTotal.TabIndex = 23;
            lblTotal.Text = "label2";
            // 
            // lblCambio
            // 
            lblCambio.AutoSize = true;
            lblCambio.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCambio.Location = new Point(108, 428);
            lblCambio.Name = "lblCambio";
            lblCambio.Size = new Size(0, 22);
            lblCambio.TabIndex = 24;
            // 
            // PagoPerecedero
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            ClientSize = new Size(475, 504);
            Controls.Add(lblCambio);
            Controls.Add(lblTotal);
            Controls.Add(dgvVenta);
            Controls.Add(txtPago);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "PagoPerecedero";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PagoPerecedero";
            ((System.ComponentModel.ISupportInitialize)dgvVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvVenta;
        private TextBox txtPago;
        private DigBit.RJControls.Btnradius btnAceptar;
        private DigBit.RJControls.Btnradius btnCancelar;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label1;
        private Label lblTotal;
        private Label lblCambio;
    }
}