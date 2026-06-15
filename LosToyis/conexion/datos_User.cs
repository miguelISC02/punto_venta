using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LosToyis.conexion
{
    internal class datos_User
    {
        public static String snumeroIdentificador;
        private static int userType;


        public static String getUser()
        {
            return snumeroIdentificador;
        }

        public static void SetUser(string matricula)
        {
            snumeroIdentificador = matricula;
        }
        public static void SetUserType(int tipoUsuario)
        {
            userType = tipoUsuario;
        }

        public static int GetUserType()
        {
            return userType;
        }

        // Propiedades para idProducto, descripcion y precio
        public static string IdProducto { get; set; }
        public static string Descripcion { get; set; }
        public static string Precio { get; set; }
    }
}
