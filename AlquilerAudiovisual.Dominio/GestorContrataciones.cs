using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Devoluciones;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Equipamientos;
using AlquilerAudiovisual.Entities.Solicitudes;
using AlquilerAudiovisual.Persistencia.DalDataBase;
using AlquilerAudiovisual.Persistencia.Interfaces;

namespace AlquilerAudiovisual.Dominio
{
    public class GestorContrataciones
    {
        private readonly IDalContratacion dalContratacion = new ContratacionDb();
        private readonly IDalSolicitud dalSolicitud = new SolicitudDb();
        private readonly IDalDevolucion dalDevolucion = new DevolucionDb();
        private readonly IDalEquipamiento dalEquipamiento = new EquipamientoDb();
        private readonly GestorSolicitudes gestorSolicitudes = new GestorSolicitudes();
        private readonly GestorEquipamiento gestorEquipamiento = new GestorEquipamiento();
        public int AgregarContratacion(Contratacion contratacion)
        {
            if (contratacion.FechaFinAlquiler < contratacion.FechaInicioAlquiler)
            {
                throw new Exception("La fecha de fin del alquiler no puede ser anterior a la de inicio");
            }

            Solicitud? solicitud = dalSolicitud.ObtenerSolicitudPorId(contratacion.IdSolicitud);
            if (solicitud == null)
            {
                throw new Exception("La solicitud no existe");
            }

            if (solicitud.Estado != EstadoSolicitud.Aceptada)
            {
                throw new Exception("Solo se puede contratar una solicitud aceptada");
            }

            if (dalContratacion.LeerContrataciones().Any(c => c.IdSolicitud == contratacion.IdSolicitud))
            {
                throw new Exception("La solicitud ya tiene una contratación");
            }

            foreach (DetalleSolicitud detalleSolicitud in dalSolicitud.LeerDetallesSolicitud(contratacion.IdSolicitud))
            {
                EquipoContratado equipo = new EquipoContratado
                {
                    Cantidad = detalleSolicitud.Cantidad,
                    TipoEquipamiento = detalleSolicitud.TipoEquipamiento
                };
                contratacion.EquiposContratados.Add(equipo);
            }

            foreach (EquipoContratado equipo in contratacion.EquiposContratados)
            {
                int disponible = gestorSolicitudes.CalcularDisponibilidad(equipo.TipoEquipamiento, contratacion.FechaInicioAlquiler, contratacion.FechaFinAlquiler);
                if (disponible < equipo.Cantidad)
                {
                    throw new Exception($"No hay disponibilidad de {equipo.TipoEquipamiento.Nombre}: se piden {equipo.Cantidad} y hay {disponible}");
                }
            }

            int diasAlquiler = contratacion.FechaFinAlquiler.DayNumber - contratacion.FechaInicioAlquiler.DayNumber + 1;
            List<Tarifa> tarifas = dalContratacion.LeerTarifas();
            foreach (EquipoContratado equipo in contratacion.EquiposContratados)
            {
                Tarifa? tarifaEncontrada = null;
                foreach (Tarifa tarifa in tarifas)
                {
                    if (tarifa.TipoEquipamiento.IdTipoEquipamiento == equipo.TipoEquipamiento.IdTipoEquipamiento
                        && tarifa.TipoEvento.IdTipoEvento == solicitud.TipoEvento.IdTipoEvento
                        && tarifa.TipoCliente.IdTipoCliente == solicitud.Cliente.TipoCliente.IdTipoCliente
                        && tarifa.FechaInicio <= contratacion.Fecha
                        && contratacion.Fecha <= tarifa.FechaFin)
                    {
                        tarifaEncontrada = tarifa;
                    }
                }

                if (tarifaEncontrada == null)
                {
                    throw new Exception($"No hay una tarifa vigente para {equipo.TipoEquipamiento.Nombre}");
                }

                CobroTarifa cobro = new CobroTarifa
                {
                    CantidadUnidades = equipo.Cantidad,
                    PrecioAplicado = (int)tarifaEncontrada.PrecioVigente * diasAlquiler,
                    Tarifa = tarifaEncontrada
                };
                contratacion.CobrosTarifas.Add(cobro);
            }

            int idContratacion = dalContratacion.AgregarContratacion(contratacion);
            foreach (EquipoContratado equipo in contratacion.EquiposContratados)
            {
                AgregarEquipoContratado(idContratacion, equipo);
            }

            foreach (CobroTarifa cobro in contratacion.CobrosTarifas)
            {
                AgregarCobroTarifa(idContratacion, cobro);
            }

            return idContratacion;
        }

