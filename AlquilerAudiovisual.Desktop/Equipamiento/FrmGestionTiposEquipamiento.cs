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
    public partial class FrmGestionTiposEquipamiento : Form
    {
        private readonly GestorEquipamiento gestor = new GestorEquipamiento();

        public FrmGestionTiposEquipamiento()
        {
            InitializeComponent();
        }

        private void FrmGestionTiposEquipamiento_Load(object sender, EventArgs e)
        {
            DGV_TipoEquipamientos.ReadOnly = true;
            DGV_TipoEquipamientos.AllowUserToAddRows = false;
            DGV_TipoEquipamientos.RowHeadersVisible = false;
            DGV_TipoEquipamientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_TipoEquipamientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarTipos();
            this.ActiveControl = TXT_Nombre;
        }

        private void CargarTipos()
        {
            try
            {
                DGV_TipoEquipamientos.DataSource = gestor.LeerTiposEquipamientos();
                DGV_TipoEquipamientos.Columns["IdTipoEquipamiento"]!.HeaderText = "Id";
                DGV_TipoEquipamientos.Columns["Descripcion"]!.HeaderText = "Descripción";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los tipos de equipamiento: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarControles()
        {
            TXT_Nombre.Clear();
            TXT_Descripcion.Clear();
            DGV_TipoEquipamientos.ClearSelection();
            TXT_Nombre.Focus();
        }

        private void LimpiarCampos()
        {
            TXT_Nombre.Clear();
            TXT_Descripcion.Clear();
            TXT_Nombre.Focus();
        }

        #region Botones
        private void BTN_Agreagar_Click(object sender, EventArgs e)
        {
            try
            {
                TipoEquipamiento tipo = new TipoEquipamiento
                {
                    Nombre = TXT_Nombre.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(TXT_Descripcion.Text) ? null : TXT_Descripcion.Text.Trim()
                };

                int id = gestor.AgregarTipoEquipamiento(tipo);

                CargarTipos();
                LimpiarCampos();

                DialogResult dialogResult = MessageBox.Show($"Tipo de equipamiento agregado. ID: {id}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar el tipo de equipamiento: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void BTN_Cancelar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
        } 
        #endregion

        #region MenuStrip
        private void TSMI_Atras_Click(object sender, EventArgs e)
        {
            Application.OpenForms.OfType<FrmPrincipal>().First().WindowState = FormWindowState.Maximized;
            this.Close();
        }
        #endregion
    }
}
