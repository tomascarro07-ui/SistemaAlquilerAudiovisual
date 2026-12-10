using AlquilerAudiovisual.Dominio;

namespace AlquilerAudiovisual.Desktop
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                GestorUsuarios gestor = new GestorUsuarios();
                Sesion.UsuarioActual = gestor.Login(txtUsuario.Text, txtContrasena.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}