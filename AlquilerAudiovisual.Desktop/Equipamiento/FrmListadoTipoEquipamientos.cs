using AlquilerAudiovisual.Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmListadoTipoEquipamientos : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmListadoTipoEquipamientos()
        {
            InitializeComponent();
            MostrarTipoEquipamiento();
        }

        public void MostrarTipoEquipamiento()
        {
            dgvTipoEquipamiento.DataSource = null;
            dgvTipoEquipamiento.DataSource = gestorEquipamiento.LeerTiposEquipamientos();
        }

        private void btnAgregarTipoEquipamiento_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmRegistrarTipoEquipamiento());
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
