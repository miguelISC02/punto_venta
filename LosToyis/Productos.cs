using LosToyis.conexion;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ZXing;  // Usamos ZXing.Net para generar el código de barras
using ZXing.Rendering;
using ZXing.Windows.Compatibility;


namespace LosToyis
{
    public partial class Productos : Form
    {
        private consultas con;
        private PrintDocument printDocument;


        public Productos()
        {
            InitializeComponent();
            this.Load += new EventHandler(Producto_Load);
            con = new consultas();
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage; // Vincula el evento para la impresión
            // Asegúrate de que tus controles estén correctamente anclados
            rjButton1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblProducto.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            lblCodigo.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            txtCodigo.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            lblNombre.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            lblCosto.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            txtCosto.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            lblStock.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            txtStock.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            lblSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Top;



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


            // Imprimir nombre del usuario
            e.Graphics.DrawString("PRODUCTO: " + txtNombre.Text, fuente, Brushes.Black, margin, yPos);
            yPos += fuente.GetHeight(e.Graphics);

            // Imprimir el total de ventas
            e.Graphics.DrawString("CODIGO: " + txtCodigo.Text, fuente, Brushes.Black, margin, yPos);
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

        // Método para generar el código de barras en formato ASCII
        private string GenerarCodigoBarrasASCII(string codigo)
        {
            // Este es un ejemplo simple de cómo generar una representación ASCII de un código de barras
            // Aquí estamos generando un Código de Barras tipo 128 representado en texto.

            string codigoBarrasASCII = string.Empty;

            // Aquí se debe aplicar un algoritmo que genere el código de barras
            // en formato ASCII. Hay varias bibliotecas para hacerlo, una común es BarcodeLib.
            // Un ejemplo sencillo:

            // Código de barras representado como caracteres ASCII (esto puede variar)
            codigoBarrasASCII = "*||*|*||**|*|*|*||*"; // Ejemplo de Código 128 ASCII, puede variar dependiendo del tipo de código.

            return codigoBarrasASCII;
        }



        public Bitmap GenerarCodigoBarras(string codigo)
        {
            try
            {
                // Crear la instancia de BarcodeWriter
                BarcodeWriter<Bitmap> barcodeWriter = new BarcodeWriter<Bitmap>();

                // Establecer el tipo de código de barras (en este caso, CODE128)
                barcodeWriter.Format = BarcodeFormat.CODE_128;

                // Establecer el renderizador para generar la imagen en formato Bitmap
                barcodeWriter.Renderer = new BitmapRenderer();

                // Generar y retornar el código de barras como una imagen (Bitmap)
                return barcodeWriter.Write(codigo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el código de barras: " + ex.Message);
                return null; // En caso de error, retornar null
            }
        }

        private Bitmap RedimensionarCodigoBarras(Bitmap barcode, int width, int height)
        {
            Bitmap resizedBarcode = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(resizedBarcode))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(barcode, 0, 0, width, height);
            }
            return resizedBarcode;
        }


        private void Producto_Load(object sender, EventArgs e)
        {
            Rectangle screenArea = Screen.PrimaryScreen.WorkingArea;
            this.Size = new Size(screenArea.Width, screenArea.Height);
            this.Location = new Point(0, 0);

            CargarTipoProductos(); // Llamar la función corregida


        }

        private void lblSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rjButton1_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validar si algún campo está vacío
                if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtCosto.Text) ||
                    string.IsNullOrEmpty(txtStock.Text) || string.IsNullOrEmpty(txtCodigo.Text))
                {
                    MessageBox.Show("Todos los campos deben ser completados antes de guardar el producto.",
                                    "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Salimos del método si hay campos vacíos
                }

                string nombreProducto = txtNombre.Text;
                decimal precioProducto = decimal.Parse(txtCosto.Text);
                int stockProducto = int.Parse(txtStock.Text);
                string codigoProducto = txtCodigo.Text;

                // Obtener el idTipoProducto seleccionado en el ComboBox
                if (cbTipoProducto.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, selecciona un tipo de producto.", "Selección requerida",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int tipoProducto = ((KeyValuePair<int, string>)cbTipoProducto.SelectedItem).Key;

                // Obtener la fecha actual en formato adecuado para MySQL
                string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                consultas consultaDB = new consultas();

                // Verificar si el código ya existe antes de agregar
                if (consultaDB.CodigoProductoExiste(codigoProducto))
                {
                    MessageBox.Show("El código ingresado ya existe. Ingresa un código diferente.",
                                    "Código Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Salimos de la función sin agregar el producto
                }

                 consultaDB.AgregarProducto(nombreProducto, precioProducto, stockProducto, codigoProducto, fecha, tipoProducto);

                //if (nuevoProducto != null)
                //{
                //    // Preguntar si se desea generar el código de barras
                //    DialogResult result = MessageBox.Show("¿Quieres generar un código de barras?", "Generar código de barras", MessageBoxButtons.YesNo);
                //    if (result == DialogResult.Yes)
                //    {
                //        Bitmap barcodeBitmap = GenerarCodigoBarras(codigoProducto);
                //        ImprimirTicket();
                //    }
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message);
            }
        }

        private void CargarTipoProductos()
        {
            try
            {
                con.LlenarComboBoxTipoProducto(cbTipoProducto);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de productos: " + ex.Message);
            }
        }




    }
}