        public bool ActualizarContratacion(Contratacion contratacion)
        {
            bool seEntrega = false;

            if (contratacion.FechaFinAlquiler < contratacion.FechaInicioAlquiler)
            {
                throw new Exception("La fecha de fin del alquiler no puede ser anterior a la de inicio");
            }

            Contratacion? actual = dalContratacion.ObtenerContratacionPorId(contratacion.IdContratacion);
            if (actual == null)
            {
                throw new Exception("La contratacion no existe");
            }

            if (contratacion.IdSolicitud != actual.IdSolicitud)
            {
                throw new Exception("No se puede cambiar la solicitud de una contratacion");
            }

            if (contratacion.FechaInicioAlquiler != actual.FechaInicioAlquiler || contratacion.FechaFinAlquiler != actual.FechaFinAlquiler)
            {
                if (actual.Estado != EstadoContratacion.PendientePreparacion)
                {
                    throw new Exception("Solo se puede modificar las fechas de una contratacion pendiente de preparación");
                }
            }

            if (contratacion.Estado != actual.Estado)
            {
                EstadoContratacion desde = actual.Estado;
                EstadoContratacion hasta = contratacion.Estado;

                bool transicionValida = false;

                if (desde == EstadoContratacion.PendientePreparacion && hasta == EstadoContratacion.EnPreparacion)
                {
                    transicionValida = true;
                }

                if (desde == EstadoContratacion.EnPreparacion && hasta == EstadoContratacion.PreparacionCompletada)
                {
                    transicionValida = true;
                }

                if (desde == EstadoContratacion.PreparacionCompletada && hasta == EstadoContratacion.Entregada)
                {
                    transicionValida = true;
                }

                if (desde == EstadoContratacion.EnPreparacion && hasta == EstadoContratacion.PendientePreparacion)
                {
                    transicionValida = true;
                }

                if (desde == EstadoContratacion.Entregada && hasta == EstadoContratacion.Finalizada)
                {
                    transicionValida = true;
                }

                if (!transicionValida)
                {
                    throw new Exception($"No se puede pasar de {desde} a {hasta}");
                }

                if (contratacion.Estado == EstadoContratacion.Entregada)
                {
                    bool totalEquipamientoEntregado = false;
                    foreach (var preparacion in dalContratacion.LeerPreparaciones())
                    {
                        if (preparacion.Contratacion.IdContratacion == contratacion.IdContratacion && preparacion.Estado == EstadoPreparacion.Completada)
                        {
                            totalEquipamientoEntregado = true;
                        }
                    }
                    if (!totalEquipamientoEntregado)
                    {
                        throw new Exception("La preparación del equipamiento todavía no está completa");
                    }
                    seEntrega = true;
                }

                if (contratacion.Estado == EstadoContratacion.Finalizada)
                {
                    bool tieneRegistradaDevolucion = false;
                    foreach (var devolucion in dalDevolucion.LeerDevoluciones())
                    {
                        if (devolucion.Contratacion.IdContratacion == contratacion.IdContratacion)
                        {
                            tieneRegistradaDevolucion = true;
                        }
                    }

                    if (!tieneRegistradaDevolucion)
                    {
                        throw new Exception("No se puede finalizar una contratación sin registrar su devolución");
                    }
                }
            }
            bool actualizada = dalContratacion.ActualizarContratacion(contratacion);

            if (seEntrega)
            {
                foreach (Preparacion preparacion in dalContratacion.LeerPreparaciones())
                {
                    if (preparacion.Contratacion.IdContratacion == contratacion.IdContratacion && preparacion.Estado == EstadoPreparacion.Completada)
                    {
                        foreach (SeleccionEquipo seleccion in dalEquipamiento.LeerSeleccionesEquipos(preparacion.IdPreparacion))
                        {
                            gestorEquipamiento.CambiarEstadoEquipo(seleccion.Equipo.IdEquipo, EstadoEquipo.Alquilado, "Entregado al cliente");
                        }
                    }
                }
            }

            return actualizada;
        }

        public List<Contratacion> LeerContrataciones()
        {
            return dalContratacion.LeerContrataciones();
        }

