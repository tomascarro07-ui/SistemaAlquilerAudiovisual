using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmGestionTiposEquipamiento : Form
    {
        public FrmGestionTiposEquipamiento()
        {
            InitializeComponent();
        }

        private void FrmGestionTiposEquipamiento_Load(object sender, EventArgs e)
        {

        }

        #region Botones
        private void BTN_Agreagar_Click(object sender, EventArgs e)
        {

        }

        private void BTN_Cancelar_Click(object sender, EventArgs e)
        {

        } 
        #endregion

        #region MenuStrip
        private void TSMI_Atras_Click(object sender, EventArgs e)
        {
            Application.OpenForms.OfType<FrmPrincipal>().First().WindowState = FormWindowState.Maximized;
            this.Close();
        }

        private void TSMI_ListarTipoEq_Click(object sender, EventArgs e)
        {

        } 
        #endregion
    }
}
