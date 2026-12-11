using AlquilerAudiovisual.Desktop.Contrataciones;
using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Devoluciones;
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
        private readonly GestorDevoluciones gestorDevoluciones = new GestorDevoluciones();
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public FrmRegistroDevolucion(Contratacion contratacion)
        {
            this.contratacion = contratacion;
            InitializeComponent();
            lblValorNumeroContratacion.Text = contratacion.IdContratacion.ToString();

            foreach (Deposito deposito in gestorEquipamiento.LeerDepositos())
            {
                cbLugar.Items.Add(deposito.Nombre);
            }
            CargarEquipos();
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
            if (cbLugar.SelectedIndex == -1)
            {
                MessageBox.Show("Elige un deposito");
                return;
            }

            try
            {
                Devolucion devolucion = new Devolucion
                {
                    Contratacion = contratacion,
                    Fecha = DateOnly.FromDateTime(dtpFecha.Value),
                    Lugar = cbLugar.Text
                };

                int i = 0;
                foreach (SeleccionEquipo seleccion in selecciones)
                {
                    string textoEstado = Convert.ToString(dgvEquipos.Rows[i].Cells["colEstado"].Value) ?? "";
                    string observaciones = Convert.ToString(dgvEquipos.Rows[i].Cells["colObservaciones"].Value) ?? "";
                    string motivo = Convert.ToString(dgvEquipos.Rows[i].Cells["colMotivo"].Value) ?? "";

                    int monto = 0;
                    string textoMonto = (Convert.ToString(dgvEquipos.Rows[i].Cells["colMonto"].Value) ?? "").Trim();
                    if (textoMonto != "")
                    {
                        if (!int.TryParse(textoMonto, out monto) || monto < 0)
                        {
                            MessageBox.Show("El monto de la fila " + (i + 1) + " debe ser un número entero mayor o igual a 0");
                            return;
                        }
                    }

                    EstadoDevolucion estado = EstadoDevolucion.Correcto;
                    if (textoEstado == "Daño")
                    {
                        estado = EstadoDevolucion.Danio;
                    }
                    else if (textoEstado == "Faltante")
                    {
                        estado = EstadoDevolucion.Faltante;
                    }
                    else if (textoEstado == "Requiere mantenimiento")
                    {
                        estado = EstadoDevolucion.RequiereMantenimiento;
                    }

                    VerificacionEquipo verificacion = new VerificacionEquipo
                    {
                        Equipo = seleccion.Equipo,
                        Cantidad = seleccion.Cantidad,
                        Estado = estado,
                        Observaciones = observaciones
                    };

                    if (monto > 0)
                    {
                        ImporteAdicional adicional = new ImporteAdicional
                        {
                            Monto = monto,
                            Motivo = motivo
                        };
                        verificacion.ImportesAdicionales.Add(adicional);
                    }

                    devolucion.Verificaciones.Add(verificacion);
                    i++;
                }
                gestorDevoluciones.AgregarDevolucion(devolucion);
                MessageBox.Show("Devolucion registrada correctamente");
                if (ParentForm is FrmPrincipal principal)
                {
                    principal.MostrarInicio();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (ParentForm is FrmPrincipal principal)
            {
                principal.AbrirEnPanel(new FrmListadoContrataciones());
            }
        }
    }
}
