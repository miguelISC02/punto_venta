using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using LosToyis.conexion;

namespace LosToyis
{
 

    public partial class caja1 : Form
    {
        private PictureBox pictureBox;
        private consultas con;
        private Productos prod;
        private string fechaProductoSeleccionado = ""; // Variable de clase para almacenar la fecha

        public caja1()
        {
            InitializeComponent();
            con = new consultas();
            this.Load += new EventHandler(caja1_Load);
            btnCobrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCierre.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCVenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCProducto.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            //btnBuscar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtIngresarCodigo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMinimizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            listView1.Anchor = AnchorStyles.Left;
            lblCantidad.Anchor = AnchorStyles.Bottom;
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblCodigo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnInventario.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnProducto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnMas.Anchor = AnchorStyles.Bottom;
            btnRestar.Anchor = AnchorStyles.Bottom;
            label1.Anchor = AnchorStyles.Bottom;
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            //btnCaja1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            //btnCaja2.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            //btnCaja3.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            //btnAcceso1.Anchor = AnchorStyles.Right;
            //btnAcceso2.Anchor = AnchorStyles.Right;
            //btnAcceso3.Anchor = AnchorStyles.Right;
            //btnAcceso4.Anchor = AnchorStyles.Right;
            //btnAcceso5.Anchor = AnchorStyles.Right;
            //btnAcceso6.Anchor = AnchorStyles.Right;
            //btnAcceso7.Anchor = AnchorStyles.Right;
            //btnAcceso8.Anchor = AnchorStyles.Right;
            //btnAcceso9.Anchor = AnchorStyles.Right;
            //btnAcceso10.Anchor = AnchorStyles.Right;
            //btnAcceso11.Anchor = AnchorStyles.Right;
            //btnAcceso12.Anchor = AnchorStyles.Right;
            //btnAcceso13.Anchor = AnchorStyles.Right;
            //btnAcceso14.Anchor = AnchorStyles.Right;
            //btnAcceso15.Anchor = AnchorStyles.Right;
            //btnAcceso16.Anchor = AnchorStyles.Right;
            //btnAcceso17.Anchor = AnchorStyles.Right;
            //btnAcceso18.Anchor = AnchorStyles.Right;
            //btnAcceso19.Anchor = AnchorStyles.Right;
            //btnAcceso20.Anchor = AnchorStyles.Right;
            //btnAcceso21.Anchor = AnchorStyles.Right;
            //lblAccesoDirecto.Anchor = AnchorStyles.Right;
            //btnAgregarAccesoDirecto.Anchor = AnchorStyles.Right;


        }

        private void caja1_Load(object sender, EventArgs e)
        {
             Rectangle screenArea = Screen.PrimaryScreen.WorkingArea;
            this.Size = new Size(screenArea.Width, screenArea.Height);
            this.Location = new Point(0, 0);

            pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

            // Añade el PictureBox al formulario
            this.Controls.Add(pictureBox);

            // Configurar ListView
            listView1.View = View.Details;
            listView1.Columns.Add("Código", 150, HorizontalAlignment.Left);
            listView1.Columns.Add("Descripción", 780, HorizontalAlignment.Left);
            listView1.Columns.Add("Cantidad", 200, HorizontalAlignment.Right);
            listView1.Columns.Add("Precio", 200, HorizontalAlignment.Right);
            listView1.Columns.Add("Total", 200, HorizontalAlignment.Right);
            listView1.Columns.Add("Fecha", 200, HorizontalAlignment.Right);
            listView1.Columns[5].Width = 0; // Esto oculta la primera columna (índice 0)


            int margenSuperior = (int)(this.Height * 0.15); // 10% de altura arriba
            int margenInferior = (int)(this.Height * 0.20); // 10% de altura abajo
            int margenLateral = (int)(this.Width * 0.02);   // 5% de los lados

            listView1.Location = new Point(margenLateral, margenSuperior);
            listView1.Size = new Size(this.Width - (2 * margenLateral), this.Height - (margenSuperior + margenInferior));
            listView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }




