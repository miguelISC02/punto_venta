namespace LosToyis
{
    partial class Venta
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
            dataVenta = new DataGridView();
            btnSalir = new DigBit.RJControls.RJButton();
            lblVenta = new Label();
            lblTotal = new Label();
            lblTotalCantidad = new Label();
            ((System.ComponentModel.ISupportInitialize)dataVenta).BeginInit();
            SuspendLayout();
            // 
            // dataVenta
            // 
            dataVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataVenta.Location = new Point(12, 39);
            dataVenta.Name = "dataVenta";
            dataVenta.Size = new Size(873, 373);
            dataVenta.TabIndex = 0;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = SystemColors.Window;
            btnSalir.BackgroundColor = SystemColors.Window;
            btnSalir.BorderColor = SystemColors.ActiveCaptionText;
            btnSalir.BorderRadius = 20;
            btnSalir.BorderSize = 2;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.Black;
            btnSalir.Location = new Point(774, 423);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(111, 40);
            btnSalir.TabIndex = 1;
            btnSalir.Text = "Salir";
            btnSalir.TextColor = Color.Black;
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblVenta
            // 
            lblVenta.AutoSize = true;
            lblVenta.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVenta.Location = new Point(12, 6);
            lblVenta.Name = "lblVenta";
            lblVenta.Size = new Size(81, 30);
            lblVenta.TabIndex = 2;
            lblVenta.Text = "VENTA";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(12, 433);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(82, 30);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "TOTAL:";
            // 
            // lblTotalCantidad
            // 
            lblTotalCantidad.AutoSize = true;
            lblTotalCantidad.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCantidad.Location = new Point(105, 433);
            lblTotalCantidad.Name = "lblTotalCantidad";
            lblTotalCantidad.Size = new Size(76, 30);
            lblTotalCantidad.TabIndex = 4;
            lblTotalCantidad.Text = "TOTAL";
            // 
            // Venta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(904, 475);
            Controls.Add(lblTotalCantidad);
            Controls.Add(lblTotal);
            Controls.Add(lblVenta);
            Controls.Add(btnSalir);
            Controls.Add(dataVenta);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Venta";
            Text = "Venta";
            Load += Venta_Load;
            ((System.ComponentModel.ISupportInitialize)dataVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataVenta;
        private DigBit.RJControls.RJButton btnSalir;
        private Label lblVenta;
        private Label lblTotal;
        private Label lblTotalCantidad;
    }
}