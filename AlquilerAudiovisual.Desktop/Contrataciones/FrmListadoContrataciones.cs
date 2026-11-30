using AlquilerAudiovisual.Dominio;

namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    public partial class FrmListadoContrataciones : Form
    {
        private GestorContrataciones gestorContratacion = new GestorContrataciones();
        public FrmListadoContrataciones()
        {
            InitializeComponent();
            dgvContrataciones.AutoGenerateColumns = false;
            CargarSolicitudes();
        }

        private void CargarSolicitudes()
        {
            dgvContrataciones.DataSource = null;
            dgvContrataciones.DataSource = gestorContratacion.LeerContrataciones();
        }
    }
}
