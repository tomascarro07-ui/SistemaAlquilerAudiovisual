using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Equipamientos;

namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmRegistrarDepositos : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmRegistrarDepositos()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("Ingrese un nombre y una dirección al deposito");
                return;
            }
            try
            {
                Deposito deposito = new Deposito
                {
                    Nombre = txtNombre.Text,
                    Direccion = txtDireccion.Text
                };
                gestorEquipamiento.AgregarDeposito(deposito);
                MessageBox.Show("Deposito registrado satisfactoriamente");
                if (ParentForm is FrmPrincipal principal)
                {
                    principal.AbrirEnPanel(new FrmListadoDepositos());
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
                principal.AbrirEnPanel(new FrmListadoDepositos());
            }
        }
    }
}
