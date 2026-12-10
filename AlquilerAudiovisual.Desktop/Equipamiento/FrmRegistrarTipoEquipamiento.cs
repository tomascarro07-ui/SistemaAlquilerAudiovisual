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
    public partial class FrmRegistrarTipoEquipamiento : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmRegistrarTipoEquipamiento()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            try
            {
                TipoEquipamiento tipo = new TipoEquipamiento
                {
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text
                };
                gestorEquipamiento.AgregarTipoEquipamiento(tipo);
                MessageBox.Show("Tipo de equipamiento registrado correctamente");
                if (ParentForm is FrmPrincipal principal)
                {
                    principal.AbrirEnPanel(new FrmListadoTipoEquipamientos());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmListadoTipoEquipamientos());
            }
        }
    }
}
