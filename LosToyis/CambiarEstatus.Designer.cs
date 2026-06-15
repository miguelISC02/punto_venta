namespace LosToyis
{
    partial class CambiarEstatus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CambiarEstatus));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtEstatus = new TextBox();
            btnGuardar = new DigBit.RJControls.RJButton();
            lblSalir = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(82, 32);
            label1.Name = "label1";
            label1.Size = new Size(231, 24);
            label1.TabIndex = 0;
            label1.Text = "MODIFICAR ESTATUS.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 91);
            label2.Name = "label2";
            label2.Size = new Size(326, 22);
            label2.TabIndex = 1;
            label2.Text = "Ingresa el estatus del producto no";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 113);
            label3.Name = "label3";
            label3.Size = new Size(92, 22);
            label3.TabIndex = 2;
            label3.Text = "vendido:";
            // 
            // txtEstatus
            // 
            txtEstatus.Location = new Point(12, 185);
            txtEstatus.Name = "txtEstatus";
            txtEstatus.Size = new Size(345, 23);
            txtEstatus.TabIndex = 3;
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
            btnGuardar.Location = new Point(108, 270);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(160, 64);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.TextColor = Color.White;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblSalir
            // 
            lblSalir.AutoSize = true;
            lblSalir.BackColor = Color.Red;
            lblSalir.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalir.Location = new Point(340, 0);
            lblSalir.Name = "lblSalir";
            lblSalir.Size = new Size(41, 39);
            lblSalir.TabIndex = 48;
            lblSalir.Text = "X";
            lblSalir.Click += lblSalir_Click;
            // 
            // CambiarEstatus
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            ClientSize = new Size(381, 449);
            Controls.Add(lblSalir);
            Controls.Add(btnGuardar);
            Controls.Add(txtEstatus);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "CambiarEstatus";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CambiarEstatus";
            FormClosed += CambiarEstatus_FormClosed;
            Load += CambiarEstatus_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtEstatus;
        private DigBit.RJControls.RJButton btnGuardar;
        private Label lblSalir;
    }
}