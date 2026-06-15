using System;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LosToyis.conexion;
using MySql.Data.MySqlClient;

namespace LosToyis
{
    public partial class PagoPerecedero : Form
    {
        private PerecederoVenta perecederoVenta;
        private consultas consulta = new consultas(); // Instancia de la clase consultas
        private int codigoProducto; // Variable para almacenar el código del producto
        private PrintDocument printDocument;
        private List<(string descripcion, int cantidad, decimal precio)> productosVendidos = new List<(string, int, decimal)>();
    
        public string TotalVenta { get; set; }


        public PagoPerecedero(PerecederoVenta perventa, string descripcion, int cantidad, decimal precio, int codigo, string estatus)
        {
            InitializeComponent();
            perecederoVenta = perventa;
            codigoProducto = codigo; // Asignar el código del producto

            // Agregar el producto seleccionado al DataGridView
            MostrarVenta(descripcion, cantidad, precio);
        }
        // Método para imprimir el ticket
     


        public void MostrarVenta(string descripcion, int cantidad, decimal precio)
        {
            if (dgvVenta.ColumnCount == 0)
            {
                dgvVenta.ColumnCount = 3;
                dgvVenta.Columns[0].Name = "Producto";
                dgvVenta.Columns[1].Name = "Cantidad";
                dgvVenta.Columns[2].Name = "Precio";

                dgvVenta.ReadOnly = true;
                dgvVenta.AllowUserToAddRows = false;
                dgvVenta.AllowUserToDeleteRows = false;
                dgvVenta.AllowUserToOrderColumns = false;
                dgvVenta.RowHeadersVisible = false;
                dgvVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            dgvVenta.Rows.Clear();
            dgvVenta.Rows.Add(descripcion, cantidad, precio);
            lblTotal.Text = $" {precio}";

            // Agregar producto a la lista de productos vendidos
            productosVendidos.Add((descripcion, cantidad, precio));
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPago.Text))
            {
                MessageBox.Show("Debe ingresar un monto de pago.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPago.Text, out decimal pago))
            {
                MessageBox.Show("Ingrese un monto válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal total = Convert.ToDecimal(lblTotal.Text, System.Globalization.CultureInfo.CurrentCulture);
            if (pago < total)
            {
                MessageBox.Show("El pago es insuficiente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dgvVenta.Rows.Count > 0)
            {
                string descripcion = dgvVenta.Rows[0].Cells["Producto"].Value.ToString();
                int cantidad = Convert.ToInt32(dgvVenta.Rows[0].Cells["Cantidad"].Value);
                decimal precio = Convert.ToDecimal(dgvVenta.Rows[0].Cells["Precio"].Value);
                string nombreUsuario = datos_User.getUser();
                int idUsuario = int.Parse(consulta.ObtenerIdUsuario(nombreUsuario));
                int codigoProductoPerecedero = consulta.ObtenerIdProductoPerecederoPorCodigo(codigoProducto);
                string fechaCobro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Obtener la fecha inicial desde perecederoVenta
                DateTime fechaEsperada = perecederoVenta.FechaInicial;

                // Obtener el último ID del producto perecedero con la fecha esperada
                int idProducto = consulta.ObtenerUltimoProductoPorCodigo(codigoProducto.ToString(), fechaEsperada);

                if (idProducto == -1)
                {
                    MessageBox.Show("No se encontró el producto o la fecha no coincide.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idVenta = consulta.AgregarVentaPercedero(fechaCobro, idUsuario, total.ToString(), codigoProductoPerecedero);

                if (idVenta > 0)
                {
                    // Actualizar el estado del producto usando el ID obtenido
                    bool exito = consulta.ActualizarEstadoProducto(idProducto, "Vendido");

                    if (!exito)
                    {
                        MessageBox.Show("No se pudo actualizar el estado del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    MessageBox.Show("Venta registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    consulta.AgregarDetalleVentaPerecedero(idVenta, codigoProductoPerecedero.ToString(), cantidad.ToString(), precio.ToString());

                    // 🚀 **Lógica para restar 1 a la cantidad** 🚀
                    if (cantidad > 0)
                    {
                        cantidad--; // Restar 1 a la cantidad en la vista
                        dgvVenta.Rows[0].Cells["Cantidad"].Value = cantidad;

                        // Restar 1 a la cantidad en la base de datos
                        consulta.RestarCantidadProducto(codigoProductoPerecedero, 1);
                    }

                    perecederoVenta.CargarProductos();
                    this.Close();
                }
            }
        }



        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPago_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPago.Text, out decimal cantidadIngresada))
            {
                if (decimal.TryParse(lblTotal.Text, System.Globalization.NumberStyles.Currency, null, out decimal totalVenta))
                {
                    decimal cambio = cantidadIngresada - totalVenta;
                    lblCambio.Text = cambio >= 0 ? cambio.ToString() : "Falta dinero";
                }
            }
            else
            {
                lblCambio.Text = "Ingrese un monto válido";
            }
        }
      

        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvVenta.Rows)
            {
                if (row.Cells["Cantidad"].Value != null && row.Cells["Precio"].Value != null)
                {
                    int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                    decimal precio = Convert.ToDecimal(row.Cells["Precio"].Value);
                    total += cantidad * precio;
                }
            }

            lblTotal.Text = total.ToString(); // Formato moneda
        }
    }
}
