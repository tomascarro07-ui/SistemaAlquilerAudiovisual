using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Contrataciones;

namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    public partial class FrmRegistroPagos : Form
    {
        private readonly GestorContrataciones gestorContrataciones = new GestorContrataciones();
        private readonly Contratacion contratacion;
        private int totalAPagar = 0;
        public FrmRegistroPagos(Contratacion contratacion)
        {
            InitializeComponent();
            this.contratacion = contratacion;
            lblNumeroContratacion.Text = contratacion.IdContratacion.ToString();

            foreach (string metodo in gestorContrataciones.MetodosDePago)
            {
                cbMetodo.Items.Add(metodo);
            }
            cbMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMetodo.SelectedIndex = 0;

            MostrarCobros();
            MostrarPagos();
        }

        public void MostrarCobros()
        {
            dgvCobros.Rows.Clear();
            totalAPagar = 0;
            foreach (CobroTarifa cobro in gestorContrataciones.LeerCobrosTarifas(contratacion.IdContratacion))
            {
                int subtotal = cobro.CalcularSubtotal();
                dgvCobros.Rows.Add(cobro.Tarifa.TipoEquipamiento.Nombre, cobro.CantidadUnidades, cobro.PrecioAplicado, subtotal);
                totalAPagar += subtotal;
            }
            int adicionales = gestorContrataciones.CalcularImporteAdicional(contratacion.IdContratacion);
            if(adicionales > 0)
            {
                dgvCobros.Rows.Add("Cargos adicionales", 1, adicionales, adicionales);
                totalAPagar += adicionales;
            }
            lblTotalValor.Text = totalAPagar.ToString();
        }

        public void MostrarPagos()
        {
            List<Pago> pagos = gestorContrataciones.LeerPagos(contratacion.IdContratacion);
            dgvPagos.DataSource = null;
            dgvPagos.DataSource = pagos;

            int totalPagado = 0;
            foreach (Pago pago in pagos)
            {
                totalPagado += pago.Importe;
            }
            lblPagadoValor.Text = totalPagado.ToString();
            lblSaldoValor.Text = (totalAPagar - totalPagado).ToString();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmListadoContrataciones());
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if((int)nudImporte.Value <= 0)
            {
                MessageBox.Show("El importe ingresado debe ser mayor a 0");
                return;
            }

            if(cbMetodo.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un metodo de pago");
                return;
            }

            try
            {
                Pago pago = new Pago
                {
                    Importe = (int)nudImporte.Value,
                    Metodo = cbMetodo.Text
                };
                gestorContrataciones.AgregarPago(contratacion.IdContratacion, pago);
                MessageBox.Show("Pago registrado correctamente");
                MostrarCobros();
                MostrarPagos();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
