using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Enumerados;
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
    public partial class FrmCambioEstadoEquipo : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmCambioEstadoEquipo()
        {
            InitializeComponent();
            dgvEquipos.AutoGenerateColumns = false;
            txtObservaciones.MaxLength = 200;
            MostrarEquipos();

            foreach (EstadoEquipo estado in Enum.GetValues(typeof(EstadoEquipo)))
            {
                if (estado != EstadoEquipo.Alquilado
                    && estado != EstadoEquipo.EnPreparacion
                    && estado != EstadoEquipo.Reservado)
                {
                    cbEstado.Items.Add(estado);
                }
            }
        }

        public void MostrarEquipos()
        {
            dgvEquipos.DataSource = null;
            dgvEquipos.DataSource = gestorEquipamiento.LeerEquipos();
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (dgvEquipos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un equipo");
                return;
            }

            if (dgvEquipos.SelectedRows[0].DataBoundItem is not Equipo equipo)
            {
                MessageBox.Show("Seleccione un equipo");
                return;
            }

            if (cbEstado.SelectedItem is not EstadoEquipo nuevo)
            {
                MessageBox.Show("Seleccione un estado para el equipo");
                return;
            }

            if (equipo.Estado == EstadoEquipo.EnPreparacion || equipo.Estado == EstadoEquipo.Alquilado)
            {
                MessageBox.Show("No se puede cambiar el estado de un equipo que está en preparación o alquilado");
                return;
            }

            try
            {
                equipo.CambiarEstado(nuevo, txtObservaciones.Text);
                if (equipo is EquipoIdentificable identificable)
                {
                    gestorEquipamiento.ActualizarEquipoIdentificable(identificable);
                }

                if (equipo is EquipoPorCantidad porCantidad)
                {
                    gestorEquipamiento.ActualizarEquipoPorCantidad(porCantidad);
                }

                MessageBox.Show("Estado actualizado");
                txtObservaciones.Clear();
                MostrarEquipos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}