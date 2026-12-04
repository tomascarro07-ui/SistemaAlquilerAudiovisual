namespace AlquilerAudiovisual.Entities.Configuration
{
    public static  class DbConfiguration
    {
        private static string? _cadenaConexion;
        public static string CadenaConexion
        {
            get => _cadenaConexion
                ?? throw new InvalidOperationException();
            set => _cadenaConexion = value;
        }
    }
}
