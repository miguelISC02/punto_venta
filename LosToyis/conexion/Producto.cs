using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LosToyis.conexion
{
    public class Producto
    {

            public string IdProducto { get; set; }
            public string Descripcion { get; set; }
            public string Codigo { get; set; }
            public int Stock { get; set; }

            public int Tipo { get; set; }

            public string CantidadEntrada { get; set; }

            public string Precio { get; set; }

            public string Fecha { get; set; }


            public string Total { get; set; }
        

    }
}
