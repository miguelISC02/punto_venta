using LosToyis.conexion;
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
    public partial class Validacion : Form
    {
        public Validacion()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            consultas con = new consultas();  
            string user = txtUsuario.Text;
            string password = txtPassword.Text;

            bool validacion = con.ValidarAccesoTipo1(user, password);

            if (validacion == true)
            {
                Corte cut = new Corte();
                cut.Show();

                this.Hide();
            }
        }
    }
}
