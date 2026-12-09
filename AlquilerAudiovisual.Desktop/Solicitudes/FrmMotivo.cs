namespace AlquilerAudiovisual.Desktop.Solicitudes
{
    public partial class FrmMotivo : Form
    {
        public string Motivo { get; private set; } = "";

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

            Motivo = txtMotivo.Text.Trim();
            DialogResult = DialogResult.OK;
        }
    }
}