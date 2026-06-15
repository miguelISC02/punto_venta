using LosToyis.conexion;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace LosToyis
{
    public partial class Corte : Form
    {
        private consultas con = new consultas();
        private PrintDocument printDocument;

        public Corte()
        {
            InitializeComponent();
            CargarDatosCorte();
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage; // Vincula el evento para la impresión
        }

        private void Corte_Load(object sender, EventArgs e)
        {


            // El corteId ahora debe ser pasado desde otro formulario o contexto, no necesitas asignarlo manualmente
        }

        // Método para cargar los datos del corte
        private void CargarDatosCorte()
        {
            consultas consultas = new consultas();

            try
            {
                lblFechaCorte.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string idUser = datos_User.getUser();
                lblNombreUsuario.Text = idUser;

                decimal total = consultas.ObtenerSumaTotalVentasPorCorte(); // Llamamos al método que obtiene el total
                lblTotalVentas.Text = $"{total}"; // Mostramos el total en el Label con formato de moneda
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos del corte: " + ex.Message);
            }
        }

        // Método para imprimir el ticket
        private void ImprimirTicket()
        {
            try
            {
                // Seleccionar la impresora (puedes usar el nombre de tu impresora aquí)
                printDocument.PrinterSettings.PrinterName = "Generic / Text Only"; // Asegúrate de usar el nombre correcto de la impresora
                printDocument.Print(); // Imprimir
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar imprimir: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para dibujar el contenido en la página de impresión
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Configuración de fuentes y posiciones
            Font fuente = new Font("Arial", 12);  // Fuente más pequeña para que quepan los datos
            float yPos = 2f; // Posición inicial
            float margin = 10; // Margen izquierdo

            e.Graphics.DrawString("PASTELERIA ARENAL", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            // Imprimir el encabezado
            e.Graphics.DrawString("Corte de Ventas", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);


            // Imprimir fecha
            string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            e.Graphics.DrawString("Fecha: " + fecha, fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            // Imprimir nombre del usuario
            e.Graphics.DrawString("Usuario: " + lblNombreUsuario.Text, fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            // Imprimir el total de ventas
            e.Graphics.DrawString("Total de Ventas: " + lblTotalVentas.Text, fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            e.Graphics.DrawString(" ", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            e.Graphics.DrawString(" ", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            e.Graphics.DrawString(" ", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            e.Graphics.DrawString(" ", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            e.Graphics.DrawString(" ", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            e.Graphics.DrawString(" ", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);


            // Marcar que la página está lista para imprimirse
            e.HasMorePages = false;
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            consultas con = new consultas();
            string fechaCierre = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            int cantidadProductosVendidos = con.ContarProductosPorCorte();
            decimal total = decimal.Parse(lblTotalVentas.Text);

            con.AgregarDatosCierre(fechaCierre, total, cantidadProductosVendidos);

            ImprimirTicket();

            // Crear una lista para almacenar los formularios que se cerrarán
            List<Form> formulariosACerrar = new List<Form>();

            // Recorrer los formularios abiertos y agregar a la lista los que se deben cerrar
            foreach (Form form in Application.OpenForms)
            {
                if (form.Name != "login")  // Asegúrate de que el formulario de login no se cierre
                {
                    formulariosACerrar.Add(form);  // Agregar a la lista los formularios a cerrar
                }
            }

            // Cerrar los formularios almacenados en la lista
            foreach (Form form in formulariosACerrar)
            {
                form.Close();  // Cerrar el formulario
            }

            // Redirigir al formulario de login
            login loginForm = new login();  // Asegúrate de tener tu formulario de login llamado "FormLogin"
            loginForm.Show();  // Mostrar el formulario de login
        }

        private void Corte_Load_1(object sender, EventArgs e)
        {
            lblFechaCorte.Anchor= AnchorStyles.Top | AnchorStyles.Left;
            lblNombreUsuario.Anchor = AnchorStyles.Top;
        }
    }
}
