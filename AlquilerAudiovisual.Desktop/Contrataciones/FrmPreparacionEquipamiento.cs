using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Equipamientos;

namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    public partial class FrmPreparacionEquipamiento : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        private readonly GestorContrataciones gestorContrataciones = new GestorContrataciones();
        private readonly Contratacion contratacion;
        private Preparacion? preparacion;
        public FrmPreparacionEquipamiento(Contratacion contratacion)
        {
            this.contratacion = contratacion;
            InitializeComponent();
            CargarDisponibles();
            CargarContratados();
            lblNumeroContratacion.Text = contratacion.IdContratacion.ToString();
            foreach (Preparacion p in gestorContrataciones.LeerPreparaciones())
            {
                if (p.Contratacion.IdContratacion == contratacion.IdContratacion && p.Estado == EstadoPreparacion.EnCurso)
                {
                    preparacion = p;
                    lblNumeroPreparacion.Text = preparacion.IdPreparacion.ToString();
                }
            }
            CargarAsignados();
        }

        private void dgvDisponibles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void CargarDisponibles()
        {
            dgvDisponibles.DataSource = null;
            dgvDisponibles.DataSource = gestorEquipamiento.LeerEquipos();
        }

        public void CargarContratados()
        {
            dgvContratados.DataSource = null;
            dgvContratados.DataSource = gestorContrataciones.LeerEquiposContratados(contratacion.IdContratacion);
        }

        public void CargarAsignados()
        {
            if (preparacion == null)
            {
                MessageBox.Show("La preparación no existe");
                return;
            }

            dgvAsignados.DataSource = null;
            dgvAsignados.DataSource = gestorContrataciones.LeerSeleccionesEquipos(preparacion.IdPreparacion);
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            if (preparacion == null)
            {
                MessageBox.Show("La preparación no existe");
                return;
            }

            if (nudCantidad.Value <= 0)
            {
                MessageBox.Show("Ingrese una cantidad mayor que 0");
                return;
            }

            if (dgvDisponibles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un equipo");
                return;
            }

            if (dgvDisponibles.SelectedRows[0].DataBoundItem is not Equipo equipo)
            {
                return;
            }

            try
            {
                SeleccionEquipo seleccion = new SeleccionEquipo
                {
                    Cantidad = (int)nudCantidad.Value,
                    Equipo = equipo
                };
                gestorContrataciones.AgregarSeleccionEquipo(preparacion.IdPreparacion, seleccion);
                MessageBox.Show("Equipo asignado correctamente");
                CargarDisponibles();
                CargarContratados();
                CargarAsignados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lblNumeroContratacion_Click(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmListadoContrataciones());
            }
        }

        private void btnSustituir_Click(object sender, EventArgs e)
        {
            if (preparacion == null)
            {
                MessageBox.Show("La preparación no existe");
                return;
            }

            if (dgvAsignados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione el equipo asignado que desea sustituir");
                return;
            }

            if (dgvDisponibles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione el equipo asignado que desea sustituir");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Ingrese el motivo de la sustitución");
                return;
            }

            if (dgvAsignados.SelectedRows[0].DataBoundItem is not SeleccionEquipo retirada)
            {
                return;
            }

            if (dgvDisponibles.SelectedRows[0].DataBoundItem is not Equipo nuevo)
            {
                return;
            }

            try
            {
                gestorEquipamiento.SustituirSeleccionEquipo(preparacion.IdPreparacion, nuevo.IdEquipo, retirada.Cantidad, txtMotivo.Text);
                MessageBox.Show("Equipo sustituido correctamente");
                txtMotivo.Clear();
                CargarDisponibles();
                CargarAsignados();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmPreparacionEquipamiento_Load(object sender, EventArgs e)
        {

        }
    }
}
