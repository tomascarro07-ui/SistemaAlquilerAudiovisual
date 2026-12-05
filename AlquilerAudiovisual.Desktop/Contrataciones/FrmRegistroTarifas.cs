using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Clientes;
using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Equipamientos;
using AlquilerAudiovisual.Entities.Solicitudes;

namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    public partial class FrmRegistroTarifas : Form
    {
        private readonly GestorContrataciones gestorContrataciones = new GestorContrataciones();
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        private readonly GestorSolicitudes gestorSolicitudes = new GestorSolicitudes();
        private readonly GestorClientes gestorClientes = new GestorClientes();

        public FrmRegistroTarifas()
        {
            InitializeComponent();

            cbTipoEquipamiento.DataSource = gestorEquipamiento.LeerTiposEquipamientos();
            cbTipoEquipamiento.DisplayMember = "Nombre";

            cbTipoEvento.DataSource = gestorSolicitudes.LeerTiposEventos();
            cbTipoEvento.DisplayMember = "Nombre";

            cbTipoCliente.DataSource = gestorClientes.LeerTipoClientes();
            cbTipoCliente.DisplayMember = "Nombre";

            dtpFechaFin.Value = DateTime.Today.AddYears(1);

            MostrarTarifas();
        }

        public void MostrarTarifas()
        {
            dgvTarifas.Rows.Clear();
            foreach (Tarifa tarifa in gestorContrataciones.LeerTarifas())
            {
                dgvTarifas.Rows.Add(
                    tarifa.TipoEquipamiento.Nombre,
                    tarifa.TipoEvento.Nombre,
                    tarifa.TipoCliente.Nombre,
                    tarifa.PrecioVigente.ToString("N0"),
                    tarifa.FechaInicio.ToString("dd/MM/yyyy"),
                    tarifa.FechaFin.ToString("dd/MM/yyyy"));
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cbTipoEquipamiento.SelectedItem is not TipoEquipamiento tipoEquipamiento)
            {
                MessageBox.Show("Seleccione un tipo de equipamiento");
                return;
            }

            if (cbTipoEvento.SelectedItem is not TipoEvento tipoEvento)
            {
                MessageBox.Show("Seleccione un tipo de evento");
                return;
            }

            if (cbTipoCliente.SelectedItem is not TipoCliente tipoCliente)
            {
                MessageBox.Show("Seleccione un tipo de cliente");
                return;
            }

            try
            {
                Tarifa tarifa = new Tarifa
                {
                    DiasContrato = 1,
                    FechaInicio = DateOnly.FromDateTime(dtpFechaInicio.Value),
                    FechaFin = DateOnly.FromDateTime(dtpFechaFin.Value),
                    PrecioVigente = (int)nudPrecio.Value,
                    TipoEvento = tipoEvento,
                    TipoCliente = tipoCliente,
                    TipoEquipamiento = tipoEquipamiento
                };
                gestorContrataciones.AgregarTarifa(tarifa);
                MessageBox.Show("Tarifa registrada correctamente");
                MostrarTarifas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.MostrarInicio();
            }
        }
    }
}
