using AlquilerAudiovisual.Dominio;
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
            MostrarEquipos();
        }

        public void MostrarEquipos()
        {
            dgvEquipos.Rows.Clear();
            foreach(Equipo equipo in gestorEquipamiento.LeerEquipos())
            {
                string serie = "";
                string stock = "";
                string codigo = "";

                if(equipo is EquipoIdentificable identificable)
                {
                    serie = identificable.NumeroSerie;
                    codigo = identificable.CodigoInterno;
                }

                if(equipo is EquipoPorCantidad porCantidad)
                {
                    stock = porCantidad.Stock.ToString();
                }

                dgvEquipos.Rows.Add(equipo.IdEquipo, equipo.TipoEquipamiento.Nombre, equipo.Marca, equipo.Modelo,
                    equipo.Estado, equipo.Deposito.Nombre, serie, codigo, stock);
            }
        }

        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            if(ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmRegistroEquipos());
            }
        }
    }
}
