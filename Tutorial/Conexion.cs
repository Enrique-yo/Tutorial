using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorial
{
    internal class Conexion
    {
    }

    public static class ConexionBD
    {
        private static string connectionString = "server=ELIZABETH\\SQLEXPRESS; database=Tutorial;integrated security=true";
    

    public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(connectionString);
        }

    }
}
