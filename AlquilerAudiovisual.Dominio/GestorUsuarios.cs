using AlquilerAudiovisual.Entities.Usuarios;
using AlquilerAudiovisual.Persistencia.DalDataBase;
using AlquilerAudiovisual.Persistencia.Interfaces;

namespace AlquilerAudiovisual.Dominio
{
    public class GestorUsuarios
    {
        private readonly IDalUsuario dalUsuario = new UsuarioDb();

        public Usuario Login(string nombreUsuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                throw new Exception("Debe ingresar usuario y contraseña");
            }

            Usuario? usuario = dalUsuario.ObtenerUsuarioPorNombre(nombreUsuario.Trim());
            if (usuario == null || usuario.Contrasena != contrasena)
            {
                throw new Exception("Usuario o contraseña incorrectos");
            }

            return usuario;
        }
    }
}