        public int AgregarPreparacion(Preparacion preparacion)
        {
            Contratacion? contratacion = dalContratacion.ObtenerContratacionPorId(preparacion.Contratacion.IdContratacion);
            if (contratacion == null)
            {
                throw new Exception("La contratación no existe");
            }

            if (contratacion.Estado != EstadoContratacion.PendientePreparacion)
            {
                throw new Exception("Solo se puede preparar una contratación pendiente de preparación");
            }
            if (preparacion.Estado != EstadoPreparacion.EnCurso)
            {
                throw new Exception("Una preparación nueva debe estar en curso");
            }

            int idPreparacion = dalContratacion.AgregarPreparacion(preparacion);
            contratacion.CambiarEstado(EstadoContratacion.EnPreparacion, "Preparacion iniciada");
            dalContratacion.ActualizarContratacion(contratacion);
            return idPreparacion;
        }

        public bool ActualizarPreparacion(Preparacion preparacion)
        {
            Preparacion? actual = dalContratacion.LeerPreparaciones().FirstOrDefault(p => p.IdPreparacion == preparacion.IdPreparacion);
            if (actual == null)
            {
                throw new Exception("La preparación no existe");
            }

            if (preparacion.Contratacion.IdContratacion != actual.Contratacion.IdContratacion)
            {
                throw new Exception("No se puede cambiar la contratacion de una preparación");
            }

            if (actual.Estado != EstadoPreparacion.EnCurso)
            {
                throw new Exception("Solo se puede modificar una preparación en curso");
            }

            if (preparacion.Estado == EstadoPreparacion.Completada)
            {
                List<SeleccionEquipo> selecciones = dalEquipamiento.LeerSeleccionesEquipos(preparacion.IdPreparacion);
                foreach (EquipoContratado contratado in dalEquipamiento.LeerEquiposContratados(actual.Contratacion.IdContratacion))
                {
                    int asignados = 0;
                    foreach (SeleccionEquipo seleccion in selecciones)
                    {
                        if (seleccion.Equipo.TipoEquipamiento.IdTipoEquipamiento == contratado.TipoEquipamiento.IdTipoEquipamiento)
                        {
                            asignados += seleccion.Cantidad;
                        }
                    }

                    if (asignados < contratado.Cantidad)
                    {
                        throw new Exception($"Faltan equipos de {contratado.TipoEquipamiento.Nombre}, se contrataron {contratado.Cantidad} y hay {asignados} asignados");
                    }
                }
            }

            bool actualizada = dalContratacion.ActualizarPreparacion(preparacion);

            if (preparacion.Estado == EstadoPreparacion.Cancelada)
            {
                Contratacion? contratacion = dalContratacion.ObtenerContratacionPorId(actual.Contratacion.IdContratacion);
                if (contratacion != null && contratacion.Estado == EstadoContratacion.EnPreparacion)
                {
                    contratacion.CambiarEstado(EstadoContratacion.PendientePreparacion, "Preparacion cancelada");
                    dalContratacion.ActualizarContratacion(contratacion);
                }
            }

            if (preparacion.Estado == EstadoPreparacion.Completada)
            {
                Contratacion? contratacion = dalContratacion.ObtenerContratacionPorId(actual.Contratacion.IdContratacion);
                if (contratacion != null && contratacion.Estado == EstadoContratacion.EnPreparacion)
                {
                    contratacion.CambiarEstado(EstadoContratacion.PreparacionCompletada, "Preparación completada");
                    dalContratacion.ActualizarContratacion(contratacion);
                }
            }
            return actualizada;
        }

        public List<Preparacion> LeerPreparaciones()
        {
            return dalContratacion.LeerPreparaciones();
        }

        public int AgregarTarifa(Tarifa tarifa)
        {
            if (tarifa.DiasContrato <= 0 || tarifa.PrecioVigente <= 0)
            {
                throw new Exception("Los dias de contrato y el precio deben ser mayores a 0");
            }

            if (tarifa.FechaFin < tarifa.FechaInicio)
            {
                throw new Exception("La fecha de fin no puede ser anterior a la de inicio");
            }

            if (tarifa.TipoEvento.IdTipoEvento <= 0 || tarifa.TipoCliente.IdTipoCliente <= 0 || tarifa.TipoEquipamiento.IdTipoEquipamiento <= 0)
            {
                throw new Exception("Debe seleccionar el tipo de evento, de cliente y de equipamiento");
            }

            foreach (Tarifa existente in dalContratacion.LeerTarifas())
            {
                bool esMismaTarifa = existente.TipoEvento.IdTipoEvento == tarifa.TipoEvento.IdTipoEvento
                    && existente.TipoCliente.IdTipoCliente == tarifa.TipoCliente.IdTipoCliente
                    && existente.TipoEquipamiento.IdTipoEquipamiento == tarifa.TipoEquipamiento.IdTipoEquipamiento
                    && existente.DiasContrato == tarifa.DiasContrato;

                bool fechasSePisan = existente.FechaInicio <= tarifa.FechaFin
                    && tarifa.FechaInicio <= existente.FechaFin;

                if (esMismaTarifa && fechasSePisan)
                {
                    throw new Exception("Ya existe una tarifa para ese evento, cliente, equipamiento y días en ese periodo");
                }
            }
            return dalContratacion.AgregarTarifa(tarifa);
        }
        public List<Tarifa> LeerTarifas()
        {
            return dalContratacion.LeerTarifas();
        }

