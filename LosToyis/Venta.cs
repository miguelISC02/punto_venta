using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using LosToyis.conexion;

namespace LosToyis
{
    public partial class Venta : Form
    {
        private consultas _consultas; // Instancia de la clase donde está el método ObtenerVenta

        public Venta()
        {
            InitializeComponent();
            _consultas = new consultas(); // Crear la instancia de la clase consultas
            this.Load += new EventHandler(Venta_Load);
            lblVenta.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalCantidad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        }

        private void Venta_Load(object sender, EventArgs e)
        {
            // Configuración de la ventana
            Rectangle screenArea = Screen.PrimaryScreen.WorkingArea;
            this.Size = new Size(screenArea.Width, screenArea.Height);
            this.Location = new Point(0, 0);

            int margenSuperior = (int)(this.Height * 0.08); // 10% de altura arriba
            int margenInferior = (int)(this.Height * 0.10); // 10% de altura abajo
            int margenLateral = (int)(this.Width * 0.02);   // 5% de los lados

            dataVenta.Location = new Point(margenLateral, margenSuperior);
            dataVenta.Size = new Size(this.Width - (2 * margenLateral), this.Height - (margenSuperior + margenInferior));
            dataVenta.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Llamamos al método ObtenerVenta y cargamos los datos en el DataGridView
            CargarVentas();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Método para cargar las ventas y productos en el DataGridView
        private void CargarVentas()
        {
            // Obtener los datos de las ventas desde la clase consultas
            DataTable dtVentas = _consultas.ObtenerVenta();

            // Asignar los datos al DataGridView
            if (dtVentas.Rows.Count > 0)
            {
                dataVenta.DataSource = dtVentas;

                // Ajustar el tamaño de las columnas para que ocupen todo el espacio disponible
                dataVenta.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dataVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Bloquear la edición de las celdas
                dataVenta.ReadOnly = true;

                // Deshabilitar la selección de celdas si no quieres que se puedan seleccionar
                dataVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                // Opcional: Hacer que no se puedan cambiar el tamaño de las columnas
                dataVenta.AllowUserToResizeColumns = false;

                // Opcional: Hacer que no se puedan cambiar el tamaño de las filas
                dataVenta.AllowUserToResizeRows = false;

                // Calcular el total
                CalcularTotal();
            }
            else
            {
                MessageBox.Show("No se encontraron ventas.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CalcularTotal()
        {
            float total = 0;

            // Recorremos cada fila del DataGridView
            foreach (DataGridViewRow row in dataVenta.Rows)
            {
                // Verificamos si la columna 'total' tiene un valor
                if (row.Cells["total"].Value != null)
                {
                    // Sumar el valor de la columna 'total'
                    if (float.TryParse(row.Cells["total"].Value.ToString(), out float totalProducto))
                    {
                        total += totalProducto;
                    }
                }
            }

            // Mostrar el total en lblTotal
            lblTotalCantidad.Text = total.ToString(); // 'C2' para formato de moneda
        }

    }
}
