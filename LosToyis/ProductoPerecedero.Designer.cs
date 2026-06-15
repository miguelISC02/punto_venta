namespace LosToyis
{
    partial class ProductoPerecedero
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductoPerecedero));
            lblSalir = new Label();
            btnAjustar = new DigBit.RJControls.RJButton();
            dataSelectPerecedero = new DataGridView();
            lblTitulo = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataSelectPerecedero).BeginInit();
            SuspendLayout();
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
            // btnAjustar
            // 
            btnAjustar.BackColor = Color.CornflowerBlue;
            btnAjustar.BackgroundColor = Color.CornflowerBlue;
            btnAjustar.BorderColor = Color.Black;
            btnAjustar.BorderRadius = 40;
            btnAjustar.BorderSize = 2;
            btnAjustar.FlatAppearance.BorderSize = 0;
            btnAjustar.FlatStyle = FlatStyle.Flat;
            btnAjustar.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjustar.ForeColor = Color.White;
            btnAjustar.Image = (Image)resources.GetObject("btnAjustar.Image");
            btnAjustar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAjustar.Location = new Point(1022, 695);
            btnAjustar.Name = "btnAjustar";
            btnAjustar.Size = new Size(188, 64);
            btnAjustar.TabIndex = 55;
            btnAjustar.Text = "AJUSTAR";
            btnAjustar.TextAlign = ContentAlignment.MiddleRight;
            btnAjustar.TextColor = Color.White;
            btnAjustar.UseVisualStyleBackColor = false;
            btnAjustar.Click += btnAjustar_Click;
            // 
            // dataSelectPerecedero
            // 
            dataSelectPerecedero.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataSelectPerecedero.Location = new Point(32, 79);
            dataSelectPerecedero.Name = "dataSelectPerecedero";
            dataSelectPerecedero.Size = new Size(1132, 595);
            dataSelectPerecedero.TabIndex = 54;
            dataSelectPerecedero.CellContentClick += dataSelectPerecedero_CellContentClick;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(283, -24);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(436, 29);
            lblTitulo.TabIndex = 53;
            lblTitulo.Text = "ESTATUS PRODUCTO PERECEDERO";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Cursor = Cursors.SizeAll;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(331, 25);
            label1.Name = "label1";
            label1.Size = new Size(474, 29);
            label1.TabIndex = 56;
            label1.Text = "PRODUCTO PERECEDERO SIN VENDER";
            // 
            // ProductoPerecedero
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(1222, 771);
            Controls.Add(label1);
            Controls.Add(btnAjustar);
            Controls.Add(dataSelectPerecedero);
            Controls.Add(lblTitulo);
            Controls.Add(lblSalir);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ProductoPerecedero";
            Text = "ProductoPerecedero";
            Load += ProductoPerecedero_Load;
            ((System.ComponentModel.ISupportInitialize)dataSelectPerecedero).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblSalir;
        private DigBit.RJControls.RJButton btnAjustar;
        private DataGridView dataSelectPerecedero;
        private Label lblTitulo;
        private Label label1;
    }
}