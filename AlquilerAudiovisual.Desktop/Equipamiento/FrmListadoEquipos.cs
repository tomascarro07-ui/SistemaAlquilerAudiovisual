using AlquilerAudiovisual.Desktop.Contrataciones;
using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Clientes;
using AlquilerAudiovisual.Entities.Equipamientos;
using System.Configuration;

namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmListadoEquipos : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmListadoEquipos()
        {
            InitializeComponent();
            cbVerTipos.SelectedIndex = 0;
            MostrarEquipos();
        }

        private void cbVerTipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarEquipos();
        }

        public void MostrarEquipos()
        {
            dgvEquipos.Rows.Clear();
            List<Equipo> equipos = gestorEquipamiento.LeerEquipos();
            string? filtro = cbVerTipos.SelectedItem as string;
            if (filtro != null && filtro != "Todos")
            {
                equipos = equipos.Where(e => e.Estado.ToString() == filtro).ToList();
            }
            foreach (Equipo equipo in equipos)
            {
                string serie = "";
                string stock = "";
                string codigo = "";

                if (equipo is EquipoIdentificable identificable)
                {
                    serie = identificable.NumeroSerie;
                    codigo = identificable.CodigoInterno;
                }

                if (equipo is EquipoPorCantidad porCantidad)
                {
                    stock = porCantidad.Stock.ToString();
                }


                string caracteristicas = "";
                foreach (Caracteristica caracteristica in equipo.Caracteristicas)
                {
                    caracteristicas += caracteristica.Nombre + ": " + caracteristica.Valor;
                }

                dgvEquipos.Rows.Add(equipo.IdEquipo, equipo.TipoEquipamiento.Nombre, equipo.Marca, equipo.Modelo,
                equipo.Estado, equipo.Deposito.Nombre, serie, caracteristicas, codigo, stock);
            }
        }

        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmRegistroEquipos());
            }
        }

        private void btnEditarDatos_Click(object sender, EventArgs e)
        {
            if (dgvEquipos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un equipo");
                return;
            }

            int idEquipo = Convert.ToInt32(dgvEquipos.SelectedRows[0].Cells["IdEquipo"].Value);
            Equipo? equipo = gestorEquipamiento.ObtenerEquipoPorId(idEquipo);

            if (equipo == null)
            {
                MessageBox.Show("No se encontro el equipo");
                return;
            }

            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmActualizarEquipamientos(equipo));
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmPrincipal());
            }
        }
    }
}
