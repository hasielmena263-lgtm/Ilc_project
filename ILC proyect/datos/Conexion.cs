using Microsoft.Data.SqlClient;

namespace ILC_project.datos
{
    public class Conexion
    {
        private static string cadena =
            "Server=tcp:ilc-servidor.database.windows.net,1433;" +
            "Initial Catalog=ILC_BASEDEDATOS;" +
            "Persist Security Info=False;" +
            "User ID=ilc_admin;" +
            "Password=Proyecto2025$;" +
            "MultipleActiveResultSets=False;" +
            "Encrypt=True;" +
            "TrustServerCertificate=False;" +
            "Connection Timeout=30;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}