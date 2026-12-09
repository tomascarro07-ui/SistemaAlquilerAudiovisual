using AlquilerAudiovisual.Desktop.Solicitudes;
using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Solicitudes;

namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    public partial class FrmRegistroContrataciones : Form
    {
        private readonly Solicitud solicitud;
        private readonly GestorContrataciones gestorContrataciones = new GestorContrataciones();
        public FrmRegistroContrataciones(Solicitud solicitud)
        {
            InitializeComponent();
            this.solicitud = solicitud;

            txtCliente.Text = solicitud.Cliente.Nombre;
            txtTipoEvento.Text = solicitud.TipoEvento.Nombre;
            txtFechaInicioEvento.Text = solicitud.FechaInicio.ToString("dd/MM/yyyy");
            txtFechaFinEvento.Text = solicitud.FechaFin.ToString("dd/MM/yyyy");
            txtHoraInicioEvento.Text = solicitud.HoraInicio.ToString("HH:mm");
            txtHoraFinEvento.Text = solicitud.HoraFin.ToString("HH:mm");
            txtUbicacion.Text = solicitud.Ubicacion;
        }

        private void btnConfirmarContratacion_Click(object sender, EventArgs e)
        {
            try
            {
                Contratacion contratacion = new Contratacion
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    FechaInicioAlquiler = DateOnly.FromDateTime(dtpFechaInicioAlquiler.Value),
                    FechaFinAlquiler = DateOnly.FromDateTime(dtpFechaFinAlquiler.Value)
                };
                gestorContrataciones.AgregarContratacion(contratacion);
                MessageBox.Show("Contratación registrada correctamente");

                if (ParentForm is FrmPrincipal principal)
                {
                    principal.AbrirEnPanel(new FrmListadoSolicitudes());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if(ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmListadoContrataciones());
            }
        }
    }
}
