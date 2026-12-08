using AlquilerAudiovisual.Dominio;
using AlquilerAudiovisual.Entities.Clientes;
using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Equipamientos;
using AlquilerAudiovisual.Entities.Solicitudes;
using AlquilerAudiovisual.Persistencia.DalDataBase;
using System.ComponentModel;

namespace AlquilerAudiovisual.Desktop.Reportes
{
    public partial class FrmConsultaReportes : Form
    {
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        private readonly GestorContrataciones gestorContrataciones = new GestorContrataciones();
        private readonly GestorClientes gestorClientes = new GestorClientes();
        private readonly GestorSolicitudes gestorSolicitudes = new GestorSolicitudes();
        private const string EQUIPAMIENTO_MAS_ALQUILADO = "Equipamiento más alquilado";
        private const string DISPONIBILIDAD = "Disponibilidad de equipamiento";
        private const string CONTRATACIONES_POR_CLIENTE = "Contrataciones por cliente";
        private const string CUENTAS_POR_COBRAR = "Estado de cuentas por cobrar";
        private const string INCIDENCIAS_DEVOLUCIONES = "Incidencias en devoluciones";
        public FrmConsultaReportes()
        {
            InitializeComponent();

            cbReporte.Items.Add(EQUIPAMIENTO_MAS_ALQUILADO);
            cbReporte.Items.Add(DISPONIBILIDAD);
            cbReporte.Items.Add(CONTRATACIONES_POR_CLIENTE);
            cbReporte.Items.Add(CUENTAS_POR_COBRAR);
            cbReporte.Items.Add(INCIDENCIAS_DEVOLUCIONES);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(dtpDesde.Value > dtpHasta.Value)
            {
                MessageBox.Show("La fecha desde no puede ser mayor que la fecha hasta");
                return;
            }

            try
            {
                if(cbReporte.Text == EQUIPAMIENTO_MAS_ALQUILADO)
                {
                    MostrarMasAlquilado();
                }

                if(cbReporte.Text == DISPONIBILIDAD)
                {
                    MostrarEquiposDisponibles();
                }

                if(cbReporte.Text == CONTRATACIONES_POR_CLIENTE)
                {
                    MostrarContratacionesPorCliente();
                }

                if(cbReporte.Text == CUENTAS_POR_COBRAR)
                {
                    MostrarCuentasPorCobrar();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void MostrarMasAlquilado()
        {
            dgvResultados.Columns.Clear();
            dgvResultados.Rows.Clear();
            dgvResultados.Columns.Add("colTipo", "Tipo de equipamiento");
            dgvResultados.Columns.Add("colUnidades", "Unidades alquiladas");
            dgvResultados.Columns.Add("colContrataciones", "Contrataciones");

            foreach (TipoEquipamiento tipo in gestorEquipamiento.LeerTiposEquipamientos())
            {
                int unidades = 0;
                int contrataciones = 0;

                foreach (Contratacion contratacion in gestorContrataciones.LeerContrataciones())
                {
                    if (contratacion.Estado == EstadoContratacion.Finalizada
                        || contratacion.Estado == EstadoContratacion.Entregada)
                    {
                        foreach (EquipoContratado contratado in gestorContrataciones.LeerEquiposContratados(contratacion.IdContratacion))
                        {
                            if(contratado.TipoEquipamiento.IdTipoEquipamiento == tipo.IdTipoEquipamiento)
                            {
                                unidades += contratado.Cantidad;
                                contrataciones++;
                            }
                        }
                    }
                }
                dgvResultados.Rows.Add(tipo, unidades, contrataciones);
            }
            dgvResultados.Sort(dgvResultados.Columns["colUnidades"], ListSortDirection.Descending);
        }

        private void MostrarEquiposDisponibles()
        {
            dgvResultados.Columns.Clear();
            dgvResultados.Rows.Clear();
            dgvResultados.Columns.Add("colDeposito", "Deposito");
            dgvResultados.Columns.Add("colTipo", "Tipo de equipamiento");
            dgvResultados.Columns.Add("colCantidadTotal", "Cantidad total");
            dgvResultados.Columns.Add("colCantidadComprometida", "Cantidad comprometida");
            dgvResultados.Columns.Add("colCantidadDisponible", "Cantidad disponible");

            foreach (TipoEquipamiento tipo in gestorEquipamiento.LeerTiposEquipamientos())
            {
                int total = 0;
                int comprometida = 0;
                string deposito = "";
                foreach (Equipo equipo in gestorEquipamiento.LeerEquipos())
                {
                    if(tipo.IdTipoEquipamiento == equipo.TipoEquipamiento.IdTipoEquipamiento)
                    {
                        if (equipo is EquipoIdentificable identificable)
                        {
                            total++;
                        }

                        if (equipo is EquipoPorCantidad porCantidad)
                        {
                            total += porCantidad.Stock;
                        }

                        deposito = equipo.Deposito.Nombre;
                    }
                }

                foreach (Contratacion contratacion in gestorContrataciones.LeerContrataciones())
                {
                    if (contratacion.Estado != EstadoContratacion.Finalizada
                        && contratacion.FechaInicioAlquiler <= DateOnly.FromDateTime(dtpHasta.Value)
                        && contratacion.FechaFinAlquiler >= DateOnly.FromDateTime(dtpDesde.Value))
                    {
                        foreach (EquipoContratado contratado in gestorContrataciones.LeerEquiposContratados(contratacion.IdContratacion))
                        {
                            if (contratado.TipoEquipamiento.IdTipoEquipamiento == tipo.IdTipoEquipamiento)
                            {
                                comprometida += contratado.Cantidad;
                            }
                        }
                    }
                }

                int disponible = total - comprometida;
                if(disponible < 0)
                {
                    disponible = 0;
                }

                if(total > 0)
                {
                    dgvResultados.Rows.Add(deposito, tipo, total, comprometida, disponible);
                }
            }
        }

        public void MostrarContratacionesPorCliente()
        {
            dgvResultados.Rows.Clear();
            dgvResultados.Columns.Clear();
            dgvResultados.Columns.Add("colCliente", "Cliente");
            dgvResultados.Columns.Add("colCantidadContrataciones", "Cantidad de contrataciones");
            dgvResultados.Columns.Add("colImporte", "Importe total contratado");
            
            if(DateOnly.FromDateTime(dtpDesde.Value) > DateOnly.FromDateTime(dtpHasta.Value))
            {
                MessageBox.Show($"No se puede ir de {DateOnly.FromDateTime(dtpDesde.Value)} a {DateOnly.FromDateTime(dtpHasta.Value)}");
                return;
            }


            foreach(Cliente cliente in gestorClientes.LeerClientes())
            {
                int contrataciones = 0;
                int importe = 0;
                foreach(Contratacion contratacion in gestorContrataciones.LeerContrataciones())
                {
                    if(contratacion.Fecha >= DateOnly.FromDateTime(dtpDesde.Value) && contratacion.Fecha <= DateOnly.FromDateTime(dtpHasta.Value))
                    {
                        Solicitud? solicitud = gestorSolicitudes.ObtenerSolicitudPorId(contratacion.IdSolicitud);
                        if(solicitud != null && solicitud.Cliente.IdCliente == cliente.IdCliente)
                        {
                            contrataciones++;
                            foreach (CobroTarifa cobro in gestorContrataciones.LeerCobrosTarifas(contratacion.IdContratacion))
                            {
                                importe += cobro.CalcularSubtotal();
                            }
                        }
                    }
                }
                if (contrataciones > 0)
                {
                    dgvResultados.Rows.Add(cliente.Nombre, contrataciones, importe);
                }
            }
        }

        public void MostrarCuentasPorCobrar()
        {
            dgvResultados.Rows.Clear();
            dgvResultados.Columns.Clear();

            dgvResultados.Columns.Add("colContratacion", "Id Contratacion");
            dgvResultados.Columns.Add("colCliente", "Cliente");
            dgvResultados.Columns.Add("colImporte", "Importe total");
            dgvResultados.Columns.Add("colPagos", "Pagos registrados");
            dgvResultados.Columns.Add("colSaldo", "Saldo pendiente");

            foreach (Contratacion contratacion in gestorContrataciones.LeerContrataciones())
            {
                if(contratacion.Estado == EstadoContratacion.Finalizada || contratacion.Estado == EstadoContratacion.Entregada)
                {
                    int importe = 0;
                    foreach (CobroTarifa cobro in gestorContrataciones.LeerCobrosTarifas(contratacion.IdContratacion))
                    {
                        importe += cobro.CalcularSubtotal();
                    }

                    int pagado = 0;
                    foreach (Pago pago in gestorContrataciones.LeerPagos(contratacion.IdContratacion))
                    {
                        pagado += pago.Importe;
                    }

                    int saldo = importe - pagado;
                    Solicitud? solicitud = gestorSolicitudes.ObtenerSolicitudPorId(contratacion.IdSolicitud);
                    if(solicitud != null && saldo > 0)
                    {
                        dgvResultados.Rows.Add(contratacion.IdContratacion, solicitud.Cliente.Nombre, importe, pagado, saldo);
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvResultados.Columns.Clear();
            dgvResultados.Rows.Clear();
        }
    }
}
