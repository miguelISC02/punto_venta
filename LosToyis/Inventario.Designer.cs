namespace LosToyis
{
    partial class Inventario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inventario));
            lblCodigo = new Label();
            btnGuardar = new DigBit.RJControls.RJButton();
            txtCodigo = new TextBox();
            dataInventario = new DataGridView();
            lblSalir = new Label();
            lblMinimizar = new Label();
            lbltitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)dataInventario).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCodigo.ForeColor = Color.Black;
            lblCodigo.Location = new Point(12, 88);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(80, 20);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "CÓDIGO";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.CornflowerBlue;
            btnGuardar.BackgroundColor = Color.CornflowerBlue;
            btnGuardar.BorderColor = Color.Black;
            btnGuardar.BorderRadius = 40;
            btnGuardar.BorderSize = 2;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(857, 583);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(160, 64);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.TextColor = Color.White;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(98, 85);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(214, 23);
            txtCodigo.TabIndex = 6;
            // 
            // dataInventario
            // 
            dataInventario.AllowUserToAddRows = false;
            dataInventario.AllowUserToDeleteRows = false;
            dataInventario.AllowUserToOrderColumns = true;
            dataInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataInventario.BackgroundColor = Color.White;
            dataInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataInventario.EditMode = DataGridViewEditMode.EditOnEnter;
            dataInventario.Location = new Point(86, 146);
            dataInventario.Name = "dataInventario";
            dataInventario.Size = new Size(830, 403);
            dataInventario.TabIndex = 7;
            // 
            // lblSalir
            // 
            lblSalir.AutoSize = true;
            lblSalir.BackColor = Color.Red;
            lblSalir.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalir.Location = new Point(1006, -2);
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
            lblMinimizar.Location = new Point(969, -2);
            lblMinimizar.Name = "lblMinimizar";
            lblMinimizar.Padding = new Padding(7, 0, 0, 0);
            lblMinimizar.Size = new Size(37, 39);
            lblMinimizar.TabIndex = 48;
            lblMinimizar.Text = "-";
            lblMinimizar.Click += lblMinimizar_Click;
            // 
            // lbltitulo
            // 
            lbltitulo.AutoSize = true;
            lbltitulo.Font = new Font("Bahnschrift", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitulo.ForeColor = Color.Black;
            lbltitulo.Location = new Point(422, 9);
            lbltitulo.Name = "lbltitulo";
            lbltitulo.Size = new Size(177, 35);
            lbltitulo.TabIndex = 50;
            lbltitulo.Text = "INVENTARIO";
            // 
            // Inventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(1045, 671);
            Controls.Add(lbltitulo);
            Controls.Add(lblSalir);
            Controls.Add(lblMinimizar);
            Controls.Add(dataInventario);
            Controls.Add(txtCodigo);
            Controls.Add(btnGuardar);
            Controls.Add(lblCodigo);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Inventario";
            Text = "Inventario";
            Load += Inventario_Load;
            ((System.ComponentModel.ISupportInitialize)dataInventario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblCodigo;
        private DigBit.RJControls.RJButton btnGuardar;
        private TextBox txtCodigo;
        private DataGridView dataInventario;
        private Label lblSalir;
        private Label lblMinimizar;
        private Label lbltitulo;
    }
}