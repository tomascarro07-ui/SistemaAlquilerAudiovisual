using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Enumerados;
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
            MostrarEquipos();

            foreach(EstadoEquipo estado in Enum.GetValues(typeof(EstadoEquipo)))
            {
                if(estado != EstadoEquipo.Alquilado 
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
    }
}
