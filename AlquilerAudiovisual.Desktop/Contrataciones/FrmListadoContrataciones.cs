using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Desktop.Devoluciones;

namespace AlquilerAudiovisual.Desktop.Contrataciones
{
    public partial class FrmListadoContrataciones : Form
    {
        private GestorContrataciones gestorContratacion = new GestorContrataciones();
        public FrmListadoContrataciones()
        {
            InitializeComponent();
            dgvContrataciones.AutoGenerateColumns = false;
            CargarSolicitudes();
        }

        private void CargarSolicitudes()
        {
            dgvContrataciones.DataSource = null;
            dgvContrataciones.DataSource = gestorContratacion.LeerContrataciones();
        }

        private void btnIniciarPreparacion_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para desactivar");
                return;
            }

            if (dgvContrataciones.SelectedRows[0].DataBoundItem is not Contratacion contratacion)
            {
                return;
            }

            if (contratacion.Estado != EstadoContratacion.PendientePreparacion)
            {
                MessageBox.Show("Solo se puede preparar una contratación pendiente de preparación");
                return;
            }
            try
            {
                Preparacion preparacion = new Preparacion
                {
                    Contratacion = contratacion,
                    Estado = EstadoPreparacion.EnCurso
                };

                gestorContratacion.AgregarPreparacion(preparacion);
                CargarSolicitudes();
                MessageBox.Show("Preparación iniciada");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool IsSelectedRowValid()
        {
            return dgvContrataciones.SelectedRows.Count > 0;
        }

        private void btnCompletarPreparacion_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para completar");
                return;
            }

            if (dgvContrataciones.SelectedRows[0].DataBoundItem is not Contratacion contratacion)
            {
                return;
            }

            try
            {
                Preparacion? enCurso = null;
                foreach (var p in gestorContratacion.LeerPreparaciones())
                {
                    if (p.Contratacion.IdContratacion == contratacion.IdContratacion && p.Estado == EstadoPreparacion.EnCurso)
                    {
                        enCurso = p;
                    }
                }

                if (enCurso == null)
                {
                    MessageBox.Show("Esta contratación no tiene una preparación en curso");
                    return;
                }
                enCurso.Estado = EstadoPreparacion.Completada;
                gestorContratacion.ActualizarPreparacion(enCurso);
                CargarSolicitudes();
                MessageBox.Show("Preparación completada");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEntregar_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para completar");
                return;
            }

            if (dgvContrataciones.SelectedRows[0].DataBoundItem is not Contratacion contratacion)
            {
                return;
            }

            try
            {
                contratacion.CambiarEstado(EstadoContratacion.Entregada, "Contratación entregada");
                gestorContratacion.ActualizarContratacion(contratacion);
                CargarSolicitudes();
                MessageBox.Show("Contratación entregada");
            }
            catch (Exception ex)
            {
                CargarSolicitudes();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una contratación para asignar los equipos");
                return;
            }

            if (dgvContrataciones.SelectedRows[0].DataBoundItem is not Contratacion contratacion)
            {
                return;
            }

            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmRegistroDevolucion(contratacion));
            }
        }

        private void btnAsignarEquipos_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una contratación para asignar los equipos");
                return;
            }

            if (dgvContrataciones.SelectedRows[0].DataBoundItem is not Contratacion contratacion)
            {
                return;
            }

            if (contratacion.Estado != EstadoContratacion.EnPreparacion)
            {
                MessageBox.Show("No se puede realizar una preparación de un pedido que no haya sido aceptado aún");
                return;
            }

            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmPreparacionEquipamiento(contratacion));
            }
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (!IsSelectedRowValid())
            {
                MessageBox.Show("Por favor seleccione una solicitud para realizar el pago");
                return;
            }

            if (dgvContrataciones.SelectedRows[0].DataBoundItem is not Contratacion contratacion)
            {
                return;
            }

            if(ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmRegistroPagos(contratacion));
            }
        }
    }
}
