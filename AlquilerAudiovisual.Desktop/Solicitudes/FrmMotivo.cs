namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    public partial class FrmMotivo : Form
    {
        public string Motivo = "";

        public FrmMotivo(string titulo)
        {
            InitializeComponent();
            Text = titulo;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Debe indicar el motivo");
                return;
            }

            Motivo = txtMotivo.Text;
            DialogResult = DialogResult.OK;
        }
    }
}