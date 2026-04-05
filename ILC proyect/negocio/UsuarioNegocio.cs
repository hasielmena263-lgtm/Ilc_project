using ILC_project.datos;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace ILC_project.negocio
{
    public enum ResultadoLogin
    {
        Exitoso,
        UsuarioNoExiste,
        ContrasenaIncorrecta,
        CuentaBloqueada,
        ErrorConexion
    }

    public class UsuarioNegocio
    {
        private UsuarioDatos dal = new UsuarioDatos();
        public ResultadoLogin Autenticar(string nombreUsuario, string contrasena,
                                  out DataRow usuarioRow)
        {
            usuarioRow = null;
            try
            {
           
                DataTable dt = dal.Autenticar(nombreUsuario, contrasena);

                if (dt.Rows.Count == 0)
                {
                 
                    dal.RegistrarIntentoFallido(nombreUsuario);
                    int estado = dal.ObtenerEstado(nombreUsuario);
                    if (estado == -1) return ResultadoLogin.UsuarioNoExiste;
                    if (estado == 0) return ResultadoLogin.CuentaBloqueada;
                    return ResultadoLogin.ContrasenaIncorrecta;
                }

                DataRow row = dt.Rows[0];
                if (Convert.ToInt32(row["Estado"]) == 0)
                    return ResultadoLogin.CuentaBloqueada;

                dal.ReiniciarIntentos(nombreUsuario);
                usuarioRow = row;
                return ResultadoLogin.Exitoso;
            }
            catch
            {
                return ResultadoLogin.ErrorConexion;
            }
        }

    }
}