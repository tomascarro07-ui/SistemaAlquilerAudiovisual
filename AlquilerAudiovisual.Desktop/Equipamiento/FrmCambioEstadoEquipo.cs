using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Solicitudes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmCambioEstadoEquipo : Form
    {
        private readonly GestorEquipamiento gestor = new GestorEquipamiento();

        public FrmCambioEstadoEquipo()
        {
            InitializeComponent();

        }

        #region MenuStrip
        private void TSMI_Atras_Click(object sender, EventArgs e)
        {
            Application.OpenForms.OfType<FrmPrincipal>().First().WindowState = FormWindowState.Maximized;
            this.Close();
        }
        #endregion

        #region Botones
        private void Btn_Cancelar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
        }

        //Boton Guardar
        private void Btn_Cambiar_Click(object sender, EventArgs e)
        {
            if (CMB_Equipo.SelectedValue == null)
            {
                MessageBox.Show("Seleccioná un equipo");
                return;
            }

            try
            {
                int id = gestor.CambiarEstadoEquipo(
                    (int)CMB_Equipo.SelectedValue,
                    (EstadoEquipo)CMB_NuevoEstado.SelectedItem!,
                    DTP_FechaCambio.Value,
                    Txt_Observaciones.Text.Trim());

                MessageBox.Show($"Estado cambiado. ID del cambio: {id}");

                CargarEquipos();
                LimpiarControles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private void LimpiarControles()
        {
            CMB_NuevoEstado.SelectedIndex = 0;
            Txt_Observaciones.Text = string.Empty;
            DTP_FechaCambio.Value = DateTime.Now;
        }

        private void FrmCambioEstadoEquipo_Load(object sender, EventArgs e)
        {
            CMB_Equipo.DropDownStyle = ComboBoxStyle.DropDownList;
            CMB_NuevoEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            CMB_NuevoEstado.DataSource = Enum.GetValues(typeof(EstadoEquipo));

            CargarEquipos();
            LimpiarControles();
        }

        private void CargarEquipos()
        {
            CMB_Equipo.DisplayMember = "Texto";
            CMB_Equipo.ValueMember = "Id";
            CMB_Equipo.DataSource = gestor.LeerEquipos().Select(e => new
            {
                Id = e.IdEquipo,
                Texto = $"{e.IdEquipo} - {e.Marca} {e.Modelo} ({e.Estado})"
            }).ToList();
        }

        private void CMB_Equipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Txt_IdCambioEstado.Text = CMB_Equipo.SelectedValue?.ToString();
        }

        private void TSMI_ListadoEquipo_Click(object sender, EventArgs e)
        {
            FrmListadoEquipos listadoEquipos = new FrmListadoEquipos();
            listadoEquipos.Show();
            this.Close();
        }
    }
}
