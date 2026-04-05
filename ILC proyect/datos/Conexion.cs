using Microsoft.Data.SqlClient;

namespace ILC_project.datos
{
    public class Conexion
    {
        private static string cadena =
    "Server=Hasiel;" +
    "Database=ILC_BASEDEDATOS;" +
    "Integrated Security=true;" +
    "TrustServerCertificate=true;" +
    "Connect Timeout=5;";
        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}