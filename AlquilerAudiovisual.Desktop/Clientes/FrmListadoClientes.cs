using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Clientes;

namespace AlquilerAudiovisual.Desktop.Clientes
{
    public partial class FrmListadoClientes : Form
    {
        private readonly GestorClientes gestorClientes = new GestorClientes();
        public FrmListadoClientes()
        {
            InitializeComponent();
            cbVerTipos.SelectedIndex = 0;
            CargarClientes();
            dgvClientes.AutoGenerateColumns = false;
        }

        private void CargarClientes()
        {
            List<Cliente> clientes = gestorClientes.LeerClientes();
            string? filtro = cbVerTipos.SelectedItem as string;
            if (filtro == "Activos")
            {
                clientes = clientes.Where(c => c.Activo).ToList();
            }
            else if (filtro == "Inactivos")
            {
                clientes = clientes.Where(c => !c.Activo).ToList();
            }
            else if (filtro == "Persona" || filtro == "Empresa" || filtro == "Organización")
            {
                clientes = clientes.Where(c => c.TipoCliente.Nombre == filtro).ToList();
            }
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = clientes;
        }

        private void cbVerTipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void btnDesactivarUsuario_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione un usuario para desactivar.");
                return;
            }

            if (dgvClientes.SelectedRows[0].DataBoundItem is not Cliente cliente)
            {
                return;
            }
            try
            {
                if (!gestorClientes.DesactivarCliente(cliente.IdCliente))
                {
                    MessageBox.Show("No se encontró el cliente.");
                    return;
                }
                CargarClientes();
                MessageBox.Show("Usuario desactivado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void btnActivarUsuario_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione un usuario para activar");
                return;
            }
            if (dgvClientes.SelectedRows[0].DataBoundItem is not Cliente cliente)
            {
                return;
            }
            try
            {
                cliente.Activo = true;
                gestorClientes.ActualizarCliente(cliente);
                CargarClientes();
                MessageBox.Show("Usuario activado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool IsSelectedRowValid()
        {
            return dgvClientes.SelectedRows.Count > 0;
        }

        private void btnEditarDatos_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione un usuario para editar.");
                return;
            }
            if (dgvClientes.SelectedRows[0].DataBoundItem is not Cliente cliente)
            {
                return;
            }

            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmActualizarClientes(cliente));
            }
        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmRegistroClientes());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.MostrarInicio();
            }
        }
    }
}
