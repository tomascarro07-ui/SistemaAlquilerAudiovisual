using AlquilerAudiovisual.Desktop.Clientes;
using AlquilerAudiovisual.Desktop.Contrataciones;
using AlquilerAudiovisual.Desktop.Devoluciones;
using AlquilerAudiovisual.Desktop.Equipamiento;
using AlquilerAudiovisual.Desktop.Reportes;
using AlquilerAudiovisual.Desktop.Solicitudes;
using AlquilerAudiovisual.Entities.Enumerados;

namespace AlquilerAudiovisual.Desktop
{
    public partial class FrmPrincipal : Form
    {
        private Form? formActual;

        public void AbrirEnPanel(Form formulario)
        {
            formActual?.Close();          // cierra el que estaba abierto
            formActual = formulario;
            formulario.TopLevel = false;  // lo vuelve "hijo" en vez de ventana
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(formulario);
            formulario.BringToFront();
            formulario.Show();
        }
        private void AplicarRol()
        {
            if (Sesion.UsuarioActual == null)
            {
                return;
            }

            bool esAdministrativo = Sesion.UsuarioActual.Rol == RolUsuario.Administrativo;

            clientesToolStripMenuItem.Visible = esAdministrativo;
            solicitudesToolStripMenuItem.Visible = esAdministrativo;
            reportesToolStripMenuItem.Visible = esAdministrativo;
            registroDeTarifasToolStripMenuItem.Visible = esAdministrativo;
            equipamientoToolStripMenuItem.Visible = !esAdministrativo;
            Text = Text + " - " + Sesion.UsuarioActual.NombreUsuario;
        }
        public void MostrarInicio()
        {
            formActual?.Close();
            formActual = null;
        }
        public FrmPrincipal()
        {
            InitializeComponent();
            AplicarRol();
        }

        private void listadoDeClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmListadoClientes());
        }

        private void registrarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmRegistroClientes());
        }

        private void listadoDeSolicitudesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmListadoSolicitudes());
        }

        private void registrarSolicitudToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmRegistroSolicitudes());
        }

        private void listadoDeContratacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmListadoContrataciones());
        }

        private void registroDeTarifasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmRegistroTarifas());
        }

        private void listadoDeEquiposToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmListadoEquipos());
        }

        private void registrarEquipoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmRegistroEquipos());
        }

        private void depósitosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmListadoDepositos());
        }

        private void tiposDeEquipamientoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmListadoTipoEquipamientos());
        }

        private void cambioDeEstadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmCambioEstadoEquipo());
        }

        private void consultarReportesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AbrirEnPanel(new FrmConsultaReportes());
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
