namespace LosToyis
{
    partial class PerecederoVenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PerecederoVenta));
            lblTitulo = new Label();
            dataSelectPerecedero = new DataGridView();
            lblSalir = new Label();
            lblMinimizar = new Label();
            ((System.ComponentModel.ISupportInitialize)dataSelectPerecedero).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(369, 42);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(436, 29);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "PRODUCTO PERECEDERO VENDIDO";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // dataSelectPerecedero
            // 
            dataSelectPerecedero.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataSelectPerecedero.Location = new Point(24, 95);
            dataSelectPerecedero.Name = "dataSelectPerecedero";
            dataSelectPerecedero.Size = new Size(1132, 595);
            dataSelectPerecedero.TabIndex = 1;
            dataSelectPerecedero.CellContentClick += dataSelectPerecedero_CellContentClick;
            // 
            // lblSalir
            // 
            lblSalir.AutoSize = true;
            lblSalir.BackColor = Color.Red;
            lblSalir.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalir.Location = new Point(1181, 0);
            lblSalir.Name = "lblSalir";
            lblSalir.Size = new Size(41, 39);
            lblSalir.TabIndex = 49;
            lblSalir.Text = "X";
            lblSalir.Click += lblSalir_Click;
            // 
            // lblMinimizar
            // 
            lblMinimizar.AutoSize = true;
            lblMinimizar.BackColor = Color.Yellow;
            lblMinimizar.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMinimizar.Location = new Point(1144, 0);
            lblMinimizar.Name = "lblMinimizar";
            lblMinimizar.Padding = new Padding(7, 0, 0, 0);
            lblMinimizar.Size = new Size(37, 39);
            lblMinimizar.TabIndex = 48;
            lblMinimizar.Text = "-";
            lblMinimizar.Click += lblMinimizar_Click;
            // 
            // PerecederoVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(1222, 771);
            Controls.Add(lblSalir);
            Controls.Add(lblMinimizar);
            Controls.Add(dataSelectPerecedero);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "PerecederoVenta";
            Text = "PerecederoVenta";
            Load += PerecederoVenta_Load;
            ((System.ComponentModel.ISupportInitialize)dataSelectPerecedero).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dataSelectPerecedero;
        private Label lblSalir;
        private Label lblMinimizar;
    }
}