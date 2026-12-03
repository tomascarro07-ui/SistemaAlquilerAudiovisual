using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Equipamientos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;

namespace AlquilerAudiovisual.Desktop.Equipamiento
{
    public partial class FrmListadoEquipos : Form
    {
        private readonly GestorEquipamiento gestor = new GestorEquipamiento();

        public FrmListadoEquipos()
        {
            InitializeComponent();
        }

        private void FrmListadoEquipos_Load(object sender, EventArgs e)
        {
            ConfigurarGrilla();
            CargarEquipos();
        }

        private void ConfigurarGrilla()
        {
            DGV_ListadoEquipos.AutoGenerateColumns = true;
            DGV_ListadoEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_ListadoEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_ListadoEquipos.MultiSelect = false;
            DGV_ListadoEquipos.ReadOnly = true;
            DGV_ListadoEquipos.AllowUserToAddRows = false;
            DGV_ListadoEquipos.AllowUserToDeleteRows = false;
            DGV_ListadoEquipos.RowHeadersVisible = false;
        }

        private void CargarEquipos()
        {
            try
            {
                List<Equipo> equipos = gestor.LeerEquipos();

                DGV_ListadoEquipos.DataSource = equipos.Select(eq => new
                {
                    Id = eq.IdEquipo,
                    eq.Marca,
                    eq.Modelo,
                    eq.Descripcion,
                    Tipo = eq.TipoEquipamiento.Nombre,
                    Deposito = eq.Deposito.Nombre,
                    eq.Estado,
                    NumeroSerie = (eq as EquipoIdentificable)?.NumeroSerie,
                    CodigoInterno = (eq as EquipoIdentificable)?.CodigoInterno,
                    Stock = (eq as EquipoPorCantidad)?.Stock
                }).ToList();

                DGV_ListadoEquipos.Columns["Descripcion"]!.HeaderText = "Descripción";
                DGV_ListadoEquipos.Columns["Deposito"]!.HeaderText = "Depósito";
                DGV_ListadoEquipos.Columns["NumeroSerie"]!.HeaderText = "N.º de serie";
                DGV_ListadoEquipos.Columns["CodigoInterno"]!.HeaderText = "Código interno";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region MenuStrip
        private void TSMI_Atras_Click(object sender, EventArgs e)
        {
            Application.OpenForms.OfType<FrmPrincipal>().First().WindowState = FormWindowState.Maximized;
            this.Close();
        }

        private void TSMI_AgregarEquipo_Click(object sender, EventArgs e)
        {
            FrmRegistroEquipos frmRegistroEquipos = new FrmRegistroEquipos();
            frmRegistroEquipos.Show();
            this.Close();
            
        } 
        #endregion
    }
}