        private void btnCaja2_Click(object sender, EventArgs e)
        {
            caja2 cj2 = new caja2();
            cj2.Show();
            this.Hide();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (txtIngresarCodigo.Text == "INGRESA EL CÓDIGO")
            {
                txtIngresarCodigo.Text = "";
                txtIngresarCodigo.ForeColor = Color.Black;
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (txtIngresarCodigo.Text == "")
            {
                txtIngresarCodigo.Text = "INGRESA EL CÓDIGO";
                txtIngresarCodigo.ForeColor = Color.Gray;
            }
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string cod = txtIngresarCodigo.Text.Trim(); // Limpiar espacios

                // Obtener todos los productos con el código ingresado
                var productosDisponibles = con.ObtenerProductosPorCodigo(cod);

                // Verificar si hay productos con este código
                if (productosDisponibles.Count > 0)
                {
                    bool hayStockDisponible = false;

                    foreach (var itemProducto in productosDisponibles)
                    {
                        // Guardamos la fecha del producto seleccionado
                        fechaProductoSeleccionado = itemProducto.Fecha;

                        // Si el producto tiene stock
                        if (itemProducto.Stock > 0)
                        {
                            hayStockDisponible = true;

                            // Verificar si ya está en el ListView
                            bool productoExistente = false;
                            foreach (ListViewItem item in listView1.Items)
                            {
                                if (item.SubItems[0].Text == itemProducto.Codigo)
                                {
                                    // Incrementar cantidad y actualizar total
                                    int cantidad = int.Parse(item.SubItems[2].Text);
                                    cantidad++;
                                    item.SubItems[2].Text = cantidad.ToString();

                                    decimal precioOriginal = (decimal)item.Tag;
                                    decimal total = cantidad * precioOriginal;
                                    item.SubItems[4].Text = total.ToString("F2");

                                    // Actualizar totales
                                    ActualizarTotal();
                                    txtIngresarCodigo.Text = "";

                                    // Reducir stock del lote actual
                                    itemProducto.Stock--;

                                    return; // Salir
                                }
                            }

                            // Si no está en el ListView, agregarlo
                            ListViewItem nuevoItem = new ListViewItem(itemProducto.Codigo);
                            nuevoItem.SubItems.Add(itemProducto.Descripcion);
                            nuevoItem.SubItems.Add("1"); // Cantidad inicial
                            nuevoItem.SubItems.Add(itemProducto.Precio); // Precio unitario


                            if (decimal.TryParse(itemProducto.Precio, out decimal precio))
                            {
                                nuevoItem.SubItems.Add(precio.ToString("F2"));
                                nuevoItem.Tag = precio;
                                listView1.Items.Add(nuevoItem);
                                ActualizarTotal();


                                // Verificación cuando el stock es 1
                                if (itemProducto.Stock == 1)
                                {
                                    if (itemProducto.Tipo == 1 || itemProducto.Tipo == 2)
                                    {
                                        MessageBox.Show($"Este producto pertenece a la fecha de: {itemProducto.Fecha} y solo tiene 1 producto registrado, recuerda actualizarlo.", "Último Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Este producto solo tiene 1 producto registrado, recuerda actualizarlo.", "Último Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Error al convertir el precio.");
                            }
                            nuevoItem.SubItems.Add(itemProducto.Fecha); // Cantidad inicial


                            // Salimos después de agregar el producto
                            break;
                        }
                    }

                    // Si después de recorrer todos los productos ninguno tiene stock
                    if (!hayStockDisponible)
                    {
                        // Producto no registrado
                        DialogResult resultado = MessageBox.Show(
                            "El producto existe pero su stock es 0.¿Deseas registrar más productos?",
                            "Producto con stock 0",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                        if (resultado == DialogResult.Yes)
                        {
                            RedirigirAInventarioProducto();
                        }

                    }
                }
                else
                {
                    // Producto no registrado
                    DialogResult resultado = MessageBox.Show(
                        "El código del producto no está registrado. ¿Desea registrarlo?",
                        "Producto no registrado",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (resultado == DialogResult.Yes)
                    {
                        RedirigirARegistroProducto();
                    }
                }

                // Limpiar el campo de texto
                txtIngresarCodigo.Text = "";
                e.Handled = true;
            }
        }



        private void RedirigirAInventarioProducto()
        {
            // Redirigir al formulario de inventario para agregar más productos
            Inventario formInventario = new Inventario();
            formInventario.ShowDialog(); // Abrir el formulario de inventario
        }

        private void RedirigirARegistroProducto()
        {
            // Redirigir al formulario de registro de productos
            Productos formRegistro = new Productos();
            formRegistro.ShowDialog(); // Abrir el formulario de registro de producto
        }




        private void btnMas_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                int cantidad = int.Parse(selectedItem.SubItems[2].Text);
                cantidad++;
                selectedItem.SubItems[2].Text = cantidad.ToString();

                decimal precioOriginal = (decimal)selectedItem.Tag;
                decimal total = cantidad * precioOriginal;
                selectedItem.SubItems[4].Text = total.ToString();
                ActualizarTotal();
                ActualizarCantidad();
            }
            else
            {
                MessageBox.Show("Seleccione un producto para aumentar la cantidad.");
            }
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                int cantidad = int.Parse(selectedItem.SubItems[2].Text);
                if (cantidad > 1)
                {
                    cantidad--;
                    selectedItem.SubItems[2].Text = cantidad.ToString();

                    decimal precioOriginal = (decimal)selectedItem.Tag;
                    decimal total = cantidad * precioOriginal;
                    selectedItem.SubItems[4].Text = total.ToString();
                    ActualizarTotal();
                    ActualizarCantidad();
                }
                else
                {
                    MessageBox.Show("La cantidad no puede ser menor a 1.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto para reducir la cantidad.");
            }
        }

        private void btnCProducto_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
                ActualizarTotal();
            }
            else
            {
                MessageBox.Show("Seleccione un producto para eliminar.");
            }
        }

