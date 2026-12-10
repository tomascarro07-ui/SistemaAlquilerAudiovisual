using AlquilerAudiovisual.Entities.Enumerados;

namespace AlquilerAudiovisual.Entities.Usuarios
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public required string NombreUsuario { get; set; }
        public required string Contrasena { get; set; }
        public RolUsuario Rol { get; set; }
    }
}