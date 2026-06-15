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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using LosToyis.conexion;

namespace LosToyis
{
    public partial class Inventario : Form
    {
        private consultas con;
        public Inventario()
        {
            InitializeComponent();
            con = new consultas();
            txtCodigo.KeyDown += new KeyEventHandler(txtCodigo_KeyDown);
            ConfigureDataGridView();

            lblSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMinimizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbltitulo.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        }
        private void ConfigureDataGridView()
        {
            dataInventario.ColumnCount = 4;
            dataInventario.Columns[0].Name = "Código";
            dataInventario.Columns[1].Name = "Descripción";
            dataInventario.Columns[2].Name = "Nuevo precio";
            dataInventario.Columns[3].Name = "Cantidad de entrada";

            dataInventario.AllowUserToAddRows = false; // No permitir agregar filas manualmente
            dataInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Inventario_Load(object sender, EventArgs e)
        {
            Rectangle screenArea = Screen.PrimaryScreen.WorkingArea;
            this.Size = new Size(screenArea.Width, screenArea.Height);
            this.Location = new Point(0, 0);


            int margenSuperior = (int)(this.Height * 0.15); // 10% de altura arriba
            int margenInferior = (int)(this.Height * 0.20); // 10% de altura abajo
            int margenLateral = (int)(this.Width * 0.02);   // 5% de los lados

            dataInventario.Location = new Point(margenLateral, margenSuperior);
            dataInventario.Size = new Size(this.Width - (2 * margenLateral), this.Height - (margenSuperior + margenInferior));
            dataInventario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;


        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Verifica si hay datos en la tabla antes de continuar
            if (dataInventario.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en la tabla para actualizar.");
                return; // Sale del método sin ejecutar la actualización
            }

            bool todosActualizados = true;

            foreach (DataGridViewRow row in dataInventario.Rows)
            {
                // Ignora la fila nueva si no tiene datos en la primera columna
                if (row.IsNewRow) continue;

                // Obtener los valores de la fila
                string codigo = row.Cells[0].Value?.ToString();
                string descripcion = row.Cells[1].Value?.ToString();
                string precio = row.Cells[2].Value?.ToString();
                string stock = row.Cells[3].Value?.ToString();

                // Verifica que los valores no sean nulos o vacíos antes de actualizar
                if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(descripcion) ||
                    string.IsNullOrWhiteSpace(precio) || string.IsNullOrWhiteSpace(stock))
                {
                    MessageBox.Show("Algunas filas contienen datos incompletos. Verifique antes de actualizar.");
                    return; // Sale del método para evitar errores
                }

                // Obtener el tipo de producto desde la base de datos
                string tipoProducto = con.ObtenerTipoProducto(codigo);

                // Obtener la fecha de ingreso del producto desde la base de datos
                string fechaIngresoProducto = con.ObtenerFechaIngreso(codigo);

                if (!string.IsNullOrEmpty(fechaIngresoProducto))
                {
                    try
                    {
                        // Convertir la fecha obtenida a DateTime
                        DateTime fechaIngreso = DateTime.Parse(fechaIngresoProducto);
                        int diaIngreso = fechaIngreso.Day; // Día del mes de la fecha en BD

                        // Obtener el día actual del sistema
                        int diaActual = DateTime.Now.Day;

                        // Validación de lógica de actualización
                        if (diaIngreso == diaActual)
                        {
                            // Si el día de ingreso es el mismo que el día actual, actualizar producto
                            bool actualizado = con.ActualizarProducto(codigo, fechaIngreso.ToString("yyyy-MM-dd HH:mm:ss"), descripcion, precio, stock);

                            if (!actualizado)
                            {
                                todosActualizados = false;
                                MessageBox.Show($"No se pudo actualizar el producto con código: {codigo}");
                            }
                        }
                        else
                        {
                            // Si el día no coincide, ingresar nuevo lote
                            bool ingresado = con.IngresarNuevoLoteProducto(codigo, descripcion, decimal.Parse(precio), int.Parse(stock), tipoProducto);

                            if (!ingresado)
                            {
                                todosActualizados = false;
                                MessageBox.Show($"No se pudo ingresar el nuevo lote para el producto con código: {codigo}");
                            }
                        }

                        // Si el tipo de producto no es 1 ni 2, ejecutar ActualizarProductoNormal
                        if (tipoProducto != "1" && tipoProducto != "2")
                        {
                            bool actualizadoNormal = con.ActualizarProductoNormal(codigo, descripcion, precio, stock);

                            if (!actualizadoNormal)
                            {
                                todosActualizados = false;
                                MessageBox.Show($"No se pudo actualizar el producto normal con código: {codigo}");
                            }
                        }
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show($"La fecha de ingreso del producto con código {codigo} tiene un formato incorrecto.");
                    }
                }
                else
                {
                    MessageBox.Show("La fecha de ingreso no está disponible para el producto con código: " + codigo);
                }
            }

            LimpiarDataViewYTotal();

            if (todosActualizados)
            {
                MessageBox.Show("Todos los productos se actualizaron exitosamente.");
            }
        }





        public void LimpiarDataViewYTotal()
        {
            dataInventario.Rows.Clear();
        }


        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string cod = txtCodigo.Text;
                var producto = con.ObtenerCodigo(cod);

                if (producto != null)
                {
                    // Verifica si ya existe una fila con el mismo código
                    bool exists = dataInventario.Rows.Cast<DataGridViewRow>()
                        .Any(row => row.Cells[0].Value?.ToString() == producto.IdProducto);

                    if (!exists)
                    {
                        dataInventario.Rows.Add(producto.IdProducto, producto.Descripcion, producto.Precio, "0"); // Asigna un valor inicial para la cantidad de entrada
                    }
                    else
                    {
                        MessageBox.Show("El producto ya está en el DataGridView.");
                    }
                }
                else
                {
                    // Mostrar mensaje y preguntar si desea agregar el producto
                    DialogResult result = MessageBox.Show("El código no se encontró. ¿Deseas agregarlo?", "Código no encontrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // Lógica para agregar nuevo producto (puedes abrir un formulario o realizar otra acción)
                        Productos prod = new Productos();
                        prod.Show();
                    }
                }

                e.Handled = true;
                e.SuppressKeyPress = true; // Previene el sonido de beep
            }

        }
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Obtener los datos de la fila y columna modificada
                DataGridViewRow row = dataInventario.Rows[e.RowIndex];
                string codigo = row.Cells[0].Value?.ToString();
                string descripcion = row.Cells[1].Value?.ToString();
                string precio = row.Cells[2].Value?.ToString();
                string stock = row.Cells[3].Value?.ToString();

            }
        }


        private void btnEntradas_Click(object sender, EventArgs e)
        {

        }

        private void lblSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;

        }
    }
}