        public void AgregarEquipoContratado(int idContratacion, EquipoContratado equipoContratado)
        {
            if (equipoContratado.Cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a 0");
            }

            Contratacion? contratacion = dalContratacion.ObtenerContratacionPorId(idContratacion);
            if (contratacion == null)
            {
                throw new Exception("La contratación no existe");
            }

            if (contratacion.Estado != EstadoContratacion.PendientePreparacion)
            {
                throw new Exception("No se puede agregar equipos a una contratación en preparación, entregada o finalizada");
            }

            bool tipoEquipamientoExiste = false;
            foreach (TipoEquipamiento tipo in dalEquipamiento.LeerTiposEquipamientos())
            {
                if (tipo.IdTipoEquipamiento == equipoContratado.TipoEquipamiento.IdTipoEquipamiento)
                {
                    tipoEquipamientoExiste = true;
                }
            }

            if (!tipoEquipamientoExiste)
            {
                throw new Exception("El tipo de equipamiento no existe");
            }

            foreach (EquipoContratado existente in dalEquipamiento.LeerEquiposContratados(idContratacion))
            {
                if (existente.TipoEquipamiento.IdTipoEquipamiento == equipoContratado.TipoEquipamiento.IdTipoEquipamiento)
                {
                    throw new Exception("El tipo de equipamiento ya fue previamente agregado a la contratación");
                }
            }

            dalEquipamiento.AgregarEquipoContratado(idContratacion, equipoContratado);
        }

        public List<EquipoContratado> LeerEquiposContratados(int idContratacion)
        {
            return dalEquipamiento.LeerEquiposContratados(idContratacion);
        }
        public void AgregarSeleccionEquipo(int idPreparacion, SeleccionEquipo seleccion)
        {
            if (seleccion.Cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a 0");
            }

            Preparacion? preparacion = null;
            foreach (Preparacion existente in dalContratacion.LeerPreparaciones())
            {
                if (existente.IdPreparacion == idPreparacion)
                {
                    preparacion = existente;
                }
            }

            if (preparacion == null)
            {
                throw new Exception("La preparación no existe");
            }

            if (preparacion.Estado != EstadoPreparacion.EnCurso)
            {
                throw new Exception("Solo se puede asignar equipos a una preparación en curso");
            }

            Equipo? equipo = dalEquipamiento.ObtenerEquipoPorId(seleccion.Equipo.IdEquipo);
            if (equipo == null)
            {
                throw new Exception("El equipo no existe");
            }

            if (equipo.Estado != EstadoEquipo.Disponible)
            {
                throw new Exception("El equipo no se encuentra disponible");
            }

            if (equipo is EquipoIdentificable && seleccion.Cantidad != 1)
            {
                throw new Exception("Un equipo individual se asigna de a una unidad");
            }

            if (equipo is EquipoPorCantidad porCantidad && seleccion.Cantidad > porCantidad.Stock)
            {
                throw new Exception("La cantidad supera el stock del equipo");
            }

            int contratadas = 0;
            foreach (EquipoContratado contratado in dalEquipamiento.LeerEquiposContratados(preparacion.Contratacion.IdContratacion))
            {
                if (contratado.TipoEquipamiento.IdTipoEquipamiento == equipo.TipoEquipamiento.IdTipoEquipamiento)
                {
                    contratadas += contratado.Cantidad;
                }
            }

            if (contratadas == 0)
            {
                throw new Exception("Ese tipo de equipamiento no fue contratado");
            }

            int yaAsignadas = 0;
            foreach (SeleccionEquipo existente in dalEquipamiento.LeerSeleccionesEquipos(idPreparacion))
            {
                if (existente.Equipo.IdEquipo == seleccion.Equipo.IdEquipo)
                {
                    throw new Exception("El equipo ya fue asignado a esta preparación");
                }

                if (existente.Equipo.TipoEquipamiento.IdTipoEquipamiento == equipo.TipoEquipamiento.IdTipoEquipamiento)
                {
                    yaAsignadas += existente.Cantidad;
                }
            }

            if (yaAsignadas + seleccion.Cantidad > contratadas)
            {
                throw new Exception($"Se contrataron {contratadas} y ya hay {yaAsignadas} asignados");
            }

            dalEquipamiento.AgregarSeleccionEquipo(idPreparacion, seleccion);
            gestorEquipamiento.CambiarEstadoEquipo(seleccion.Equipo.IdEquipo, EstadoEquipo.EnPreparacion, "Asignado a una preparación");
        }
        public List<SeleccionEquipo> LeerSeleccionesEquipos(int idPreparacion)
        {
            return dalEquipamiento.LeerSeleccionesEquipos(idPreparacion);
        }

