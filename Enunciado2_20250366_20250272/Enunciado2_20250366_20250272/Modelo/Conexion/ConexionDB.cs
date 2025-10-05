using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Drawing.Text;

namespace Modelo.Conexion
{
    public class ConexionDB
    {

        private static string servidor = "DESKTOP-TCJKT2C\\SQLEXPRESS";
        private static string baseDeDatos = "PortalEstudiantil";

        public static SqlConnection Conectar()
        {
            string cadena = $"Data Source={servidor}; Initial Catalog={baseDeDatos}; Integrated Security= true;"; 
            SqlConnection con = new SqlConnection(cadena);
            con.Open();
            return con;
        }

        public static void open()
        {
            throw new NotImplementedException();
        }

    }
}
