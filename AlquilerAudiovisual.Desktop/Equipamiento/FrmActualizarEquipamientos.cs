using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Clientes;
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
    public partial class FrmActualizarEquipamientos : Form
    {
        private readonly Equipo equipo;
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmActualizarEquipamientos(Equipo equipo)
        {
            this.equipo = equipo;
            InitializeComponent();
            MostrarDepositos();
            lblStock.Hide();
            nudStock.Hide();

            txtMarca.Text = equipo.Marca;
            txtModelo.Text = equipo.Modelo;
            cbDeposito.Text = equipo.Deposito.Nombre;
            if (equipo is EquipoPorCantidad porCantidad)
            {
                lblStock.Show();
                nudStock.Show();
                nudStock.Value = porCantidad.Stock;
            }
        }

        private void MostrarDepositos()
        {
            cbDeposito.Items.Clear();
            foreach (Deposito deposito in gestorEquipamiento.LeerDepositos())
            {
                cbDeposito.Items.Add(deposito);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbDeposito.SelectedItem is not Deposito deposito)
                {
                    MessageBox.Show("Seleccione un deposito");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMarca.Text) || string.IsNullOrWhiteSpace(txtModelo.Text))
                {
                    MessageBox.Show("La marca y el modelo son obligatorios");
                    return;
                }

                equipo.Marca = txtMarca.Text;
                equipo.Modelo = txtModelo.Text;
                equipo.Deposito = deposito;

                if (equipo is EquipoPorCantidad porCantidad)
                {
                    porCantidad.Stock = (int)nudStock.Value;
                    gestorEquipamiento.ActualizarEquipoPorCantidad(porCantidad);
                }

                if (equipo is EquipoIdentificable identificable)
                {
                    gestorEquipamiento.ActualizarEquipoIdentificable(identificable);
                }

                MessageBox.Show("Equipo actualizado");
                if (ParentForm is FrmPrincipal principal)
                {
                    principal.AbrirEnPanel(new FrmListadoEquipos());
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
                principal.AbrirEnPanel(new FrmListadoEquipos());
            }
        }
    }
}
