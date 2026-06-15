using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LosToyis.conexion
{
    internal class conexionBD
    {
        private string sServer = "localhost";
        private string sDataBase = "abarrotes";
        private string sUser = "root";
        private string sPassword = "1234";
        private string sCadenaConexion; 

        public conexionBD()
        {
            sCadenaConexion = "Database=" + sDataBase + "; Server=" + sServer + "; User Id =" + sUser + "; Password =" + sPassword;
        }

        public MySqlConnection GetConexion()
        {
            MySqlConnection conexion = new MySqlConnection(sCadenaConexion);
            conexion.Open();
            return conexion;
        }
    }
}
