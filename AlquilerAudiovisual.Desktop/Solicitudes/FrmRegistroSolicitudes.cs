using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Clientes;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Equipamientos;
using AlquilerAudiovisual.Entities.Solicitudes;

namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    public partial class FrmRegistroSolicitudes : Form
    {
        private List<TipoEvento> _tipoEvento = new();
        private GestorSolicitudes gestorSolicitud = new GestorSolicitudes();
        private List<Cliente> _clientes = new();
        private GestorClientes gestorCliente = new();
        private List<DetalleSolicitud> detalles = new();
        private GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmRegistroSolicitudes()
        {
            InitializeComponent();
            _tipoEvento = gestorSolicitud.LeerTiposEventos();
            cbTipoEvento.DataSource = _tipoEvento;
            cbTipoEvento.DisplayMember = "Nombre";

            foreach(Cliente cliente in gestorCliente.LeerClientes())
            {
                if (!cliente.Activo)
                {
                    continue;
                }
                _clientes.Add(cliente);
            }

            cbClientes.DataSource = _clientes;
            cbClientes.DisplayMember = "Nombre";

            dgvTipos.DataSource = gestorEquipamiento.LeerTiposEquipamientos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.MostrarInicio();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbTipoEvento.SelectedItem is not TipoEvento tipoEvento)
            {
                MessageBox.Show("Seleccione un tipo de evento.");
                return;
            }

            if (cbClientes.SelectedItem is not Cliente cliente)
            {
                MessageBox.Show("Seleccione un tipo de cliente.");
                return;
            }

            if (detalles.Count == 0)
            {
                MessageBox.Show("Agregue al menos un equipamiento.");
                return;
            }

            try
            {
                var ubicacion = txtUbicacion.Text;
                var fechaInicio = dtpFechaInicio.Value;
                var fechaFin = dtpFechaFin.Value;
                var horaInicio = dtpHoraInicio.Value;
                var horaFin = dtpHoraFin.Value;
                var cantidadAsistentes = nudAsistentes.Value;
                Solicitud solicitud = new Solicitud(0, DateOnly.FromDateTime(DateTime.Today), ubicacion, DateOnly.FromDateTime(fechaInicio), DateOnly.FromDateTime(fechaFin), TimeOnly.FromDateTime(horaInicio), TimeOnly.FromDateTime(horaFin), (int)cantidadAsistentes, EstadoSolicitud.Pendiente, cliente, tipoEvento);
                solicitud.Detalles = detalles;
                gestorSolicitud.AgregarSolicitud(solicitud);
                gestorSolicitud.AgregarSolicitud(solicitud);
                if (ParentForm is FrmPrincipal principal)
                {
                    MessageBox.Show("Solicitud registrada correctamente.");
                    principal.AbrirEnPanel(new FrmListadoSolicitudes());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (dgvTipos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un tipo de equipamiento.");
                return;
            }

            if (dgvTipos.SelectedRows[0].DataBoundItem is not TipoEquipamiento tipo)
            {
                return;
            }

            foreach(DetalleSolicitud existente in detalles)
            {
                if(existente.TipoEquipamiento.IdTipoEquipamiento == tipo.IdTipoEquipamiento)
                {
                    MessageBox.Show("Ese tipo ya esta en la lista");
                    return;
                }
            }

            detalles.Add(new DetalleSolicitud
            {
                Cantidad = (int)nudCantidadEquipo.Value,
                TipoEquipamiento = tipo
            });

            dgvDetalles.DataSource = null;
            dgvDetalles.DataSource = detalles;
        }
    }
}
