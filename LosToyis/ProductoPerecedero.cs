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

namespace LosToyis
{


    public partial class ProductoPerecedero : Form
    {

        public DataGridViewRow FilaSeleccionada { get; private set; }

        public ProductoPerecedero()
        {
            InitializeComponent();
            this.Load += new EventHandler(ProductoPerecedero_Load);
            dataSelectPerecedero.CellClick += dataSelectPerecedero_CellClick;
            btnAjustar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Top;  
            lblSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void ProductoPerecedero_Load(object sender, EventArgs e)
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

        private void lblSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void CargarProductos()
        {
            consultas con = new consultas();

            // Obtener los productos con estado "VENDIDO" y idTipoProducto 1 o 2
            DataTable dtVentas = con.ObtenerProductosConStock(new int[] { 1, 2 });

            // Crear una nueva tabla para dividir los productos por unidad
            DataTable dtProcesado = new DataTable();
            dtProcesado.Columns.Add("codigo", typeof(string));
            dtProcesado.Columns.Add("tipo_descripcion", typeof(string));
            dtProcesado.Columns.Add("Fecha de ingreso", typeof(string));
            dtProcesado.Columns.Add("Descripcion", typeof(string));
            dtProcesado.Columns.Add("precio", typeof(decimal));
            dtProcesado.Columns.Add("stock", typeof(int));
            //dtProcesado.Columns.Add("estatus", typeof(string));

            // Procesar cada fila para crear una unidad por cada cantidad de producto
            foreach (DataRow row in dtVentas.Rows)
            {


                dtProcesado.Rows.Add(
                    row["codigo"].ToString(),
                    row["tipo_descripcion"].ToString(),
                    row["fecha"].ToString(),
                    row["descripcion"].ToString(),
                    row["precio"].ToString(),
                    row["stock"].ToString()
                );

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

        private void dataSelectPerecedero_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            consultas con = new consultas();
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

        private void btnAjustar_Click(object sender, EventArgs e)
        {
            // Verificar si hay una fila seleccionada
            if (dataSelectPerecedero.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto antes de continuar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener la primera fila seleccionada
            DataGridViewRow filaSeleccionada = dataSelectPerecedero.SelectedRows[0];

            // Obtener el valor de la primera columna (codigo)
            string codigo = filaSeleccionada.Cells["codigo"].Value.ToString();

            // Imprimir en un MessageBox
            //MessageBox.Show("Código seleccionado: " + codigo, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Asignar la fila seleccionada a la propiedad FilaSeleccionada
            FilaSeleccionada = filaSeleccionada;

            // Pasar la instancia actual de ProductoPerecedero a CambiarEstatus
            CambiarEstatus cambiarEstatusForm = new CambiarEstatus(this);
            cambiarEstatusForm.ShowDialog();
        }



        private void dataSelectPerecedero_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica que se haya hecho clic en una fila válida
            if (e.RowIndex >= 0)
            {
                // Asigna la fila seleccionada a la propiedad FilaSeleccionada
                FilaSeleccionada = dataSelectPerecedero.Rows[e.RowIndex];
            }
        }

    }
}
