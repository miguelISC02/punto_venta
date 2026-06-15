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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LosToyis
{
    public partial class PerecederoVenta : Form
    {
        consultas con = new consultas();

        public PerecederoVenta()
        {
            InitializeComponent();
            con = new consultas();
            lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Top;
            lblMinimizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
           
        }




        private void PerecederoVenta_Load(object sender, EventArgs e)
        {
            // Configuración de la ventana
            Rectangle screenArea = Screen.PrimaryScreen.WorkingArea;
            this.Size = new Size(screenArea.Width, screenArea.Height);
            this.Location = new Point(0, 0);

            int margenSuperior = (int)(this.Height * 0.08); // 10% de altura arriba
            int margenInferior = (int)(this.Height * 0.10); // 10% de altura abajo
            int margenLateral = (int)(this.Width * 0.02);   // 5% de los lados

            dataSelectPerecedero.Location = new Point(margenLateral, margenSuperior);
            dataSelectPerecedero.Size = new Size(this.Width - (2 * margenLateral), this.Height - (margenSuperior + margenInferior));
            dataSelectPerecedero.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataSelectPerecedero.CellEndEdit += dataSelectPerecedero_CellEndEdit;

            // Llamamos al método ObtenerVenta y cargamos los datos en el DataGridView
            CargarProductos();
        }



        public void CargarProductos()
        {
            consultas con = new consultas();

            // Obtener los productos con estado "VENDIDO" y idTipoProducto 1 o 2
            DataTable dtVentas = con.ObtenerProductoPerecederoFiltrado("", new int[] { 1, 2 });

            // Crear una nueva tabla para dividir los productos por unidad
            DataTable dtProcesado = new DataTable();
            dtProcesado.Columns.Add("codigo", typeof(string));
            dtProcesado.Columns.Add("descripcion", typeof(string));
            dtProcesado.Columns.Add("cantidad", typeof(int)); // Siempre será 1
            dtProcesado.Columns.Add("precio", typeof(decimal));
            dtProcesado.Columns.Add("Fecha de ingreso", typeof(DateTime)); // Cambio a DateTime
            dtProcesado.Columns.Add("Fecha de venta", typeof(DateTime)); // Cambio a DateTime
            dtProcesado.Columns.Add("estatus", typeof(string));

            foreach (DataRow row in dtVentas.Rows)
            {
                int cantidad = row["cantidad"] != DBNull.Value ? Convert.ToInt32(row["cantidad"]) : 1; // Si es NULL, toma 1
                DateTime fechaIngreso = row["fecha"] != DBNull.Value ? Convert.ToDateTime(row["fecha"]) : DateTime.MinValue; // Aseguramos que sea DateTime
                DateTime fechaVenta = row["venta_fecha"] != DBNull.Value ? Convert.ToDateTime(row["venta_fecha"]) : DateTime.MinValue; // Aseguramos que sea DateTime

                string estatus = row["estatus"] != DBNull.Value ? row["estatus"].ToString() : "N/A";

                // Llamamos al método ObtenerPrecioPorCodigoFecha para obtener el precio
                decimal precioUnitario = con.ObtenerPrecioPorCodigoFecha(row["codigo"].ToString(), fechaIngreso);

                // Agregar una fila por cada unidad vendida
                for (int i = 0; i < cantidad; i++)
                {
                    dtProcesado.Rows.Add(
                        row["codigo"].ToString(),
                        row["descripcion"].ToString(),
                        1, // Ahora siempre será 1, sin importar la cantidad original
                        precioUnitario, // Asignamos el precio obtenido
                        fechaIngreso,  // Guardamos la fecha como DateTime
                        fechaVenta,    // Guardamos la fecha como DateTime
                        estatus
                    );
                }
            }

            // Asignar los datos procesados al DataGridView
            dataSelectPerecedero.DataSource = dtProcesado;

            // Ajustar el tamaño de las columnas
            dataSelectPerecedero.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dataSelectPerecedero.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataSelectPerecedero.ReadOnly = true;
            dataSelectPerecedero.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataSelectPerecedero.AllowUserToResizeColumns = false;
            dataSelectPerecedero.AllowUserToResizeRows = false;
        }






        private void lblSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;

        }


        //private void btnEliminar_Click(object sender, EventArgs e)
        //{
        //    // Verificar si hay alguna fila seleccionada en el DataGridView
        //    if (dataSelectPerecedero.SelectedRows.Count > 0)
        //    {
        //        // Obtener la fila seleccionada
        //        DataGridViewRow filaSeleccionada = dataSelectPerecedero.SelectedRows[0];

        //        // Obtener el código del producto (asumiendo que "codigo" es la columna que identifica el producto)
        //        int codigo = Convert.ToInt32(filaSeleccionada.Cells["codigo"].Value);

        //        // Mostrar un mensaje de confirmación
        //        DialogResult resultado = MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmación",
        //                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        //        if (resultado == DialogResult.Yes)
        //        {

        //            int idCodigo = con.ObtenerIdProductoPorCodigo(codigo.ToString());
        //            // Llamar a un método para actualizar el estatus a "ELIMINADO" en la base de datos
        //            bool exito = con.ActualizarEstatusProducto(idCodigo, "ELIMINADO");

        //            if (exito)
        //            {
        //                MessageBox.Show("El producto ha sido marcado como ELIMINADO.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

        //                // Recargar los productos para reflejar el cambio
        //                CargarProductos();
        //            }
        //            else
        //            {
        //                MessageBox.Show("Hubo un error al intentar eliminar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Por favor, seleccione un producto para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    }
        //}


        private void dataSelectPerecedero_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Obtener la fila editada
            DataGridViewRow filaEditada = dataSelectPerecedero.Rows[e.RowIndex];

            // Obtener valores editados
            int codigo = Convert.ToInt32(filaEditada.Cells["codigo"].Value);
            string descripcion = filaEditada.Cells["descripcion"].Value.ToString();
            int cantidad = Convert.ToInt32(filaEditada.Cells["cantidad"].Value);
            decimal precio = Convert.ToDecimal(filaEditada.Cells["precio"].Value);
            string fechaInicial = filaEditada.Cells["fecha_inicial"].Value.ToString();
            string fechaFinal = filaEditada.Cells["fecha_final"].Value.ToString();

            // Confirmar cambios
            DialogResult resultado = MessageBox.Show("¿Está seguro de guardar los cambios?", "Confirmación",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // Llamar método para actualizar en la base de datos
                if (con.ActualizarProducto(codigo, descripcion, cantidad, precio, fechaInicial, fechaFinal))
                {
                    MessageBox.Show("Los cambios han sido guardados correctamente.", "Actualización Exitosa",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al actualizar los datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Cancelar edición y recargar datos originales
                CargarProductos();
            }
        }

        private void dataSelectPerecedero_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        public DateTime FechaInicial
        {
            get
            {
                if (dataSelectPerecedero.SelectedRows.Count > 0)
                {
                    return Convert.ToDateTime(dataSelectPerecedero.SelectedRows[0].Cells["fecha_inicial"].Value);
                }
                return DateTime.MinValue; // Retorna un valor por defecto si no hay selección
            }
            set
            {
                if (dataSelectPerecedero.SelectedRows.Count > 0)
                {
                    dataSelectPerecedero.SelectedRows[0].Cells["fecha_inicial"].Value = value.ToString("yyyy-MM-dd");
                }
            }
        }

    }



}
