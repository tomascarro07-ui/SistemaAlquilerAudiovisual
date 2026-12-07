using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Equipamientos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmListadoDepositos : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmListadoDepositos()
        {
            InitializeComponent();
            dgvDepositos.AutoGenerateColumns = false;
            MostrarDepositos();
        }

        public void MostrarDepositos()
        {
            dgvDepositos.DataSource = null;
            dgvDepositos.DataSource = gestorEquipamiento.LeerDepositos();
        }

        private void btnEditarDatos_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAgregarDeposito_Click(object sender, EventArgs e)
        {
            if(ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmRegistrarDepositos());
            }
        }
    }
}