        public void AgregarCobroTarifa(int idContratacion, CobroTarifa cobro)
        {
            if (cobro.PrecioAplicado <= 0)
            {
                throw new Exception("El precio debe ser mayor a 0");
            }

            if (cobro.CantidadUnidades <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a 0");
            }

            bool tarifaExiste = false;
            foreach (Tarifa tarifa in dalContratacion.LeerTarifas())
            {
                if (tarifa.IdTarifa == cobro.Tarifa.IdTarifa)
                {
                    tarifaExiste = true;
                }
            }

            if (!tarifaExiste)
            {
                throw new Exception("La tarifa no existe");
            }

            Contratacion? contratacion = dalContratacion.ObtenerContratacionPorId(idContratacion);

            if (contratacion == null)
            {
                throw new Exception("La contratacion no existe");
            }

            if (contratacion.Estado != EstadoContratacion.PendientePreparacion)
            {
                throw new Exception("Solo se puede agregar cobros a una contratación pendiente de preparación");
            }

            foreach (CobroTarifa existente in dalContratacion.LeerCobrosTarifas(idContratacion))
            {
                if (existente.Tarifa.IdTarifa == cobro.Tarifa.IdTarifa)
                {
                    throw new Exception("La tarifa ya fue agregada a la contratación");
                }
            }
            dalContratacion.AgregarCobroTarifa(idContratacion, cobro);
        }

        public List<CobroTarifa> LeerCobrosTarifas(int idContratacion)
        {
            return dalContratacion.LeerCobrosTarifas(idContratacion);
        }

        public List<string> MetodosDePago = new List<string>
        {
            "Efectivo",
            "Transferencia",
            "Tarjeta de débito",
            "Tarjeta de crédito"
        };

        public int AgregarPago(int idContratacion, Pago pago)
        {
            if (pago.Importe <= 0)
            {
                throw new Exception("El pago debe ser mayor a 0");
            }

            if (string.IsNullOrWhiteSpace(pago.Metodo))
            {
                throw new Exception("El metodo de pago es obligatorio");
            }

            bool metodoValido = false;
            foreach (string metodo in MetodosDePago)
            {
                if (pago.Metodo == metodo)
                {
                    metodoValido = true;
                }
            }

            if (!metodoValido)
            {
                throw new Exception("El metodo de pago no es valido");
            }

            Contratacion? contratacion = dalContratacion.ObtenerContratacionPorId(idContratacion);
            if (contratacion == null)
            {
                throw new Exception("La contratacion no existe");
            }

            if (contratacion.Estado != EstadoContratacion.Entregada && contratacion.Estado != EstadoContratacion.Finalizada)
            {
                throw new Exception("Únicamente se podra realizar el pago a la hora de retirar el equipamiento");
            }

            int total = CalcularImporteAdicional(idContratacion);
            foreach (CobroTarifa cobro in dalContratacion.LeerCobrosTarifas(idContratacion))
            {
                total += cobro.CalcularSubtotal();
            }

            int pagado = 0;
            foreach (Pago existente in dalContratacion.LeerPagos(idContratacion))
            {
                pagado += existente.Importe;
            }

            if (pago.Importe > total - pagado)
            {
                throw new Exception($"El pago supera el saldo pendiente ({total - pagado})");
            }

            return dalContratacion.AgregarPago(idContratacion, pago);
        }

        public List<Pago> LeerPagos(int idContratacion)
        {
            return dalContratacion.LeerPagos(idContratacion);
        }

        public int CalcularImporteAdicional(int idContratacion)
        {
            int total = 0;
            foreach (Devolucion devolucion in dalDevolucion.LeerDevoluciones())
            {
                if (devolucion.Contratacion.IdContratacion == idContratacion)
                {
                    foreach (VerificacionEquipo verificacion in devolucion.Verificaciones)
                    {
                        foreach (ImporteAdicional importe in verificacion.ImportesAdicionales)
                        {
                            total += (int)importe.Monto;
                        }
                    }
                }
            }
            return total;
        }
    }
}