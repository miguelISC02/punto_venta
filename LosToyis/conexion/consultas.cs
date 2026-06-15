using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ZXing;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace LosToyis.conexion
{

   
    public class Venta
    {
        public string Fecha { get; set; }
        public int IdUsuario { get; set; }
        public int IdProducto{ get; set; }
        public decimal Total { get; set; }
        public decimal Costo { get; set; }


    }

    internal class consultas
    {
        private conexionBD mconexion;

        public bool inicioSesion(string numeroIdentificador, string contrasena)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection conexion = mconexion.GetConexion())
                {
                    if (conexion != null)
                    {
                        string consulta = @"SELECT idTipo, nombre, password FROM usuario WHERE nombre = @NumeroIdentificador AND password = @Password";
                        using (MySqlCommand mysqlcomand = new MySqlCommand(consulta, conexion))
                        {
                            mysqlcomand.Parameters.AddWithValue("@NumeroIdentificador", numeroIdentificador);
                            mysqlcomand.Parameters.AddWithValue("@Password", contrasena);

                            using (MySqlDataReader reader = mysqlcomand.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int tipoUsuarioId = Convert.ToInt32(reader["idTipo"]);
                                    string nombreUsuario = reader["nombre"].ToString();
                                    string passwordDB = reader["password"].ToString();


                                    datos_User.SetUserType(tipoUsuarioId);
                                    datos_User.SetUser(nombreUsuario);

                                    return true; // Login exitoso
                                }
                                else
                                {
                                    MessageBox.Show("Número identificador o contraseña incorrectos.", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error al conectar a la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar iniciar sesión. " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }


        public bool ValidarAccesoTipo1(string numeroIdentificador, string contrasena)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection conexion = mconexion.GetConexion())
                {
                    if (conexion != null)
                    {
                        // Consulta para obtener idTipo, nombre y contraseña del usuario
                        string consulta = @"SELECT idTipo, nombre, password FROM usuario WHERE nombre = @NumeroIdentificador AND password = @Password";

                        using (MySqlCommand mysqlcomand = new MySqlCommand(consulta, conexion))
                        {
                            mysqlcomand.Parameters.AddWithValue("@NumeroIdentificador", numeroIdentificador);
                            mysqlcomand.Parameters.AddWithValue("@Password", contrasena);

                            using (MySqlDataReader reader = mysqlcomand.ExecuteReader())
                            {
                                if (reader.Read()) // Si el usuario existe
                                {
                                    // Obtener los valores de la consulta
                                    int tipoUsuarioId = Convert.ToInt32(reader["idTipo"]);
                                    string nombreUsuario = reader["nombre"].ToString();
                                    string passwordDB = reader["password"].ToString();

                                    // Validar que el tipo de usuario sea 1
                                    if (tipoUsuarioId != 1)
                                    {
                                        MessageBox.Show("Acceso denegado. Solo los usuarios con tipo 1 tienen acceso.", "Acceso no autorizado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        return false; // No permite el acceso si el tipo de usuario no es 1
                                    }

                                    // Si el usuario tiene tipo 1, retorna verdadero para permitir el acceso
                                    MessageBox.Show($"Bienvenido {nombreUsuario}, acceso permitido.", "Acceso autorizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return true; // Acceso permitido
                                }
                                else
                                {
                                    MessageBox.Show("Número identificador o contraseña incorrectos. Por favor, verifica tus credenciales.", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error al conectar a la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar iniciar sesión. " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false; // Si no se logró iniciar sesión
        }





        public Producto ObtenerCodigo(string codigo)
        {
            Producto producto = null;
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    if (con != null)
                    {
                        string consulta = "SELECT codigo, descripcion, precio FROM producto WHERE codigo = @producto";
                        using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                        {
                            cmd.Parameters.AddWithValue("@producto", codigo);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    producto = new Producto
                                    {
                                        IdProducto = reader["codigo"].ToString(),
                                        Descripcion = reader["descripcion"].ToString(),
                                        Precio = reader["precio"].ToString()
                                    };
                                }

                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error al conectar a la base de datos.");
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error al buscar el producto: {e.Message}");
            }

            return producto;
        }

        public int AgregarVenta(string fecha, string usuario, string total, string estatus)
        {
            int idVenta = -1;
            int idCorte = -1; // Variable para almacenar el último id_corte
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    MySqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        // Obtener el último id_corte registrado en la tabla corte_caja
                        string queryCorte = "SELECT corte_id FROM corte_caja ORDER BY corte_id DESC LIMIT 1";
                        using (MySqlCommand cmdCorte = new MySqlCommand(queryCorte, con, transaction))
                        {
                            object result = cmdCorte.ExecuteScalar();
                            if (result != null)
                            {
                                idCorte = Convert.ToInt32(result);
                            }
                        }

                        // Insertar en la tabla venta con el id_corte obtenido
                        string queryVenta = "INSERT INTO venta (fecha, idUsuario, total, corte_id, estatus) VALUES (@Fecha, @Usuario, @Total, @IdCorte, @Estatus)";
                        using (MySqlCommand cmdVenta = new MySqlCommand(queryVenta, con, transaction))
                        {
                            cmdVenta.Parameters.AddWithValue("@Fecha", fecha);
                            cmdVenta.Parameters.AddWithValue("@Usuario", usuario);
                            cmdVenta.Parameters.AddWithValue("@Total", total);
                            cmdVenta.Parameters.AddWithValue("@Estatus", estatus);
                            cmdVenta.Parameters.AddWithValue("@IdCorte", idCorte); // Asigna el id_corte obtenido
                            cmdVenta.ExecuteNonQuery();

                            // Obtener el ID generado de la venta
                            idVenta = (int)cmdVenta.LastInsertedId;
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error al registrar la venta 2: " + ex.Message);
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("No se pudo almacenar la venta. Error: " + e.Message);
            }

            return idVenta;
        }


        public void AgregarDetalleVenta(int ventaID, string productoID, string cantidad, string total)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string queryDetalle = "INSERT INTO detalle_venta (venta_id, producto_id, cantidad, total) VALUES (@VentaID, @ProductoID, @Cantidad, @Total)";
                    using (MySqlCommand cmdDetalle = new MySqlCommand(queryDetalle, con))
                    {
                        cmdDetalle.Parameters.AddWithValue("@VentaID", ventaID);
                        cmdDetalle.Parameters.AddWithValue("@ProductoID", productoID);
                        cmdDetalle.Parameters.AddWithValue("@Cantidad", cantidad);
                        cmdDetalle.Parameters.AddWithValue("@Total", total);
                        cmdDetalle.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el detalle de venta: " + ex.Message);
            }
        }
        public void AgregarDetalleVentaPerecedero(int ventaID, string productoID, string cantidad, string total)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                { 

                    string queryDetalle = "INSERT INTO detalle_venta (venta_id, cantidad, total, id_producto_perecedero) VALUES (@VentaID, @Cantidad, @Total, @ProductoID)";
                    using (MySqlCommand cmdDetalle = new MySqlCommand(queryDetalle, con))
                    {
                        cmdDetalle.Parameters.AddWithValue("@VentaID", ventaID);
                        cmdDetalle.Parameters.AddWithValue("@ProductoID", productoID);
                        cmdDetalle.Parameters.AddWithValue("@Cantidad", cantidad);
                        cmdDetalle.Parameters.AddWithValue("@Total", total);
                        cmdDetalle.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el detalle de venta: " + ex.Message);
            }
        }


        public void InsertarFechaInicioCorte(string fecha)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string consulta = "INSERT INTO corte_caja (fecha_inicio) VALUES (@Fecha)";



                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Fecha", fecha);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("No se pudo almacenar la fecha de inicio del corte. Error: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public bool CodigoProductoExiste(string codigo)
        {
            mconexion = new conexionBD();
            bool existe = false;

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string consulta = "SELECT COUNT(*) FROM producto WHERE codigo = @Codigo";
                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        existe = count > 0;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al verificar el código: " + e.Message);
            }

            return existe;
        }




        public Producto AgregarProducto(string descripcion, decimal precio, int stock, string codigo, string fecha, int tipoProducto)
        {
            Producto producto = null;
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    // Verificar si el código ya existe antes de insertarlo
                    if (CodigoProductoExiste(codigo))
                    {
                        MessageBox.Show("El código ingresado ya existe en la base de datos.", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return null; // No insertamos el producto si el código ya existe
                    }

                    string consulta = "INSERT INTO producto (descripcion, precio, stock, codigo, idTipoProducto, fecha) VALUES (@Descripcion, @Precio, @Stock, @Codigo, @TipoProducto, @Fecha)";
                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        cmd.Parameters.AddWithValue("@Stock", stock);
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        cmd.Parameters.AddWithValue("@TipoProducto", tipoProducto);
                        cmd.Parameters.AddWithValue("@Fecha", fecha);


                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Producto agregado con éxito.");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("No se pudo almacenar el producto. Error: " + e.Message);
            }

            return producto;
        }
        public bool IngresarNuevoLoteProducto(string codigo, string descripcion, decimal precio, int stock, string idTipoProducto)
        {
            bool exitoso = false;

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {

                    // Insertar el nuevo lote de producto con la misma descripción, precio, pero nueva fecha de ingreso
                    string consultaInsertar = @"
                INSERT INTO producto (codigo, descripcion, precio, stock, fecha, idTipoProducto)
                VALUES (@Codigo, @Descripcion, @Precio, @Stock, @FechaIngreso, @IdTipoProducto)";

                    using (MySqlCommand cmd = new MySqlCommand(consultaInsertar, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo); // Mismo código
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        cmd.Parameters.AddWithValue("@Stock", stock);
                        cmd.Parameters.AddWithValue("@FechaIngreso", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@IdTipoProducto", idTipoProducto);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        exitoso = filasAfectadas > 0;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error al ingresar el nuevo lote de producto: {e.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
             
            return exitoso;
        }

        public string ObtenerFechaIngreso(string codigo)
        {
            string fechaIngreso = null;
            string query = "SELECT fecha FROM producto WHERE codigo = @Codigo ORDER BY fecha DESC LIMIT 1";

            using (MySqlConnection con = mconexion.GetConexion())
            {

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null)
                    {
                        fechaIngreso = Convert.ToDateTime(resultado).ToString("yyyy-MM-dd HH:mm:ss");
                    }
                }
            }

            return fechaIngreso;
        }


        public string ObtenerTipoProducto(string codigo)
        {
            string tipoProducto = "";
            string query = "SELECT idTipoProducto FROM producto WHERE codigo = @Codigo";

            using (MySqlConnection con = mconexion.GetConexion())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    tipoProducto = cmd.ExecuteScalar()?.ToString();
                }
            }

            return tipoProducto;
        }

        public bool ActualizarProductoNormal(string codigo, string descripcion, string precio, string cantidadEntrada)
        {
            bool actualizado = false;

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    // Primero, obtener la cantidad actual del producto
                    string consultaObtenerCantidad = "SELECT stock FROM producto WHERE codigo = @Codigo";
                    int cantidadActual = 0;


                    using (MySqlCommand cmdObtener = new MySqlCommand(consultaObtenerCantidad, con))
                    {
                        cmdObtener.Parameters.AddWithValue("@Codigo", codigo);
                        using (MySqlDataReader reader = cmdObtener.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cantidadActual = reader.GetInt32("stock");
                            }
                            else
                            {
                                MessageBox.Show($"No se encontró el producto con código: {codigo}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return false;
                            }
                        }
                    }

                    // Sumar la cantidad de entrada a la cantidad actual
                    if (!int.TryParse(cantidadEntrada, out int cantidadEntradaInt))
                    {
                        MessageBox.Show("La cantidad de entrada no es válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    int cantidadTotal = cantidadActual + cantidadEntradaInt;

                    // Actualizar el producto con la nueva información (incluye la fecha de actualización)
                    string consultaActualizar = @"
                UPDATE producto 
                SET descripcion = @Descripcion, 
                    precio = @Precio, 
                    stock = @Stock
                WHERE codigo = @Codigo";

                    using (MySqlCommand cmdActualizar = new MySqlCommand(consultaActualizar, con))
                    {
                        cmdActualizar.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmdActualizar.Parameters.AddWithValue("@Precio", precio);
                        cmdActualizar.Parameters.AddWithValue("@Stock", cantidadTotal);
                        cmdActualizar.Parameters.AddWithValue("@Codigo", codigo);

                        int filasAfectadas = cmdActualizar.ExecuteNonQuery();
                        actualizado = filasAfectadas > 0;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error al actualizar el producto: {e.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return actualizado;
        }

        public bool ActualizarProducto(string codigo, string fechaIngreso, string descripcion, string precio, string cantidadEntrada)
        {
            bool actualizado = false;

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {

                  
                    // Obtener la cantidad actual del producto filtrando por código y fecha
                    string consultaObtenerCantidad = "SELECT stock FROM producto WHERE codigo = @Codigo AND fecha = @FechaIngreso";
                    int cantidadActual = 0;

                    using (MySqlCommand cmdObtener = new MySqlCommand(consultaObtenerCantidad, con))
                    {
                        cmdObtener.Parameters.AddWithValue("@Codigo", codigo);
                        cmdObtener.Parameters.AddWithValue("@FechaIngreso", fechaIngreso);

                        using (MySqlDataReader reader = cmdObtener.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cantidadActual = reader.GetInt32("stock");
                            }
                            else
                            {
                                MessageBox.Show($"No se encontró el producto con código: {codigo} y fecha: {fechaIngreso}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return false;
                            }
                        }
                    }

                    // Validar la cantidad de entrada
                    if (!int.TryParse(cantidadEntrada, out int cantidadEntradaInt))
                    {
                        MessageBox.Show("La cantidad de entrada no es válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    int cantidadTotal = cantidadActual + cantidadEntradaInt;

                    // Actualizar el producto basado en código y fecha
                    string consultaActualizar = @"
                UPDATE producto 
                SET descripcion = @Descripcion, 
                    precio = @Precio, 
                    stock = @Stock
                WHERE codigo = @Codigo AND fecha = @FechaIngreso";

                    using (MySqlCommand cmdActualizar = new MySqlCommand(consultaActualizar, con))
                    {
                        cmdActualizar.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmdActualizar.Parameters.AddWithValue("@Precio", precio);
                        cmdActualizar.Parameters.AddWithValue("@Stock", cantidadTotal);
                        cmdActualizar.Parameters.AddWithValue("@Codigo", codigo);
                        cmdActualizar.Parameters.AddWithValue("@FechaIngreso", fechaIngreso);

                        int filasAfectadas = cmdActualizar.ExecuteNonQuery();
                        actualizado = filasAfectadas > 0;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error al actualizar el producto: {e.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return actualizado;
        }


        public int? ObtenerIdProductoPorCodigoYFecha(string codigo, string fecha)
        {
            int? idProducto = null; // Resultado por defecto (null si no se encuentra)
            mconexion = new conexionBD();

            try
            {
    
              

                    using (MySqlConnection con = mconexion.GetConexion())
                    {
                        string consulta = "SELECT idproducto FROM producto WHERE codigo = @Codigo AND fecha = @Fecha LIMIT 1";
                        using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                        {
                            cmd.Parameters.AddWithValue("@Codigo", codigo);
                            cmd.Parameters.AddWithValue("@Fecha", fecha);

                            object result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                idProducto = Convert.ToInt32(result);
                            }
                        }
                    }

                    if (idProducto.HasValue)
                    {
                        //MessageBox.Show($"ID del producto encontrado: {idProducto.Value}. Fecha utilizada: {fechaMySQL}");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró un producto con el código y fecha proporcionados.");
                    }
               
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener el ID del producto: " + e.Message);
            }

            return idProducto;
        }






        public List<Producto> ObtenerProductosPorCodigo(string codigo)
        {
            List<Producto> productos = new List<Producto>();
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string consulta = "SELECT codigo, descripcion, precio, stock, fecha, idTipoProducto FROM producto WHERE codigo = @Codigo";
                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Producto p = new Producto
                                {
                                    Codigo = reader["codigo"].ToString(),
                                    Descripcion = reader["descripcion"].ToString(),
                                    Precio = reader["precio"].ToString(),
                                    Stock = reader.GetInt32("stock"),
                                    Tipo = reader.GetInt32("idTipoProducto"),
                                    Fecha = Convert.ToDateTime(reader["fecha"]).ToString("yyyy-MM-dd HH:mm:ss")
                                };

                                productos.Add(p);
                            }
                        }
                    }
                }

         
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener los productos: " + e.Message);
            }

            return productos;
        }


        public string ObtenerIdUsuario(string codigo)
        {
            string nombreUsuario = string.Empty; // Valor por defecto si no se encuentra el usuario
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string consulta = "SELECT idusuario FROM usuario WHERE nombre = @Codigo";
                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        object resultado = cmd.ExecuteScalar(); // Ejecuta la consulta y obtiene un solo valor

                        if (resultado != null)
                        {
                            nombreUsuario = resultado.ToString(); // Convierte el resultado en string
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener el nombre del usuario: " + e.Message);
            }

            return nombreUsuario;
        }

        public decimal ObtenerSumaTotalVentasPorCorte()
        {
            decimal sumaTotal = 0;
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {

                    // Obtener el último corte_id registrado en corte_caja
                    string consultaCorte = "SELECT MAX(corte_id) FROM corte_caja";
                    int ultimoCorteId = -1;

                    using (MySqlCommand cmdCorte = new MySqlCommand(consultaCorte, con))
                    {
                        object resultado = cmdCorte.ExecuteScalar();
                        if (resultado != DBNull.Value && resultado != null)
                        {
                            ultimoCorteId = Convert.ToInt32(resultado);
                        }
                    }

                    // Si no hay cortes registrados, retornamos 0
                    if (ultimoCorteId == -1)
                    {
                        return 0;
                    }

                    // Obtener todos los valores del campo total de las ventas con el corte_id correspondiente
                    string consultaVentas = "SELECT total FROM venta WHERE corte_id = @CorteID";
                    using (MySqlCommand cmdVentas = new MySqlCommand(consultaVentas, con))
                    {
                        cmdVentas.Parameters.AddWithValue("@CorteID", ultimoCorteId);
                        using (MySqlDataReader reader = cmdVentas.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Sumar todos los valores obtenidos en la columna 'total'
                                sumaTotal += reader.GetDecimal("total");
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener el total de ventas del último corte: " + e.Message);
            }

            return sumaTotal;
        }



        public DataTable ObtenerVenta()
        {
            DataTable dtVentas = new DataTable();
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    // Obtener el último id_corte registrado en la tabla corte_caja
                    string queryCorte = "SELECT corte_id FROM corte_caja ORDER BY corte_id DESC LIMIT 1";
                    int idCorte = -1;

                    using (MySqlCommand cmdCorte = new MySqlCommand(queryCorte, con))
                    {
                        object result = cmdCorte.ExecuteScalar();
                        if (result != null)
                        {
                            idCorte = Convert.ToInt32(result);
                        }
                    }

                    // Si no hay un id_corte registrado, devolver un DataTable vacío
                    if (idCorte == -1)
                    {
                        return dtVentas;
                    }

                    // Consulta para obtener las ventas del último corte
                    string consulta = @"
                SELECT 
                    v.fecha, 
                    COALESCE(p.descripcion, pp.descripcion) AS Producto, 
                    dv.total
                FROM venta v
                INNER JOIN detalle_venta dv ON v.idVenta = dv.venta_id
                LEFT JOIN producto p ON dv.producto_id = p.idProducto
                LEFT JOIN productos_perecederos pp ON dv.id_producto_perecedero = pp.idproductos_perecederos
                WHERE v.corte_id = @IdCorte";

                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@IdCorte", idCorte);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Llenar el DataTable con los resultados
                            dtVentas.Load(reader);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener las ventas: " + e.Message);
            }

            return dtVentas;
        }








        public void ocultarVentana()
        {
            Form ventanaActiva = Form.ActiveForm;

        }

        public int ContarProductosPorCorte()
        {
            int cantidadProductos = 0;
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    // Obtener el último corte_id registrado en corte_caja
                    string consultaCorte = "SELECT MAX(corte_id) FROM corte_caja";
                    int ultimoCorteId = -1;

                    using (MySqlCommand cmdCorte = new MySqlCommand(consultaCorte, con))
                    {
                        object resultado = cmdCorte.ExecuteScalar();
                        if (resultado != DBNull.Value && resultado != null)
                        {
                            ultimoCorteId = Convert.ToInt32(resultado);
                        }
                    }

                    // Si no hay cortes registrados, retornamos 0
                    if (ultimoCorteId == -1)
                    {
                        return 0;
                    }

                    // Obtener la cantidad de productos asociados al corte_id correspondiente
                    string consultaProductos = "SELECT COUNT(*) FROM venta WHERE corte_id= @CorteID";
                    using (MySqlCommand cmdProductos = new MySqlCommand(consultaProductos, con))
                    {
                        cmdProductos.Parameters.AddWithValue("@CorteID", ultimoCorteId);
                        cantidadProductos = Convert.ToInt32(cmdProductos.ExecuteScalar());
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener la cantidad de productos del último corte: " + e.Message);
            }

            return cantidadProductos;
        }


        public void AgregarDatosCierre(string fecha, decimal ventas, int productosVendidos)
        {
            mconexion = new conexionBD();

            using (MySqlConnection con = mconexion.GetConexion())
            {
                try
                {
                    // Obtener el último corte_id registrado en corte_caja
                    string consultaCorte = "SELECT MAX(corte_id) FROM corte_caja";
                    int ultimoCorteId = -1;

                    using (MySqlCommand cmdCorte = new MySqlCommand(consultaCorte, con))
                    {
                        object resultado = cmdCorte.ExecuteScalar();
                        if (resultado != DBNull.Value && resultado != null)
                        {
                            ultimoCorteId = Convert.ToInt32(resultado);
                        }
                    }

                    string conInsertarCierre = "UPDATE corte_caja SET fecha_fin = @Fecha, total_ventas = @TotalVenta, total_productos = @TotalProductos WHERE corte_id = @idCorte";
                    using (MySqlCommand cmd = new MySqlCommand(conInsertarCierre, con))
                    {
                        cmd.Parameters.AddWithValue("@Fecha", fecha);
                        cmd.Parameters.AddWithValue("@TotalVenta", ventas);
                        cmd.Parameters.AddWithValue("@TotalProductos", productosVendidos);
                        cmd.Parameters.AddWithValue("@idCorte", ultimoCorteId);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificamos si la inserción fue exitosa
                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Datos de cierre agregados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No se pudo agregar el cierre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show("No se pudo almacenar el producto. Error: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        public bool CodigoProductoPerecederoExiste(string codigo)
        {
            mconexion = new conexionBD();
            bool existe = false;

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string consulta = "SELECT COUNT(*) FROM productos_perecederos WHERE codigo = @Codigo";
                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        existe = count > 0;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al verificar el código: " + e.Message);
            }

            return existe;
        }




        public Producto AgregarProductoPerecedero(string descripcion, string cantidad, decimal precio, string fecha_inicial, string userid, string codigo, string estatus)
        {
            Producto producto = null;
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    // Verificar si ya existen 5 productos con el mismo código antes de agregar más
                    if (VerificarCantidadProductosPorCodigo(codigo))
                    {
                        MessageBox.Show("Ya se han ingresado 5 productos con el mismo código. No se puede agregar más.",
                                        "Límite de Productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return null; // No insertamos el producto si ya existen 5 o más
                    }

                    // Consulta para insertar el producto
                    string consulta = "INSERT INTO productos_perecederos (descripcion, cantidad, precio, fecha_inicial, estatus, usuario_id, codigo) " +
                                      "VALUES (@Descripcion, @Cantidad, @Precio, @FechaInicial, @Estatus, @UserId, @Codigo)";

                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        cmd.Parameters.AddWithValue("@FechaInicial", fecha_inicial);
                        cmd.Parameters.AddWithValue("@Estatus", estatus);
                        cmd.Parameters.AddWithValue("@UserId", userid);
                        cmd.Parameters.AddWithValue("@Codigo", codigo);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Producto agregado con éxito.");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("No se pudo almacenar el producto. Error: " + e.Message);
            }

            return producto;
        }




        public DataTable ObtenerProductoPerecedero()
        {
            DataTable dtVentas = new DataTable();
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string consulta = "SELECT descripcion, cantidad, precio, fecha_inicial, fecha_final, estatus, usuario_id, codigo " +
                                      "FROM productos_perecederos WHERE estatus <> 'ELIMINADO'";

                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            dtVentas.Load(reader);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener los productos: " + e.Message);
            }

            return dtVentas;
        }


        //public int ObtenerIdProductoPerecederoPorCodigo(string codigo)
        //{

        //    mconexion = new conexionBD();
        //    int idProductoPerecedero = -1;
        //    using (MySqlConnection conexion = mconexion.GetConexion())
        //    {
        //        string query = "SELECT id FROM producto_perecedero WHERE codigo = @codigo";
        //        MySqlCommand cmd = new MySqlCommand(query, conexion);
        //        cmd.Parameters.AddWithValue("@codigo", codigo);
        //        conexion.Open();
        //        object result = cmd.ExecuteScalar();
        //        if (result != null)
        //        {
        //            idProductoPerecedero = Convert.ToInt32(result);
        //        }
        //    }
        //    return idProductoPerecedero;
        //}

        public bool ActualizarProductoPerecedero(string codigoProducto, DateTime fechaEsperada)
        {
            // Obtener el último ID del producto si la fecha coincide
            int idProducto = ObtenerUltimoProductoPorCodigo(codigoProducto, fechaEsperada);

            if (idProducto == -1)
            {
                return false; // No se encontró el producto o la fecha no coincide
            }

            // Actualizar la cantidad restando 1
            if (!ActualizarCantidadProducto(idProducto))
            {
                MessageBox.Show("No se pudo actualizar la cantidad del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Actualizar el estado del producto a 'VENDIDO'
            if (!ActualizarEstadoProducto(idProducto, "VENDIDO"))
            {
                MessageBox.Show("No se pudo actualizar el estado del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private bool ActualizarCantidadProducto(int idProducto)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection conexion = mconexion.GetConexion())
                {
                    string queryUpdate = "UPDATE productos_perecederos SET cantidad = cantidad - 1 WHERE idproductos_perecederos = @idProducto AND cantidad > 0";
                    MySqlCommand cmdUpdate = new MySqlCommand(queryUpdate, conexion);
                    cmdUpdate.Parameters.AddWithValue("@idProducto", idProducto);

                    int filasAfectadas = cmdUpdate.ExecuteNonQuery();
                    return filasAfectadas > 0; // Retorna true si se afectaron filas
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar cantidad: " + ex.Message);
                return false;
            }
        }





        public int ObtenerIdProductoPorDescripcion(string descripcion)
        {
            mconexion = new conexionBD();
            int productoID = -1;
            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string query = "SELECT codigo FROM productos_perecederos WHERE descripcion = @Descripcion LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            productoID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el ID del producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return productoID;
        }

        public int ObtenerIdProductoPerecederoPorCodigo(int codigo)
        {
            mconexion = new conexionBD();
            int productoID = -1;
            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string query = "SELECT idproductos_perecederos FROM productos_perecederos WHERE codigo = @Codigo LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            productoID = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el ID del producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return productoID;
        }




        public int AgregarVentaPercedero(string fecha, int usuario, string total, int codigoProducto)
        {
            int idVenta = -1;
            int idCorte = -1; // Variable para almacenar el último id_corte
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    MySqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        // Obtener el último id_corte registrado en la tabla corte_caja
                        string queryCorte = "SELECT corte_id FROM corte_caja ORDER BY corte_id DESC LIMIT 1";
                        using (MySqlCommand cmdCorte = new MySqlCommand(queryCorte, con, transaction))
                        {
                            object result = cmdCorte.ExecuteScalar();
                            if (result != null)
                            {
                                idCorte = Convert.ToInt32(result);
                            }
                        }

                        // Insertar en la tabla venta con el id_corte obtenido y el producto perecedero
                        string queryVenta = "INSERT INTO venta (fecha, idUsuario, total, corte_id, producto_perecedero_id) VALUES (@Fecha, @Usuario, @Total, @IdCorte, @ProductoPerecedero)";
                        using (MySqlCommand cmdVenta = new MySqlCommand(queryVenta, con, transaction))
                        {
                            cmdVenta.Parameters.AddWithValue("@Fecha", fecha);
                            cmdVenta.Parameters.AddWithValue("@Usuario", usuario);
                            cmdVenta.Parameters.AddWithValue("@Total", total);
                            cmdVenta.Parameters.AddWithValue("@IdCorte", idCorte);
                            cmdVenta.Parameters.AddWithValue("@ProductoPerecedero", codigoProducto); // Guardar el ID del producto perecedero

                            cmdVenta.ExecuteNonQuery();

                            // Obtener el ID generado de la venta
                            idVenta = (int)cmdVenta.LastInsertedId;
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error al registrar la venta: " + ex.Message);
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("No se pudo almacenar la venta. Error: " + e.Message);
            }

            return idVenta;
        }
        public int ObtenerUltimoProductoPorCodigo(string codigo, DateTime fechaData)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection conexion = mconexion.GetConexion())
                {
                    // Obtener el último idproducto_perecederos correspondiente al código ingresado
                    string queryId = "SELECT idproductos_perecederos, fecha_inicial FROM productos_perecederos WHERE codigo = @codigo ORDER BY idproductos_perecederos DESC LIMIT 1";
                    MySqlCommand cmdId = new MySqlCommand(queryId, conexion);
                    cmdId.Parameters.AddWithValue("@codigo", codigo);

                    using (MySqlDataReader reader = cmdId.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("El código ingresado no existe en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return -1; // Retorna -1 si no encontró el producto
                        }

                        // Obtener el idproducto_perecederos y la fecha del último producto
                        int idProducto = reader.GetInt32("idproductos_perecederos");
                        DateTime fechaProducto = reader.GetDateTime("fecha_inicial");

                        // Comparar la fecha obtenida de la base de datos con la fecha proporcionada
                        if (fechaProducto != fechaData)
                        {
                            MessageBox.Show("Las fechas no coinciden. No se puede actualizar el estado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return -1; // Retorna -1 si las fechas no coinciden
                        }

                        return idProducto; // Si todo es correcto, retorna el id del producto
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el producto: " + ex.Message);
                return -1;
            }
        }
        public bool ActualizarEstadoProducto(int idProducto, string nuevoEstado)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection conexion = mconexion.GetConexion())
                {
                    string queryUpdate = "UPDATE productos_perecederos SET estatus = @estado WHERE idproductos_perecederos = @idProducto";
                    MySqlCommand cmdUpdate = new MySqlCommand(queryUpdate, conexion);
                    cmdUpdate.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmdUpdate.Parameters.AddWithValue("@idProducto", idProducto);

                    int filasAfectadas = cmdUpdate.ExecuteNonQuery();
                    return filasAfectadas > 0; // Si se afectaron filas, es exitoso
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar estado: " + ex.Message);
                return false;
            }
        }






        public bool ActualizarProducto(int codigo, string descripcion, int cantidad, decimal precio, string fechaInicial, string fechaFinal)
        {

            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection conexion = mconexion.GetConexion())
                {
                    string query = "UPDATE productos_perecederos SET descripcion = @descripcion, cantidad = @cantidad, precio = @precio, " +
                                   "fecha_inicial = @fechaInicial, fecha_final = @fechaFinal WHERE codigo = @codigo";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigo);
                        cmd.Parameters.AddWithValue("@descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@fechaInicial", fechaInicial);
                        cmd.Parameters.AddWithValue("@fechaFinal", fechaFinal);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool RestarCantidadProducto(int idProductoPerecedero, int cantidad)
        {
            mconexion = new conexionBD();
            string query = "UPDATE productos_perecederos SET cantidad = cantidad - @cantidad WHERE idproductos_perecederos = @idProductoPerecedero AND cantidad > 0";
            using (MySqlConnection conexion = mconexion.GetConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.Parameters.AddWithValue("@idProductoPerecedero", idProductoPerecedero);
                return cmd.ExecuteNonQuery() > 0;
            }
        }




        public bool VerificarCantidadProductosPorCodigo(string codigo)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    // Consulta para contar los productos con el mismo código
                    string consulta = "SELECT COUNT(*) FROM productos_perecederos WHERE codigo = @Codigo";
                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);

                        int cantidadExistente = Convert.ToInt32(cmd.ExecuteScalar());
                        return cantidadExistente >= 5;  // Si hay 5 o más productos, devolver true
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar productos: " + ex.Message);
                return false;
            }
        }


        public int ObtenerCantidadProductosPorCodigo(string codigo)
        {
            int cantidad = 0;
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection conexion = mconexion.GetConexion())
                {
                    string query = "SELECT COUNT(*) FROM productos_perecederos WHERE codigo = @codigo";
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@codigo", codigo);

                    cantidad = Convert.ToInt32(cmd.ExecuteScalar());  // Devuelve el número de productos con ese código
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener la cantidad de productos: " + ex.Message);
            }
            return cantidad;
        }

        public void LlenarComboBoxTipoProducto(ComboBox cbBox)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection conexion = mconexion.GetConexion())
                {
                    string query = "SELECT idTipoProducto, descripcion FROM tipoproducto";
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Dictionary<int, string> tipoProductos = new Dictionary<int, string>();

                    while (reader.Read())
                    {
                        int idTipoProducto = reader.GetInt32("idTipoProducto");
                        string descripcion = reader.GetString("descripcion");
                        tipoProductos.Add(idTipoProducto, descripcion);
                    }

                    cbBox.DataSource = new BindingSource(tipoProductos, null);
                    cbBox.DisplayMember = "Value"; // Muestra la descripción en el ComboBox
                    cbBox.ValueMember = "Key"; // Almacena el ID correspondiente
                    cbBox.DropDownStyle = ComboBoxStyle.DropDownList; // Evita edición manual
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los tipos de productos: " + ex.Message);
            }
        }
        public void ActualizarStock(string idProducto, int cantidadVendida)
        {
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string consulta = "UPDATE producto SET stock = stock - @Cantidad WHERE idProducto = @IdProducto";

                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@Cantidad", cantidadVendida);
                        cmd.Parameters.AddWithValue("@IdProducto", idProducto);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas == 0)
                        {
                            MessageBox.Show("No se pudo actualizar el stock del producto con ID: " + idProducto, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al actualizar el stock: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public int ObtenerStockPorId(int idProducto)
        {
            int stock = 0; // Valor por defecto si no se encuentra el stock
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string consulta = "SELECT stock FROM producto WHERE idproducto = @IdProducto LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                        object resultado = cmd.ExecuteScalar(); // Ejecuta la consulta y obtiene un solo valor

                        if (resultado != null)
                        {
                            stock = Convert.ToInt32(resultado); // Asigna el stock obtenido
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener el stock del producto: " + e.Message);
            }

            return stock;
        }
        public DataTable ObtenerProductoPerecederoFiltrado(string estatus, int[] tipoProductos)
        {
            // Crear la base de la consulta SQL sin excluir productos con stock 0
            string query = @"SELECT
        producto.descripcion, 
        producto.codigo,
        tipoproducto.descripcion AS tipo_descripcion, 
        producto.fecha, 
        venta.fecha AS venta_fecha, 
        venta.total, 
        venta.estatus,
        detalle_venta.venta_id, 
        detalle_venta.cantidad,
        detalle_venta.total, 
        detalle_venta.producto_id, 
        producto.idproducto,
        producto.stock
    FROM
        producto
    LEFT JOIN
        detalle_venta ON detalle_venta.producto_id = producto.idproducto
    LEFT JOIN
        venta ON detalle_venta.venta_id = venta.idventa
    INNER JOIN
        tipoproducto ON producto.idTipoProducto = tipoproducto.idTipoProducto
    WHERE 
        producto.idTipoProducto IN ({0})
        AND (venta.estatus IS NULL OR venta.estatus <> 'ELIMINADO')"; 
 
    // Crear un DataTable para almacenar los resultados
    DataTable dt = new DataTable();

            // Crear la cadena de parámetros para el IN
            var parametrosTipoProductos = string.Join(",", tipoProductos.Select((s, i) => "@tipoProducto" + i));

            // Reemplazar el marcador con los parámetros generados dinámicamente
            query = string.Format(query, parametrosTipoProductos);

            // Instanciamos la conexión utilizando la clase conexionBD
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion()) // Usa la conexión obtenida desde la clase conexionBD
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        // Definir los parámetros para cada valor en el arreglo tipoProductos
                        for (int i = 0; i < tipoProductos.Length; i++)
                        {
                            cmd.Parameters.AddWithValue("@tipoProducto" + i, tipoProductos[i]);
                        }

                        // Ejecutar la consulta y llenar el DataTable
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener los productos perecederos: " + e.Message);
            }

            return dt;
        }

        public DataTable ObtenerProductosConStock(int[] tipoProductos)
        {
            // Nueva consulta SQL basada en la que proporcionaste
            string query = @"SELECT
        tipoproducto.descripcion AS tipo_descripcion, 
        producto.fecha,  
        producto.descripcion, 
        producto.precio, 
producto.codigo,
        producto.stock, 
        producto.idTipoProducto
    FROM
        producto
    INNER JOIN
        tipoproducto ON producto.idTipoProducto = tipoproducto.idTipoProducto
 
    WHERE 
        producto.stock > 0
    AND producto.idTipoProducto IN ({0})"; // Se usará un marcador para los parámetros

            // Crear un DataTable para almacenar los resultados
            DataTable dt = new DataTable();

            // Crear la cadena de parámetros para el IN
            var parametrosTipoProductos = string.Join(",", tipoProductos.Select((s, i) => "@tipoProducto" + i));

            // Reemplazar el marcador con los parámetros generados dinámicamente
            query = string.Format(query, parametrosTipoProductos);

            // Instanciar la conexión utilizando la clase conexionBD
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion()) // Obtiene la conexión desde la clase conexionBD
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        // Definir los parámetros para cada valor en el arreglo tipoProductos
                        for (int i = 0; i < tipoProductos.Length; i++)
                        {
                            cmd.Parameters.AddWithValue("@tipoProducto" + i, tipoProductos[i]);
                        }

                        // Ejecutar la consulta y llenar el DataTable
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }

             
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al obtener los productos: " + e.Message);
            }

            return dt;
        }


        public void RestarStock(string idProducto, string fecha)
        {
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    string query = "UPDATE producto SET stock = stock - 1 WHERE codigo = @IdProducto AND fecha = @Fecha LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                        cmd.Parameters.AddWithValue("@Fecha", fecha); // Se agrega el parámetro de fecha
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al actualizar el stock: " + e.Message);
            }
        }




        public int AgregarVenta2(string fecha, string usuario, string total, string estatus)
        {
            int idVenta = -1;
            int idCorte = -1;
            mconexion = new conexionBD();

            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    MySqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        // Obtener el último id_corte registrado en la tabla corte_caja
                        string queryCorte = "SELECT corte_id FROM corte_caja ORDER BY corte_id DESC LIMIT 1";
                        using (MySqlCommand cmdCorte = new MySqlCommand(queryCorte, con, transaction))
                        {
                            object result = cmdCorte.ExecuteScalar();
                            if (result != null)
                            {
                                idCorte = Convert.ToInt32(result);
                            }
                        }

                        // Insertar la venta
                        string queryVenta = "INSERT INTO venta (fecha, idUsuario, total, corte_id, estatus) VALUES (@Fecha, @Usuario, @Total, @IdCorte, @Estatus)";
                        using (MySqlCommand cmdVenta = new MySqlCommand(queryVenta, con, transaction))
                        {
                            cmdVenta.Parameters.AddWithValue("@Fecha", fecha);
                            cmdVenta.Parameters.AddWithValue("@Usuario", usuario);
                            cmdVenta.Parameters.AddWithValue("@Total", total);
                            cmdVenta.Parameters.AddWithValue("@Estatus", estatus);
                            cmdVenta.Parameters.AddWithValue("@IdCorte", idCorte);
                            cmdVenta.ExecuteNonQuery();
                            idVenta = (int)cmdVenta.LastInsertedId;
                        }

                        // Obtener productos vendidos y restar stock
    

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error al registrar la venta: " + ex.Message);
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("No se pudo almacenar la venta. Error: " + e.Message);
            }

            return idVenta;
        }

        public decimal ObtenerPrecioPorCodigoFecha(string codigoProducto, DateTime fechaIngreso)
        {
            mconexion = new conexionBD();
            decimal precio = 0;
            string query = "SELECT precio FROM producto WHERE codigo = @Codigo AND fecha = @FechaIngreso";


            using (MySqlConnection conn = mconexion.GetConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Codigo", codigoProducto);
                cmd.Parameters.AddWithValue("@FechaIngreso", fechaIngreso); // Formato de fecha SQL

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        precio = reader.GetDecimal("precio");
                    }
                }
            }
            return precio;
        }



        public void RestarStock(int codigoProducto, int cantidadVendida)
        {
            mconexion = new conexionBD();
            string query = "UPDATE producto SET stock = stock - @cantidad WHERE codigo = @codigo";

            using (MySqlConnection conn = mconexion.GetConexion())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cantidad", cantidadVendida);
                cmd.Parameters.AddWithValue("@codigo", codigoProducto);

                cmd.ExecuteNonQuery();
            }
        }

        public bool ActualizarEstatusProducto(int codigo, string estatus)
        {
            mconexion = new conexionBD();
            try
            {
                using (MySqlConnection con = mconexion.GetConexion())
                {
                    // Primero obtenemos el venta_id
                    string querySelect = "SELECT venta_id FROM detalle_venta WHERE producto_id = @Codigo LIMIT 1";
                    int ventaId = -1;

                    using (MySqlCommand cmdSelect = new MySqlCommand(querySelect, con))
                    {
                        cmdSelect.Parameters.AddWithValue("@Codigo", codigo);
                        object result = cmdSelect.ExecuteScalar();

                        if (result != null)
                        {
                            ventaId = Convert.ToInt32(result);
                            MessageBox.Show($"Se encontró venta_id: {ventaId}", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No se encontró venta para este producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }

                    // Ahora actualizamos el estatus en la tabla venta
                    string queryUpdate = "UPDATE venta SET estatus = @Estatus WHERE idventa = @VentaId";

                    using (MySqlCommand cmdUpdate = new MySqlCommand(queryUpdate, con))
                    {
                        cmdUpdate.Parameters.AddWithValue("@Estatus", estatus);
                        cmdUpdate.Parameters.AddWithValue("@VentaId", ventaId);

                        int filasAfectadas = cmdUpdate.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al actualizar el estatus: " + e.Message);
                return false;
            }
        }





    }

}
