using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Equipamientos;

namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmRegistroEquipos : Form
    {
        private const string INDIVIDUAL = "Equipo individual";
        private const string POR_CANTIDAD = "Por cantidad";
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmRegistroEquipos()
        {
            InitializeComponent();
            cbModalidad.Items.Add(INDIVIDUAL);
            cbModalidad.Items.Add(POR_CANTIDAD);
            MostrarDepositos();
            MostrarProductos();

            lblStock.Visible = false;
            nudStock.Visible = false;
            lblNumeroSerie.Visible = false;
            txtNumeroSerie.Visible = false;
            lblCodigoInterno.Visible = false;
            txtCodigoInterno.Visible = false;
        }

        public void MostrarDepositos()
        {
            cbDeposito.Items.Clear();
            foreach (Deposito deposito in gestorEquipamiento.LeerDepositos())
            {
                cbDeposito.Items.Add(deposito);
            }
        }

        public void MostrarProductos()
        {
            cbTipoEquipamiento.Items.Clear();
            foreach (TipoEquipamiento tipo in gestorEquipamiento.LeerTiposEquipamientos())
            {
                cbTipoEquipamiento.Items.Add(tipo);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.MostrarInicio();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text) || string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show("La marca y el modelo son obligatorios");
                return;
            }

            if (cbDeposito.SelectedItem is not Deposito deposito)
            {
                MessageBox.Show("Seleccione un deposito");
                return;
            }

            if (cbTipoEquipamiento.SelectedItem is not TipoEquipamiento tipo)
            {
                MessageBox.Show("Seleccione un tipo de equipamiento");
                return;
            }

            if (cbModalidad.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione si el equipo es individual o por cantidad");
                return;
            }

            try
            {
                List<Caracteristica> caracteristicas = new List<Caracteristica>();
                if (!string.IsNullOrWhiteSpace(txtCaracteristica.Text) && !string.IsNullOrWhiteSpace(txtValorCaracteristica.Text))
                {
                    caracteristicas.Add(new Caracteristica 
                    { 
                        Nombre = txtCaracteristica.Text, 
                        Valor = txtValorCaracteristica.Text 
                    });
                }
                if (cbModalidad.Text == INDIVIDUAL)
                {
                    EquipoIdentificable equipo = new EquipoIdentificable
                    (
                        0,
                        txtMarca.Text,
                        txtModelo.Text,
                        txtDescripcion.Text,
                        EstadoEquipo.Disponible,
                        caracteristicas,
                        tipo,
                        deposito,
                        txtNumeroSerie.Text,
                        txtCodigoInterno.Text
                    );
                    gestorEquipamiento.AgregarEquipoIdentificable(equipo);
                } 

                if(cbModalidad.Text == POR_CANTIDAD)
                {
                    EquipoPorCantidad equipo = new EquipoPorCantidad
                    (
                        0,
                        txtMarca.Text,
                        txtModelo.Text,
                        txtDescripcion.Text,
                        EstadoEquipo.Disponible,
                        caracteristicas,
                        tipo,
                        deposito,
                        (int)nudStock.Value
                    );
                    gestorEquipamiento.AgregarEquipoPorCantidad(equipo);
                }

                MessageBox.Show("Equipo registrado correctamente");
                if (ParentForm is FrmPrincipal principal)
                {
                    principal.AbrirEnPanel(new FrmListadoEquipos());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cbModalidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esIndividual = cbModalidad.Text == INDIVIDUAL;
            bool esPorCantidad = cbModalidad.Text == POR_CANTIDAD;

            lblNumeroSerie.Visible = esIndividual;
            txtNumeroSerie.Visible = esIndividual;
            lblCodigoInterno.Visible = esIndividual;
            txtCodigoInterno.Visible = esIndividual;

            lblStock.Visible = esPorCantidad;
            nudStock.Visible = esPorCantidad;
        }
    }
}
