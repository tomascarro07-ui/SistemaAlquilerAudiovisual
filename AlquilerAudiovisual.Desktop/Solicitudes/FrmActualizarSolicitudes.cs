using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Clientes;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Equipamientos;
using AlquilerAudiovisual.Entities.Solicitudes;

namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    public partial class FrmActualizarSolicitudes : Form
    {
        private readonly Solicitud solicitud;
        private GestorSolicitudes gestorSolicitud = new GestorSolicitudes();
        private GestorClientes gestorCliente = new GestorClientes();
        private GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        private List<DetalleSolicitud> detalles = new();
        private List<int> idsTiposOriginales = new();
        public FrmActualizarSolicitudes(Solicitud solicitud)
        {
            InitializeComponent();
            this.solicitud = solicitud;

            nudAsistentes.Value = solicitud.CantidadAsistentes;
            dtpFechaInicio.Value = solicitud.FechaInicio.ToDateTime(TimeOnly.MinValue);
            dtpFechaFin.Value = solicitud.FechaFin.ToDateTime(TimeOnly.MinValue);
            txtUbicacion.Text = solicitud.Ubicacion;
            dtpHoraInicio.Value = DateTime.Today.Add(solicitud.HoraInicio.ToTimeSpan());
            dtpHoraFin.Value = DateTime.Today.Add(solicitud.HoraFin.ToTimeSpan());

            cbClientes.DataSource = gestorCliente.LeerClientes();
            cbClientes.DisplayMember = "Nombre";
            cbClientes.ValueMember = "IdCliente";
            cbClientes.SelectedValue = solicitud.Cliente.IdCliente;

            cbTipoEvento.DataSource = gestorSolicitud.LeerTiposEventos();
            cbTipoEvento.DisplayMember = "Nombre";
            cbTipoEvento.ValueMember = "IdTipoEvento";
            cbTipoEvento.SelectedValue = solicitud.TipoEvento.IdTipoEvento;

            detalles = gestorSolicitud.LeerDetallesSolicitud(solicitud.IdSolicitud);
            foreach (DetalleSolicitud detalle in detalles)
            {
                idsTiposOriginales.Add(detalle.TipoEquipamiento.IdTipoEquipamiento);
            }
            dgvTipos.DataSource = gestorEquipamiento.LeerTiposEquipamientos();
            dgvDetalles.DataSource = detalles;

            if (solicitud.Estado == EstadoSolicitud.Aceptada)
            {
                dgvTipos.Enabled = false;
                nudCantidadEquipo.Enabled = false;
                btnAgregarDetalle.Enabled = false;
            }
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (dgvTipos.SelectedRows.Count == 0 || dgvTipos.SelectedRows[0].DataBoundItem is not TipoEquipamiento tipo)
            {
                MessageBox.Show("Seleccione un tipo de equipamiento");
                return;
            }

            DetalleSolicitud? existente = detalles.FirstOrDefault(d => d.TipoEquipamiento.IdTipoEquipamiento == tipo.IdTipoEquipamiento);
            if (existente != null)
            {
                existente.Cantidad = (int)nudCantidadEquipo.Value;
            }
            else
            {
                detalles.Add(new DetalleSolicitud
                {
                    Cantidad = (int)nudCantidadEquipo.Value,
                    TipoEquipamiento = tipo
                });
            }

            dgvDetalles.DataSource = null;
            dgvDetalles.DataSource = detalles;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbClientes.SelectedItem is not Cliente cliente)
            {
                MessageBox.Show("Seleccione un cliente");
                return;
            }

            if (cbTipoEvento.SelectedItem is not TipoEvento tipoEvento)
            {
                MessageBox.Show("Seleccione un tipo de evento");
                return;
            }

            try
            {
                solicitud.Ubicacion = txtUbicacion.Text;
                solicitud.CantidadAsistentes = (int)nudAsistentes.Value;
                solicitud.FechaInicio = DateOnly.FromDateTime(dtpFechaInicio.Value);
                solicitud.FechaFin = DateOnly.FromDateTime(dtpFechaFin.Value);
                solicitud.HoraInicio = TimeOnly.FromDateTime(dtpHoraInicio.Value);
                solicitud.HoraFin = TimeOnly.FromDateTime(dtpHoraFin.Value);
                solicitud.Cliente = cliente;
                solicitud.TipoEvento = tipoEvento;

                gestorSolicitud.ActualizarSolicitud(solicitud);

                if (solicitud.Estado != EstadoSolicitud.Aceptada)
                {
                    foreach (DetalleSolicitud detalle in detalles)
                    {
                        if (idsTiposOriginales.Contains(detalle.TipoEquipamiento.IdTipoEquipamiento))
                        {
                            gestorSolicitud.ActualizarDetalleSolicitud(solicitud.IdSolicitud, detalle);
                        }
                        else
                        {
                            gestorSolicitud.AgregarDetalleSolicitud(solicitud.IdSolicitud, detalle);
                        }
                    }
                }

                MessageBox.Show("Solicitud actualizada correctamente");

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
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmListadoSolicitudes());
            }
        }
    }
}