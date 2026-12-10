using AlquilerAudiovisual.Entities.Configuration;
using Microsoft.Extensions.Configuration;

namespace AlquilerAudiovisual.Desktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            DbConfiguration.CadenaConexion =
                configuration.GetConnectionString("AlquilerAudiovisualConnection")
                ?? throw new InvalidOperationException("La cadena de conexión no se encuentra en el archivo de configuración.");
            ApplicationConfiguration.Initialize();
            ApplicationConfiguration.Initialize();
            FrmLogin login = new FrmLogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FrmPrincipal());
            }
        }
    }
}
