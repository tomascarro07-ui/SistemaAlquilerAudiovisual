using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Equipamientos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AlquilerAudiovisual.Desktop.Devoluciones
{
    public partial class FrmRegistroDevolucion : Form
    {
        private readonly Contratacion contratacion;
        private readonly List<SeleccionEquipo> selecciones = new List<SeleccionEquipo>();
        private readonly GestorContrataciones gestorContrataciones = new GestorContrataciones();
        public FrmRegistroDevolucion(Contratacion contratacion)
        {
            this.contratacion = contratacion;
            InitializeComponent();
            CargarEquipos();
            lblValorNumeroContratacion.Text = contratacion.IdContratacion.ToString();
        }

        private void CargarEquipos()
        {
            dgvEquipos.Rows.Clear();
            selecciones.Clear();

            foreach (Preparacion preparacion in gestorContrataciones.LeerPreparaciones())
            {
                if (preparacion.Contratacion.IdContratacion == contratacion.IdContratacion
                    && preparacion.Estado == EstadoPreparacion.Completada)
                {
                    foreach (SeleccionEquipo seleccion in gestorContrataciones.LeerSeleccionesEquipos(preparacion.IdPreparacion))
                    {
                        dgvEquipos.Rows.Add(seleccion.Equipo.ToString(), seleccion.Cantidad, "Correcto", "Sin novedades");
                        selecciones.Add(seleccion);
                    }
                }
            }
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            if (dgvEquipos.SelectedRows[0].DataBoundItem is not Equipo equipo)
            {
                MessageBox.Show("Elige un equipo");
                return;
            }
        }
    }
}
