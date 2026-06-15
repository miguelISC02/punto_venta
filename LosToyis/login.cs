using LosToyis.conexion;

namespace LosToyis
{
    public partial class login : Form
    {
        private conexionBD mconexion;
        private consultas Consulta = new consultas();
        public login()
        {

            InitializeComponent();
            mconexion = new conexionBD();

        }


        private void txtUsuario_Enter(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "USUARIO")
            {
                txtUsuario.Text = "";
                txtUsuario.ForeColor = Color.Black;
            }
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                txtUsuario.Text = "USUARIO";
                txtUsuario.ForeColor = Color.Gray;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {

                string numeroIdentificadorIngresado = txtUsuario.Text;
                string contrasenaIngresada = txtPassword.Text;

                if (Consulta.inicioSesion(numeroIdentificadorIngresado, contrasenaIngresada))
                {

                    caja1 caj = new caja1();
                    caj.Show();

                    // Convertir la fecha actual al formato deseado
                    string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    Consulta.InsertarFechaInicioCorte(fecha); // Pasar la fecha como string

                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Número de identificador o contraseña incorrectos. Por favor, verifica tus credenciales.", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Mostrar mensaje de error si hay una excepción
                MessageBox.Show($"Error al intentar iniciar sesión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
