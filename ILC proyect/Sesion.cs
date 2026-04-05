namespace ILC_project
{
    public static class Sesion
    {
        public static int UsuarioId { get; set; }
        public static string NombreUsuario { get; set; }
        public static string Rol { get; set; }

        public static bool EsAdmin => Rol == "Admin";
        public static bool EsDocente => Rol == "Docente";
        public static bool EsCajero => Rol == "Cajero";
        public static bool EsDirector => Rol == "Director";
    }
}