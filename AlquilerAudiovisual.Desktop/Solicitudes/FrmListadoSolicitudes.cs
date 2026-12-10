using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Solicitudes;

namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    public partial class FrmListadoSolicitudes : Form
    {
        private GestorSolicitudes gestorSolicitudes = new GestorSolicitudes();
        public FrmListadoSolicitudes()
        {
            InitializeComponent();
            cbVerTipos.SelectedIndex = 0;
            CargarSolicitudes();
            dgvSolicitudes.AutoGenerateColumns = false;
        }

        private void CargarSolicitudes()
        {
            List<Solicitud> solicitudes = gestorSolicitudes.LeerSolicitudes();
            string? filtro = cbVerTipos.SelectedItem as string;
            if (filtro != null && filtro != "Todas")
            {
                solicitudes = solicitudes.Where(s => s.Estado.ToString() == filtro).ToList();
            }
            dgvSolicitudes.DataSource = null;
            dgvSolicitudes.DataSource = solicitudes;
        }

        private void cbVerTipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarSolicitudes();
        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmRegistroSolicitudes());
            }
        }

        private void btnEditarDatos_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para editar.");
                return;
            }

            if (dgvSolicitudes.SelectedRows[0].DataBoundItem is not Solicitud solicitud)
            {
                return;
            }

            if (solicitud.Estado == EstadoSolicitud.Cancelada || solicitud.Estado == EstadoSolicitud.Rechazada)
            {
                MessageBox.Show("No se puede modificar una solicitud rechazada o cancelada");
                return;
            }

            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmActualizarSolicitudes(solicitud));
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.MostrarInicio();
            }
        }

        private void btnCancelarSolicitud_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para desactivar");
                return;
            }

            if (dgvSolicitudes.SelectedRows[0].DataBoundItem is not Solicitud solicitud)
            {
                return;
            }

            if (solicitud.Estado == EstadoSolicitud.Cancelada || solicitud.Estado == EstadoSolicitud.Rechazada)
            {
                return;
            }

            if (solicitud.Estado == EstadoSolicitud.Aceptada)
            {
                MessageBox.Show("No se puede cancelar una solicitud aceptada");
                return;
            }

            FrmMotivo frmMotivo = new FrmMotivo("Motivo de la cancelación");
            if (frmMotivo.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                solicitud.CambiarEstado(EstadoSolicitud.Cancelada, frmMotivo.Motivo);
                gestorSolicitudes.ActualizarSolicitud(solicitud);
                CargarSolicitudes();
                MessageBox.Show("Solicitud cancelada");
            }
            catch (Exception ex)
            {
                CargarSolicitudes();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAceptarSolicitud_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para aceptarla");
                return;
            }
            if (dgvSolicitudes.SelectedRows[0].DataBoundItem is not Solicitud solicitud)
            {
                return;
            }

            try
            {
                solicitud.CambiarEstado(EstadoSolicitud.Aceptada, "Solicitud aceptada");
                gestorSolicitudes.ActualizarSolicitud(solicitud);
                CargarSolicitudes();
                MessageBox.Show("Solicitud aceptada. A continuación se genera la contratación");
                if (ParentForm is FrmPrincipal principal)
                {
                    principal.AbrirEnPanel(new Contrataciones.FrmRegistroContrataciones(solicitud));
                }
            }
            catch (Exception ex)
            {
                CargarSolicitudes();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGenerarContratacion_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para editar.");
                return;
            }

            if (dgvSolicitudes.SelectedRows[0].DataBoundItem is not Solicitud solicitud)
            {
                return;
            }

            if (solicitud.Estado != EstadoSolicitud.Aceptada)
            {
                MessageBox.Show("No se puede generar la contratación de una solicitud que no ha sido aceptada");
                return;
            }

            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new Contrataciones.FrmRegistroContrataciones(solicitud));
            }
        }

        private bool IsSelectedRowValid()
        {
            return dgvSolicitudes.SelectedRows.Count > 0;
        }

        private void btnRechazarSolicitud_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para editar.");
                return;
            }

            if (dgvSolicitudes.SelectedRows[0].DataBoundItem is not Solicitud solicitud)
            {
                return;
            }
            FrmMotivo frmMotivo = new FrmMotivo("Motivo del rechazo");
            if (frmMotivo.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                solicitud.CambiarEstado(EstadoSolicitud.Rechazada, frmMotivo.Motivo);
                gestorSolicitudes.ActualizarSolicitud(solicitud);
                CargarSolicitudes();
                MessageBox.Show("Solicitud rechazada");
            }
            catch (Exception ex)
            {
                CargarSolicitudes();
                MessageBox.Show(ex.Message);
            }
        }
    }
}