        private void btnCVenta_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 0)
            {

                listView1.Items.Clear();
                ActualizarTotal();
            }
            else
            {
                MessageBox.Show("No hay ningún producto.");
            }
        }
        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (ListViewItem item in listView1.Items)
            {
                decimal itemTotal;
                if (decimal.TryParse(item.SubItems[4].Text, out itemTotal))
                {
                    total += itemTotal;
                }
            }
            lblTotal.Text = $"{total:F2}";
        }
        private void ActualizarCantidad()
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                lblCantidad.Text = $"{selectedItem.SubItems[2].Text}";
            }
            else
            {
                lblCantidad.Text = "0";
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarCantidad();
        }

        private void btnProducto_Click(object sender, EventArgs e)
        {
            Productos producto = new Productos();
            producto.Show();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            Inventario inventario = new Inventario();
            inventario.Show();
        }

        private void lblSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿SEGURO QUE QUIERES CERRAR LA CAJA?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resultado == DialogResult.Yes)
            {
                Environment.Exit(0); // Cierra la aplicación
            }
        }


        private void lblMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count == 0)
            {
                MessageBox.Show("No hay productos para cobrar");
                return;
            }

            try
            {
                float totalVenta = 0;
                List<string[]> productosVendidos = new List<string[]>();
                consultas consultaDB = new consultas();

                foreach (ListViewItem item in listView1.Items)
                {
                    string codigoProducto = item.SubItems[0].Text;
                    string producto = item.SubItems[1].Text;       // Nombre del productoa
                    string cantidad = item.SubItems[2].Text;
                    string fecha= item.SubItems[5].Text;
                    string totalPorProducto = item.SubItems[4].Text;


                    if (float.TryParse(totalPorProducto, out float totalProducto))
                    {
                        totalVenta += totalProducto;
                    }
                    // Obtener el ID del producto usando código y fecha almacenada en la variable de clase
                    int? idProducto = consultaDB.ObtenerIdProductoPorCodigoYFecha(codigoProducto, fecha);
                    if (idProducto != -1)
                    {
                        int cantidadVendida = int.Parse(cantidad);
                        productosVendidos.Add(new string[] { idProducto.ToString(), producto, cantidad, totalPorProducto });
                    }
                    else
                    {
                        MessageBox.Show($"No se encontró el producto con código {codigoProducto} y fecha {fecha}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                Pago formPago = new Pago(this);
                formPago.ProductosVendidos = productosVendidos;
                formPago.TotalVenta = totalVenta.ToString("F2");
                formPago.MostrarVenta();
                formPago.ShowDialog();
                ActualizarTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la venta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        public void LimpiarDataViewYTotal()
        {
            listView1.Items.Clear(); // Limpia todas las filas del DataGridView
            lblTotal.Text = "0.00"; // Reinicia el total a 0
        }

        public void LimpiarCantidad()
        {
            lblCantidad.Text = "1";
        }



        private void btnVenta_Click(object sender, EventArgs e)
        {
            if (datos_User.GetUserType() != 1)  // Verifica si el tipo de usuario no es 1
            {
                DialogResult resultado = MessageBox.Show(
                    "No tienes acceso a la venta. ¿Deseas verla?",
                    "Acceso denegado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (resultado == DialogResult.Yes)
                {
                    Validacion val = new Validacion();
                    val.Show(); // Abre la ventana de Validación
                }

                return; // Evita la apertura automática si no se confirma
            }

            // Verificar si hay ventas registradas
            bool hayVentas = VerificarVentas();  // Llama a la función que valida si hay ventas

            if (!hayVentas)
            {
                MessageBox.Show("No hay ventas registradas", "No hay ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;  // No abre la ventana de ventas si no hay ventas
            }

            // Si el tipo de usuario es 1 y hay ventas, abre la ventana de Venta
            Venta ven = new Venta();
            ven.Show();
        }

        // Función para verificar si hay ventas registradas
        private bool VerificarVentas()
        {
            consultas con = new consultas();

            // Llama al método ObtenerVenta para obtener las ventas
            DataTable ventas = con.ObtenerVenta();

            // Si el DataTable está vacío, significa que no hay ventas
            return ventas.Rows.Count > 0;
        }



        private void btnCierre_Click(object sender, EventArgs e)
        {
            if (datos_User.GetUserType() != 1)  // Verifica si el tipo de usuario no es 1
            {
                MessageBox.Show("No tienes acceso a la ventana de Corte.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Evita la apertura de la ventana
            }

            Corte cut = new Corte();
            cut.Show();
        }

        private void btnProductoPerecedero_Click(object sender, EventArgs e)
        {
            ProductoPerecedero productoPerecedero = new ProductoPerecedero();
            productoPerecedero.Show();
        }

        private void btnVentaPerecedero_Click(object sender, EventArgs e)
        {
            PerecederoVenta pereVenta = new PerecederoVenta();  
            pereVenta.Show();
        }



    }
    public class ProductoInfo
    {
        public string Precio { get; set; }
        public string Fecha { get; set; }
    }
}
