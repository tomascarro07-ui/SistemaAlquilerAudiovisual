using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Equipamientos;
using AlquilerAudiovisual.Persistencia.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmGestionDepositos : Form
    {
        private readonly GestorEquipamiento gestor = new GestorEquipamiento();

        public FrmGestionDepositos()
        {
            InitializeComponent();
        }

        private void FrmGestionDepositos_Load(object sender, EventArgs e)
        {
            ConfigurarGrilla();
            CargarDepositos();
            this.ActiveControl = TXT_NombreDeposito;
        }

        private void ConfigurarGrilla()
        {
            DGV_ListaDepositos.AutoGenerateColumns = true;
            DGV_ListaDepositos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_ListaDepositos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_ListaDepositos.MultiSelect = false;
            DGV_ListaDepositos.ReadOnly = true;
            DGV_ListaDepositos.AllowUserToAddRows = false;
            DGV_ListaDepositos.AllowUserToDeleteRows = false;
            DGV_ListaDepositos.RowHeadersVisible = false;
        }

        private void CargarDepositos()
        {
            try
            {
                List<Deposito> depositos = gestor.LeerDepositos();

                DGV_ListaDepositos.DataSource = depositos.Select(d => new
                {
                    Id = d.IdDeposito,
                    d.Nombre,
                    Direccion = d.Direccion
                }).ToList();

                DGV_ListaDepositos.Columns["Direccion"]!.HeaderText = "Dirección";

                int proximoId = depositos.Count == 0 ? 1 : depositos.Max(d => d.IdDeposito) + 1;
                TXT_IdDeposito.Text = proximoId.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region MenusStripButtons
        private void TSMI_Atras_Click(object sender, EventArgs e)
        {
            Application.OpenForms.OfType<FrmPrincipal>().First().WindowState = FormWindowState.Maximized;
            this.Close();
        }
        #endregion

        #region Botones
        private void BTN_AgregarDeposito_Click(object sender, EventArgs e)
        {
            try
            {
                Deposito deposito = new Deposito
                {
                    Nombre = TXT_NombreDeposito.Text.Trim(),
                    Direccion = TXT_DireccionDeposito.Text.Trim()
                };

                int id = gestor.AgregarDeposito(deposito);

                MessageBox.Show($"Depósito agregado con éxito. ID: {id}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CargarDepositos();
            LimipiarCampos();
        }

        //Boton Eliminar, cambiar despues.
        private void BTN_Cancelar_Click(object sender, EventArgs e)
        {
            int id = (int)DGV_ListaDepositos.CurrentRow!.Cells["Id"].Value!;

            if (MessageBox.Show("¿Eliminar el depósito seleccionado?", "Eliminar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                gestor.EliminarDeposito(id);
                CargarDepositos();
                BTN_EliminarDireccion.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DGV_ListaDepositos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BTN_EliminarDireccion.Enabled = e.RowIndex >= 0;
        }

        public void LimipiarCampos()
        {
            TXT_NombreDeposito.Clear();
            TXT_DireccionDeposito.Clear();
            TXT_NombreDeposito.Focus();
        }
        #endregion
    }
}
