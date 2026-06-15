namespace LosToyis
{
    partial class caja1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(caja1));
            btnInventario = new DigBit.RJControls.RJButton();
            btnProducto = new DigBit.RJControls.RJButton();
            txtIngresarCodigo = new TextBox();
            btnRestar = new DigBit.RJControls.RJButton();
            btnMas = new DigBit.RJControls.RJButton();
            lblCantidad = new Label();
            label3 = new Label();
            lblTotal = new Label();
            btnCobrar = new DigBit.RJControls.RJButton();
            btnVenta = new DigBit.RJControls.RJButton();
            btnCierre = new DigBit.RJControls.RJButton();
            btnCVenta = new DigBit.RJControls.RJButton();
            btnCProducto = new DigBit.RJControls.RJButton();
            listView1 = new ListView();
            lblMinimizar = new Label();
            lblSalir = new Label();
            lblCodigo = new Label();
            label1 = new Label();
            btnProductoPerecedero = new DigBit.RJControls.RJButton();
            btnVentaPerecedero = new DigBit.RJControls.RJButton();
            SuspendLayout();
            // 
            // btnInventario
            // 
            btnInventario.BackColor = Color.SteelBlue;
            btnInventario.BackgroundColor = Color.SteelBlue;
            btnInventario.BorderColor = SystemColors.ActiveCaptionText;
            btnInventario.BorderRadius = 40;
            btnInventario.BorderSize = 2;
            btnInventario.FlatAppearance.BorderSize = 0;
            btnInventario.FlatStyle = FlatStyle.Flat;
            btnInventario.Font = new Font("Microsoft Sans Serif", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInventario.ForeColor = Color.White;
            btnInventario.Image = (Image)resources.GetObject("btnInventario.Image");
            btnInventario.ImageAlign = ContentAlignment.MiddleLeft;
            btnInventario.Location = new Point(24, 35);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(162, 81);
            btnInventario.TabIndex = 6;
            btnInventario.Text = "INVENTARIO";
            btnInventario.TextAlign = ContentAlignment.MiddleRight;
            btnInventario.TextColor = Color.White;
            btnInventario.UseVisualStyleBackColor = false;
            btnInventario.Click += btnInventario_Click;
            // 
            // btnProducto
            // 
            btnProducto.BackColor = Color.SteelBlue;
            btnProducto.BackgroundColor = Color.SteelBlue;
            btnProducto.BorderColor = SystemColors.ActiveCaptionText;
            btnProducto.BorderRadius = 40;
            btnProducto.BorderSize = 2;
            btnProducto.FlatAppearance.BorderSize = 0;
            btnProducto.FlatStyle = FlatStyle.Flat;
            btnProducto.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProducto.ForeColor = Color.White;
            btnProducto.Image = (Image)resources.GetObject("btnProducto.Image");
            btnProducto.ImageAlign = ContentAlignment.MiddleLeft;
            btnProducto.Location = new Point(231, 35);
            btnProducto.Name = "btnProducto";
            btnProducto.Size = new Size(162, 81);
            btnProducto.TabIndex = 7;
            btnProducto.Text = "PRODUCTO";
            btnProducto.TextAlign = ContentAlignment.MiddleRight;
            btnProducto.TextColor = Color.White;
            btnProducto.UseVisualStyleBackColor = false;
            btnProducto.Click += btnProducto_Click;
            // 
            // txtIngresarCodigo
            // 
            txtIngresarCodigo.ForeColor = Color.Gray;
            txtIngresarCodigo.Location = new Point(129, 607);
            txtIngresarCodigo.Name = "txtIngresarCodigo";
            txtIngresarCodigo.Size = new Size(236, 23);
            txtIngresarCodigo.TabIndex = 22;
            txtIngresarCodigo.Text = "INGRESA EL CÓDIGO";
            txtIngresarCodigo.Enter += textBox1_Enter;
            txtIngresarCodigo.KeyDown += textBox1_KeyDown;
            txtIngresarCodigo.Leave += textBox1_Leave;
            // 
            // btnRestar
            // 
            btnRestar.BackColor = Color.SteelBlue;
            btnRestar.BackgroundColor = Color.SteelBlue;
            btnRestar.BorderColor = Color.Black;
            btnRestar.BorderRadius = 40;
            btnRestar.BorderSize = 1;
            btnRestar.FlatAppearance.BorderSize = 0;
            btnRestar.FlatStyle = FlatStyle.Flat;
            btnRestar.Font = new Font("Microsoft Sans Serif", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRestar.ForeColor = Color.White;
            btnRestar.Location = new Point(704, 606);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(44, 26);
            btnRestar.TabIndex = 23;
            btnRestar.Text = "-";
            btnRestar.TextColor = Color.White;
            btnRestar.UseVisualStyleBackColor = false;
            btnRestar.Click += btnRestar_Click;
            // 
            // btnMas
            // 
            btnMas.BackColor = Color.SteelBlue;
            btnMas.BackgroundColor = Color.SteelBlue;
            btnMas.BorderColor = Color.Black;
            btnMas.BorderRadius = 40;
            btnMas.BorderSize = 1;
            btnMas.FlatAppearance.BorderSize = 0;
            btnMas.FlatStyle = FlatStyle.Flat;
            btnMas.Font = new Font("Microsoft Sans Serif", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMas.ForeColor = Color.White;
            btnMas.Location = new Point(794, 607);
            btnMas.Name = "btnMas";
            btnMas.Size = new Size(44, 26);
            btnMas.TabIndex = 24;
            btnMas.Text = "+";
            btnMas.TextColor = Color.White;
            btnMas.UseVisualStyleBackColor = false;
            btnMas.Click += btnMas_Click;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.BackColor = Color.LightBlue;
            lblCantidad.Font = new Font("Microsoft Sans Serif", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(763, 610);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(17, 18);
            lblCantidad.TabIndex = 25;
            lblCantidad.Text = "1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LightBlue;
            label3.Font = new Font("Microsoft Sans Serif", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(1200, 613);
            label3.Name = "label3";
            label3.Size = new Size(65, 18);
            label3.TabIndex = 26;
            label3.Text = "TOTAL:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.LightBlue;
            lblTotal.Font = new Font("Microsoft Sans Serif", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(1287, 613);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(40, 18);
            lblTotal.TabIndex = 27;
            lblTotal.Text = "0,00";
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.SteelBlue;
            btnCobrar.BackgroundColor = Color.SteelBlue;
            btnCobrar.BorderColor = SystemColors.ActiveCaptionText;
            btnCobrar.BorderRadius = 40;
            btnCobrar.BorderSize = 2;
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Image = (Image)resources.GetObject("btnCobrar.Image");
            btnCobrar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCobrar.Location = new Point(1178, 655);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(161, 54);
            btnCobrar.TabIndex = 28;
            btnCobrar.Text = "COBRAR";
            btnCobrar.TextAlign = ContentAlignment.MiddleRight;
            btnCobrar.TextColor = Color.White;
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // btnVenta
            // 
            btnVenta.BackColor = Color.SteelBlue;
            btnVenta.BackgroundColor = Color.SteelBlue;
            btnVenta.BorderColor = SystemColors.ActiveCaptionText;
            btnVenta.BorderRadius = 40;
            btnVenta.BorderSize = 2;
            btnVenta.FlatAppearance.BorderSize = 0;
            btnVenta.FlatStyle = FlatStyle.Flat;
            btnVenta.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVenta.ForeColor = Color.White;
            btnVenta.Image = (Image)resources.GetObject("btnVenta.Image");
            btnVenta.ImageAlign = ContentAlignment.MiddleLeft;
            btnVenta.Location = new Point(997, 656);
            btnVenta.Name = "btnVenta";
            btnVenta.Size = new Size(161, 54);
            btnVenta.TabIndex = 29;
            btnVenta.Text = "VENTA";
            btnVenta.TextAlign = ContentAlignment.MiddleRight;
            btnVenta.TextColor = Color.White;
            btnVenta.UseVisualStyleBackColor = false;
            btnVenta.Click += btnVenta_Click;
            // 
            // btnCierre
            // 
            btnCierre.BackColor = Color.SteelBlue;
            btnCierre.BackgroundColor = Color.SteelBlue;
            btnCierre.BorderColor = SystemColors.ActiveCaptionText;
            btnCierre.BorderRadius = 40;
            btnCierre.BorderSize = 2;
            btnCierre.FlatAppearance.BorderSize = 0;
            btnCierre.FlatStyle = FlatStyle.Flat;
            btnCierre.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCierre.ForeColor = Color.White;
            btnCierre.Image = (Image)resources.GetObject("btnCierre.Image");
            btnCierre.ImageAlign = ContentAlignment.MiddleLeft;
            btnCierre.Location = new Point(818, 655);
            btnCierre.Name = "btnCierre";
            btnCierre.Size = new Size(161, 54);
            btnCierre.TabIndex = 30;
            btnCierre.Text = "CIERRE";
            btnCierre.TextAlign = ContentAlignment.MiddleRight;
            btnCierre.TextColor = Color.White;
            btnCierre.UseVisualStyleBackColor = false;
            btnCierre.Click += btnCierre_Click;
            // 
            // btnCVenta
            // 
            btnCVenta.BackColor = Color.SteelBlue;
            btnCVenta.BackgroundColor = Color.SteelBlue;
            btnCVenta.BorderColor = SystemColors.ActiveCaptionText;
            btnCVenta.BorderRadius = 40;
            btnCVenta.BorderSize = 2;
            btnCVenta.FlatAppearance.BorderSize = 0;
            btnCVenta.FlatStyle = FlatStyle.Flat;
            btnCVenta.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCVenta.ForeColor = Color.White;
            btnCVenta.Image = (Image)resources.GetObject("btnCVenta.Image");
            btnCVenta.ImageAlign = ContentAlignment.MiddleLeft;
            btnCVenta.Location = new Point(639, 655);
            btnCVenta.Name = "btnCVenta";
            btnCVenta.Size = new Size(161, 54);
            btnCVenta.TabIndex = 31;
            btnCVenta.Text = "C. VENTA";
            btnCVenta.TextAlign = ContentAlignment.MiddleRight;
            btnCVenta.TextColor = Color.White;
            btnCVenta.UseVisualStyleBackColor = false;
            btnCVenta.Click += btnCVenta_Click;
            // 
            // btnCProducto
            // 
            btnCProducto.BackColor = Color.SteelBlue;
            btnCProducto.BackgroundColor = Color.SteelBlue;
            btnCProducto.BorderColor = SystemColors.ActiveCaptionText;
            btnCProducto.BorderRadius = 40;
            btnCProducto.BorderSize = 2;
            btnCProducto.FlatAppearance.BorderSize = 0;
            btnCProducto.FlatStyle = FlatStyle.Flat;
            btnCProducto.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCProducto.ForeColor = Color.White;
            btnCProducto.Image = (Image)resources.GetObject("btnCProducto.Image");
            btnCProducto.ImageAlign = ContentAlignment.MiddleLeft;
            btnCProducto.Location = new Point(410, 655);
            btnCProducto.Name = "btnCProducto";
            btnCProducto.Size = new Size(215, 54);
            btnCProducto.TabIndex = 32;
            btnCProducto.Text = "C. PRODUCTO";
            btnCProducto.TextAlign = ContentAlignment.MiddleRight;
            btnCProducto.TextColor = Color.White;
            btnCProducto.UseVisualStyleBackColor = false;
            btnCProducto.Click += btnCProducto_Click;
            // 
            // listView1
            // 
            listView1.Activation = ItemActivation.OneClick;
            listView1.Font = new Font("Microsoft Sans Serif", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(24, 149);
            listView1.Name = "listView1";
            listView1.Size = new Size(1336, 448);
            listView1.TabIndex = 45;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // lblMinimizar
            // 
            lblMinimizar.AutoSize = true;
            lblMinimizar.BackColor = Color.Yellow;
            lblMinimizar.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMinimizar.Location = new Point(1308, 0);
            lblMinimizar.Name = "lblMinimizar";
            lblMinimizar.Padding = new Padding(7, 0, 0, 0);
            lblMinimizar.Size = new Size(37, 39);
            lblMinimizar.TabIndex = 46;
            lblMinimizar.Text = "-";
            lblMinimizar.Click += lblMinimizar_Click;
            // 
            // lblSalir
            // 
            lblSalir.AutoSize = true;
            lblSalir.BackColor = Color.Red;
            lblSalir.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalir.Location = new Point(1345, 0);
            lblSalir.Name = "lblSalir";
            lblSalir.Size = new Size(41, 39);
            lblSalir.TabIndex = 47;
            lblSalir.Text = "X";
            lblSalir.Click += lblSalir_Click;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCodigo.Location = new Point(24, 606);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(84, 22);
            lblCodigo.TabIndex = 48;
            lblCodigo.Text = "Código:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(590, 609);
            label1.Name = "label1";
            label1.Size = new Size(100, 22);
            label1.TabIndex = 49;
            label1.Text = "Cantidad:";
            // 
            // btnProductoPerecedero
            // 
            btnProductoPerecedero.BackColor = Color.SteelBlue;
            btnProductoPerecedero.BackgroundColor = Color.SteelBlue;
            btnProductoPerecedero.BorderColor = SystemColors.ActiveCaptionText;
            btnProductoPerecedero.BorderRadius = 40;
            btnProductoPerecedero.BorderSize = 2;
            btnProductoPerecedero.FlatAppearance.BorderSize = 0;
            btnProductoPerecedero.FlatStyle = FlatStyle.Flat;
            btnProductoPerecedero.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProductoPerecedero.ForeColor = Color.White;
            btnProductoPerecedero.Image = (Image)resources.GetObject("btnProductoPerecedero.Image");
            btnProductoPerecedero.ImageAlign = ContentAlignment.MiddleLeft;
            btnProductoPerecedero.Location = new Point(442, 35);
            btnProductoPerecedero.Name = "btnProductoPerecedero";
            btnProductoPerecedero.Size = new Size(202, 81);
            btnProductoPerecedero.TabIndex = 50;
            btnProductoPerecedero.Text = "PRODUCTO PERECEDERO NO VENDIDO";
            btnProductoPerecedero.TextAlign = ContentAlignment.MiddleRight;
            btnProductoPerecedero.TextColor = Color.White;
            btnProductoPerecedero.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnProductoPerecedero.UseVisualStyleBackColor = false;
            btnProductoPerecedero.Click += btnProductoPerecedero_Click;
            // 
            // btnVentaPerecedero
            // 
            btnVentaPerecedero.BackColor = Color.SteelBlue;
            btnVentaPerecedero.BackgroundColor = Color.SteelBlue;
            btnVentaPerecedero.BorderColor = SystemColors.ActiveCaptionText;
            btnVentaPerecedero.BorderRadius = 40;
            btnVentaPerecedero.BorderSize = 2;
            btnVentaPerecedero.FlatAppearance.BorderSize = 0;
            btnVentaPerecedero.FlatStyle = FlatStyle.Flat;
            btnVentaPerecedero.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVentaPerecedero.ForeColor = Color.White;
            btnVentaPerecedero.Image = (Image)resources.GetObject("btnVentaPerecedero.Image");
            btnVentaPerecedero.ImageAlign = ContentAlignment.MiddleLeft;
            btnVentaPerecedero.Location = new Point(670, 35);
            btnVentaPerecedero.Name = "btnVentaPerecedero";
            btnVentaPerecedero.Size = new Size(200, 81);
            btnVentaPerecedero.TabIndex = 51;
            btnVentaPerecedero.Text = "PRODUCTO PERECEDERO VENDIDO";
            btnVentaPerecedero.TextAlign = ContentAlignment.MiddleRight;
            btnVentaPerecedero.TextColor = Color.White;
            btnVentaPerecedero.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVentaPerecedero.UseVisualStyleBackColor = false;
            btnVentaPerecedero.Click += btnVentaPerecedero_Click;
            // 
            // caja1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1386, 735);
            Controls.Add(btnVentaPerecedero);
            Controls.Add(btnProductoPerecedero);
            Controls.Add(label1);
            Controls.Add(lblCodigo);
            Controls.Add(lblSalir);
            Controls.Add(lblMinimizar);
            Controls.Add(listView1);
            Controls.Add(btnCProducto);
            Controls.Add(btnCVenta);
            Controls.Add(btnCierre);
            Controls.Add(btnVenta);
            Controls.Add(btnCobrar);
            Controls.Add(lblTotal);
            Controls.Add(label3);
            Controls.Add(lblCantidad);
            Controls.Add(btnMas);
            Controls.Add(btnRestar);
            Controls.Add(txtIngresarCodigo);
            Controls.Add(btnProducto);
            Controls.Add(btnInventario);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "caja1";
            Text = "Caja 1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DigBit.RJControls.RJButton btnInventario;
        private DigBit.RJControls.RJButton btnProducto;
        private TextBox txtIngresarCodigo;
        private DigBit.RJControls.RJButton btnRestar;
        private DigBit.RJControls.RJButton btnMas;
        private Label lblCantidad;
        private Label label3;
        private Label lblTotal;
        private DigBit.RJControls.RJButton btnCobrar;
        private DigBit.RJControls.RJButton btnVenta;
        private DigBit.RJControls.RJButton btnCierre;
        private DigBit.RJControls.RJButton btnCVenta;
        private DigBit.RJControls.RJButton btnCProducto;
        private ListView listView1;
        private Label lblMinimizar;
        private Label lblSalir;
        private Label lblCodigo;
        private Label label1;
        private DigBit.RJControls.RJButton btnProductoPerecedero;
        private DigBit.RJControls.RJButton btnVentaPerecedero;
    }
}