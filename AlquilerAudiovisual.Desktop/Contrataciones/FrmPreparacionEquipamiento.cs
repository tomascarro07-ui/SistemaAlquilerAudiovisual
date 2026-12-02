using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Contrataciones;

namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    public partial class FrmPreparacionEquipamiento : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        private readonly GestorContrataciones gestorContrataciones = new GestorContrataciones();
        private readonly Contratacion contratacion;
        public FrmPreparacionEquipamiento(Contratacion contratacion)
        {
            InitializeComponent();
            CargarDisponibles();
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
            dgvContratados.DataSource = gestorContrataciones.LeerEquiposContratados();
        }
    }
}
