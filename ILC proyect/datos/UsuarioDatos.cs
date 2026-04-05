using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;


namespace ILC_project.datos
{
    public class UsuarioDatos
    {
        public DataTable Autenticar(string nombreUsuario, string contrasena)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(@"
        SELECT u.ID_Usuario, u.NombreUsuario,
               u.Estado, u.Intentos_Fallidos,
               r.NombreRol
        FROM USUARIO u
        INNER JOIN ROL r ON r.ID_Rol = u.ID_Rol
        WHERE u.NombreUsuario = @usuario
          AND u.Contrasena = HASHBYTES('SHA2_256', 
              CAST(@pass AS VARCHAR(MAX)))", con))
            {
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@pass", contrasena);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);
                return dt;
            }
        }

        public bool ExisteUsuario(string nombreUsuario)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM USUARIO WHERE NombreUsuario = @u", con))
            {
                cmd.Parameters.AddWithValue("@u", nombreUsuario);
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void RegistrarIntentoFallido(string nombreUsuario)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE USUARIO
                SET Intentos_Fallidos = Intentos_Fallidos + 1
                WHERE NombreUsuario = @u;

                UPDATE USUARIO
                SET Estado = 0
                WHERE NombreUsuario = @u
                  AND Intentos_Fallidos >= 3;", con))
            {
                cmd.Parameters.AddWithValue("@u", nombreUsuario);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ReiniciarIntentos(string nombreUsuario)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE USUARIO SET Intentos_Fallidos = 0 WHERE NombreUsuario = @u", con))
            {
                cmd.Parameters.AddWithValue("@u", nombreUsuario);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public int ObtenerEstado(string nombreUsuario)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Estado FROM USUARIO WHERE NombreUsuario = @u", con))
            {
                cmd.Parameters.AddWithValue("@u", nombreUsuario);
                con.Open();
                object resultado = cmd.ExecuteScalar();
                return resultado == null ? -1 : Convert.ToInt32(resultado);
            }
        }
    }
}