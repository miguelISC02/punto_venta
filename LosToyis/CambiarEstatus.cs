using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LosToyis.conexion;

namespace LosToyis
{
    public partial class CambiarEstatus : Form
    {
        private ProductoPerecedero _productoPerecedero;

        public CambiarEstatus(ProductoPerecedero productoPerecedero)
        {
            InitializeComponent();
            _productoPerecedero = productoPerecedero;

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            consultas con = new consultas();

            // Obtener datos del usuario y la fecha actual
            string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string usuario = datos_User.getUser();
            string idUsuario = con.ObtenerIdUsuario(usuario);
            string total = "0";
            string cantidad = "1";
            string estatus = txtEstatus.Text.Trim(); // Eliminar espacios en blanco

            // Validar si el txtEstatus está vacío
            if (string.IsNullOrEmpty(estatus))
            {
                MessageBox.Show("Debe ingresar un estatus antes de continuar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar si hay una fila seleccionada
            if (_productoPerecedero.FilaSeleccionada == null)
            {
                MessageBox.Show("No se ha seleccionado un producto válido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Obtener el código del producto desde la celda seleccionada
                string codigoProducto = _productoPerecedero.FilaSeleccionada.Cells[0].Value.ToString();

                // Convertir a entero
                string codigoProductoInt = codigoProducto;

                // Obtener la fecha de ingreso desde la celda seleccionada
                object fechaIngresoObj = _productoPerecedero.FilaSeleccionada.Cells[2].Value;
                string fechaIngresoFormateada = null;

                if (fechaIngresoObj != null && DateTime.TryParse(fechaIngresoObj.ToString(), out DateTime fechaIngreso))
                {
                    // Formatear la fecha al formato correcto
                    fechaIngresoFormateada = fechaIngreso.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    MessageBox.Show("La fecha de ingreso no tiene un formato válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Llamar al método con la fecha corregida
                int? idProducto = con.ObtenerIdProductoPorCodigoYFecha(codigoProductoInt.ToString(), fechaIngresoFormateada);


                if (!idProducto.HasValue)
                {
                    MessageBox.Show("No se pudo obtener el ID del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Registrar la venta en la base de datos
                int idVenta = con.AgregarVenta(fecha, idUsuario, total, estatus);

                if (idVenta > 0)
                {
                    // Agregar detalle de la venta
                    con.AgregarDetalleVenta(idVenta, idProducto.ToString(), cantidad, total);

                    // Restar stock del producto
                    con.RestarStock(codigoProductoInt, fechaIngresoFormateada);

                    // Mostrar mensaje de éxito y cerrar el formulario después de hacer clic en "Aceptar"
                    MessageBox.Show("El estatus ha sido modificado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al registrar la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar la venta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }









        private void CambiarEstatus_Load(object sender, EventArgs e)
        {
            if (_productoPerecedero.FilaSeleccionada == null)
            {
                MessageBox.Show("NO SE ENCONTRÓ NINGÚN PRODUCTO PARA MODIFICAR.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); // Cierra el formulario si no hay productos
                return;
            }

            // Acceder a los datos de la fila seleccionada
            DataGridViewRow fila = _productoPerecedero.FilaSeleccionada;

            // Verificar si los datos están vacíos o nulos
            if (fila.Cells["codigo"].Value == null ||
                fila.Cells["tipo_descripcion"].Value == null ||
                fila.Cells["Fecha de ingreso"].Value == null ||
                fila.Cells["Descripcion"].Value == null ||
                fila.Cells["precio"].Value == null ||
                fila.Cells["stock"].Value == null)
            {
                MessageBox.Show("NO SE ENCONTRÓ NINGÚN PRODUCTO PARA MODIFICAR.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); // Cierra el formulario si no hay datos válidos
                return;
            }

            string idProducto = fila.Cells["codigo"].Value.ToString();
            string tipoDescripcion = fila.Cells["tipo_descripcion"].Value.ToString();
            string fechaIngreso = fila.Cells["Fecha de ingreso"].Value.ToString();
            string descripcion = fila.Cells["Descripcion"].Value.ToString();
            decimal precio = Convert.ToDecimal(fila.Cells["precio"].Value);
            int stock = Convert.ToInt32(fila.Cells["stock"].Value);
        }

        private void CambiarEstatus_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Llamar al método de actualización cuando el formulario se cierre
            _productoPerecedero.CargarProductos();
        }

        private void lblSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
