using AlquilerAudiovisual.Entities.Usuarios;

namespace AlquilerAudiovisual.Persistencia.Interfaces
{
    public interface IDalUsuario
    {
        Usuario? ObtenerUsuarioPorNombre(string nombreUsuario);
    }
}