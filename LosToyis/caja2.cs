using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LosToyis
{
    public partial class caja2 : Form
    {
        private PictureBox pictureBox;

        public caja2()
        {
            InitializeComponent();
            this.Load += new EventHandler(caja1_Load);


        }
        private void caja1_Load(object sender, EventArgs e)
        {
            Rectangle screenArea = Screen.PrimaryScreen.WorkingArea;
            this.Size = new Size(screenArea.Width, screenArea.Height);
            this.Location = new Point(0, 0);


            pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCaja1_Click(object sender, EventArgs e)
        {
            caja1 cj1 = new caja1();
            cj1.Show();
            this.Hide();
        }
    }
}
