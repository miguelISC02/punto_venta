namespace LosToyis
{
    partial class Productos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Productos));
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNombre = new Label();
            lblCosto = new Label();
            lblStock = new Label();
            txtNombre = new TextBox();
            txtCosto = new TextBox();
            txtStock = new TextBox();
            lblProducto = new Label();
            lblSalir = new Label();
            panel1 = new Panel();
            cbTipoProducto = new ComboBox();
            lblTipoProducto = new Label();
            rjButton1 = new DigBit.RJControls.RJButton();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Ebrima", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCodigo.Location = new Point(66, 142);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(247, 21);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "Ingrese el código del producto.";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(361, 140);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(291, 23);
            txtCodigo.TabIndex = 3;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Ebrima", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(66, 215);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(254, 21);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Ingrese el nombre del producto.";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Ebrima", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCosto.Location = new Point(66, 292);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(235, 21);
            lblCosto.TabIndex = 5;
            lblCosto.Text = "Ingrese el costo del producto.";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Ebrima", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStock.Location = new Point(66, 367);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(234, 21);
            lblStock.TabIndex = 7;
            lblStock.Text = "Ingrese el stock del producto.";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(361, 217);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(291, 23);
            txtNombre.TabIndex = 8;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(361, 294);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(291, 23);
            txtCosto.TabIndex = 9;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(361, 365);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(291, 23);
            txtStock.TabIndex = 10;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Ebrima", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProducto.Location = new Point(264, 32);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(195, 45);
            lblProducto.TabIndex = 11;
            lblProducto.Text = "PRODUCTO";
            // 
            // lblSalir
            // 
            lblSalir.AutoSize = true;
            lblSalir.BackColor = Color.Red;
            lblSalir.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalir.Location = new Point(961, 0);
            lblSalir.Name = "lblSalir";
            lblSalir.Size = new Size(41, 39);
            lblSalir.TabIndex = 48;
            lblSalir.Text = "X";
            lblSalir.Click += lblSalir_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(cbTipoProducto);
            panel1.Controls.Add(lblTipoProducto);
            panel1.Controls.Add(lblProducto);
            panel1.Controls.Add(txtStock);
            panel1.Controls.Add(lblNombre);
            panel1.Controls.Add(txtCosto);
            panel1.Controls.Add(lblCodigo);
            panel1.Controls.Add(txtNombre);
            panel1.Controls.Add(txtCodigo);
            panel1.Controls.Add(lblStock);
            panel1.Controls.Add(lblCosto);
            panel1.Location = new Point(158, 31);
            panel1.Name = "panel1";
            panel1.Size = new Size(705, 548);
            panel1.TabIndex = 49;
            // 
            // cbTipoProducto
            // 
            cbTipoProducto.FormattingEnabled = true;
            cbTipoProducto.Location = new Point(361, 440);
            cbTipoProducto.Name = "cbTipoProducto";
            cbTipoProducto.Size = new Size(291, 23);
            cbTipoProducto.TabIndex = 13;
            // 
            // lblTipoProducto
            // 
            lblTipoProducto.AutoSize = true;
            lblTipoProducto.Font = new Font("Ebrima", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipoProducto.Location = new Point(66, 440);
            lblTipoProducto.Name = "lblTipoProducto";
            lblTipoProducto.Size = new Size(251, 21);
            lblTipoProducto.TabIndex = 12;
            lblTipoProducto.Text = "Selecciona el tipo del producto.";
            // 
            // rjButton1
            // 
            rjButton1.BackColor = Color.CornflowerBlue;
            rjButton1.BackgroundColor = Color.CornflowerBlue;
            rjButton1.BorderColor = Color.Black;
            rjButton1.BorderRadius = 40;
            rjButton1.BorderSize = 2;
            rjButton1.FlatAppearance.BorderSize = 0;
            rjButton1.FlatStyle = FlatStyle.Flat;
            rjButton1.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rjButton1.ForeColor = Color.White;
            rjButton1.Image = (Image)resources.GetObject("rjButton1.Image");
            rjButton1.ImageAlign = ContentAlignment.MiddleLeft;
            rjButton1.Location = new Point(815, 515);
            rjButton1.Name = "rjButton1";
            rjButton1.Size = new Size(160, 64);
            rjButton1.TabIndex = 50;
            rjButton1.Text = "GUARDAR";
            rjButton1.TextAlign = ContentAlignment.MiddleRight;
            rjButton1.TextColor = Color.White;
            rjButton1.UseVisualStyleBackColor = false;
            rjButton1.Click += rjButton1_Click_1;
            // 
            // Producto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(1000, 591);
            Controls.Add(rjButton1);
            Controls.Add(lblSalir);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Producto";
            Text = "Producto";
            Load += Producto_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DigBit.RJControls.RJTextBox rjTextBox1;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNombre;
        private Label lblCosto;
        private Label lblStock;
        private TextBox txtNombre;
        private TextBox txtCosto;
        private TextBox txtStock;
        private Label lblProducto;
        private Label lblSalir;
        private Panel panel1;
        private DigBit.RJControls.RJButton rjButton1;
        private ComboBox cbTipoProducto;
        private Label lblTipoProducto;
    }
}