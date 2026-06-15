using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Collections.Generic;
using LosToyis.conexion;
// HOLAAAA
namespace LosToyis
{
    public partial class Pago : Form
    {
        // Propiedades para los datos
        public List<string[]> ProductosVendidos { get; set; } = new List<string[]>();
        public string TotalVenta { get; set; }

        // Impresora
        private PrintDocument printDocument;
        private caja1 _caja1;

        public Pago(caja1 caja)
        {
            InitializeComponent();
            // Inicializa el documento de impresión
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
            _caja1 = caja;

        }

        // Método para mostrar la venta
        public void MostrarVenta()
        {
            // Configurar DataGridView solo si aún no se ha hecho
            if (dgvVenta.ColumnCount == 0)
            {
                dgvVenta.ColumnCount = 3;
                dgvVenta.Columns[0].Name = "Producto";
                dgvVenta.Columns[1].Name = "Cantidad";
                dgvVenta.Columns[2].Name = "Precio";

                // Configuración del DataGridView
                dgvVenta.ReadOnly = true;
                dgvVenta.AllowUserToAddRows = false;
                dgvVenta.AllowUserToDeleteRows = false;
                dgvVenta.AllowUserToOrderColumns = false;
                dgvVenta.RowHeadersVisible = false;
                dgvVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            // Limpiar filas antes de agregar nuevas
            dgvVenta.Rows.Clear();

            // Agregar productos vendidos
            foreach (var producto in ProductosVendidos)
            {
                string nombre = producto[1];
                string cantidad = producto[2];
                string precio = producto[3];

                dgvVenta.Rows.Add(nombre, cantidad, precio);
            }

            // Mostrar total de venta
            lblTotal.Text = TotalVenta;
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
            Font fuente = new Font("Arial", 17);
            float yPos = 2f; // Posición inicial
            float margin = 10; // Margen izquierdo

            // Imprimir el encabezado
            e.Graphics.DrawString("PASTELERIA ARENAL", fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Imprimir fecha
            e.Graphics.DrawString("Fecha: " + fecha, fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            // Imprimir productos
            foreach (var producto in ProductosVendidos)
            {
                string descripcionProducto = $"{producto[1]} x {producto[2]} = {producto[3]}";
                e.Graphics.DrawString(descripcionProducto, fuente, Brushes.Black, margin, yPos);
                yPos += fuente.GetHeight(e.Graphics);
            }

            // Imprimir el total
            e.Graphics.DrawString("Total: " + lblTotal.Text, fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            e.Graphics.DrawString("Pago: " + txtPago.Text, fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            // Imprimir el cambio y el mensaje final juntos
            string mensajeFinal = "Cambio: " + lblCambio.Text;
            e.Graphics.DrawString(mensajeFinal, fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            e.Graphics.DrawString("¡ GRACIAS POR SU COMPRA !", fuente, Brushes.Black, margin, yPos);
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


        // Evento para el botón de aceptar
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            consultas con = new consultas();
            string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string usuario = datos_User.getUser();
            string user = con.ObtenerIdUsuario(usuario);
            string total = lblTotal.Text;
            string status = "VENDIDO";

            // Verificar que el campo de pago no esté vacío
            if (string.IsNullOrWhiteSpace(txtPago.Text))
            {
                MessageBox.Show("Debe ingresar un monto de pago antes de realizar la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar que el pago sea suficiente
            if (lblCambio.Text == "Pago insuficiente")
            {
                MessageBox.Show("El pago no es suficiente para realizar la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Registrar la venta y obtener el ID generado
            int idVenta = con.AgregarVenta(fecha, user, total, status);

            if (idVenta > 0) // Si se registró correctamente la venta
            {
                foreach (var producto in ProductosVendidos)
                {
                    string codigoProducto = producto[0]; // Código del producto (en vez del ID, se usa el código)
                    string cantidad = producto[2];        // Cantidad vendida
                    string totalPorProducto = producto[3]; // Total por producto


                    // Registrar el producto en detalle_venta
                    con.AgregarDetalleVenta(idVenta, codigoProducto, cantidad, totalPorProducto);
                    // Actualizar el stock del producto
                    int cantidadVendida = int.Parse(cantidad); // Convertir cantidad vendida a entero
                    con.ActualizarStock(codigoProducto, cantidadVendida); // Llamar al método que actualiza el stock


                    this.Close();


                }

            }
            else
            {
                MessageBox.Show("Error al registrar la venta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.Close();
            _caja1.LimpiarDataViewYTotal(); // Llamamos el método de limpieza en caja1
            _caja1.LimpiarCantidad();
            ImprimirTicket();
        }



        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra la ventana actual
        }

        private void txtPago_TextChanged_1(object sender, EventArgs e)
        {
            // Convertir TotalVenta a decimal antes de usarla
            decimal totalVenta;
            decimal pago;

            if (decimal.TryParse(TotalVenta, out totalVenta) && decimal.TryParse(txtPago.Text, out pago))
            {
                decimal cambio = pago - totalVenta;

                if (cambio >= 0)
                {
                    lblCambio.Text = $"{cambio}"; // Muestra el cambio en formato de moneda
                }
                else
                {
                    lblCambio.Text = "Pago insuficiente";
                }
            }
            else
            {
                lblCambio.Text = "Ingrese un monto válido";
            }

        }
    }
}
