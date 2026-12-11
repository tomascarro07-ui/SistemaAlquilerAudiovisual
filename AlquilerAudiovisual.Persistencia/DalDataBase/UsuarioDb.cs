using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Usuarios;
using AlquilerAudiovisual.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;

namespace AlquilerAudiovisual.Persistencia.DalDataBase
{
    public class UsuarioDb : IDalUsuario
    {
        public Usuario? ObtenerUsuarioPorNombre(string nombreUsuario)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONNECTION_BD);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SELECT IdUsuario, NombreUsuario, Contrasena, Rol " +
                    "FROM Usuario " +
                    "WHERE NombreUsuario = @NombreUsuario", connection);
                command.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                SqlDataReader reader = command.ExecuteReader();
                Usuario? usuario = null;
                if (reader.Read())
                {
                    usuario = new Usuario
                    {
                        IdUsuario = reader.GetInt32(reader.GetOrdinal("IdUsuario")),
                        NombreUsuario = reader.GetString(reader.GetOrdinal("NombreUsuario")),
                        Contrasena = reader.GetString(reader.GetOrdinal("Contrasena")),
                        Rol = (RolUsuario)reader.GetInt32(reader.GetOrdinal("Rol"))
                    };
                }
                reader.Close();
                return usuario;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al conectarse con la base de datos: {ex.Message}", ex);
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}