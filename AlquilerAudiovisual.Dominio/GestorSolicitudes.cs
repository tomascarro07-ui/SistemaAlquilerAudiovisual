using AlquilerAudiovisual.Entities.Clientes;
using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Enumerados;
using AlquilerAudiovisual.Entities.Equipamientos;
using AlquilerAudiovisual.Entities.Solicitudes;
using AlquilerAudiovisual.Persistencia.DalDataBase;
using AlquilerAudiovisual.Persistencia.Interfaces;
using System.Security.Cryptography.X509Certificates;

namespace AlquilerAudiovisual.Dominio
{
    public class GestorSolicitudes
    {
        private readonly IDalSolicitud dalSolicitud = new SolicitudDb();
        private readonly IDalCliente dalCliente = new ClienteDb();
        private readonly IDalContratacion dalContratacion = new ContratacionDb();
        private readonly IDalEquipamiento dalEquipamiento = new EquipamientoDb();
        public int AgregarSolicitud(Solicitud solicitud)
        {
            ValidarSolicitud(solicitud, true);
            if(solicitud.FechaInicio < solicitud.FechaSolicitud)
            {
                throw new Exception("La fecha de inicio no puede ser anterior a la fecha de la solicitud");
            }

            int idSolicitud = dalSolicitud.AgregarSolicitud(solicitud);

            foreach(DetalleSolicitud detalle in solicitud.Detalles)
            {
                AgregarDetalleSolicitud(idSolicitud, detalle);
            }

            return idSolicitud;
        }

        public bool ActualizarSolicitud(Solicitud solicitud)
        {
            Solicitud? actual = dalSolicitud.ObtenerSolicitudPorId(solicitud.IdSolicitud);
            if(actual == null)
            {
                throw new Exception("La solicitud no existe");
            }
            if(actual.Estado == EstadoSolicitud.Rechazada || actual.Estado == EstadoSolicitud.Cancelada)
            {
                throw new Exception("No se puede modificar una solicitud rechazada o cancelada");
            }
            ValidarSolicitud(solicitud, false);

            if(solicitud.Estado != actual.Estado)
            {
                EstadoSolicitud desde = actual.Estado;
                EstadoSolicitud hasta = solicitud.Estado;

                bool transicionValida = (desde == EstadoSolicitud.Pendiente && hasta != EstadoSolicitud.Pendiente) ||
                    (desde == EstadoSolicitud.Modificada && (hasta == EstadoSolicitud.Aceptada || hasta == EstadoSolicitud.Rechazada || hasta == EstadoSolicitud.Cancelada)) ||
                    (desde == EstadoSolicitud.Aceptada && hasta == EstadoSolicitud.Cancelada);
                if (!transicionValida)
                {
                    throw new Exception($"No se puede pasar de {desde} a {hasta}");
                }
                bool tieneContratacion = dalContratacion.LeerContrataciones().Any(c => c.IdSolicitud == actual.IdSolicitud);
                if(hasta == EstadoSolicitud.Cancelada && tieneContratacion)
                {
                    throw new Exception("No se puede cancelar una solicitud que ya tiene una contratación");
                }
                if(solicitud.Estado == EstadoSolicitud.Aceptada)
                {
                    foreach(DetalleSolicitud detalle in dalSolicitud.LeerDetallesSolicitud(solicitud.IdSolicitud))
                    {
                        int disponible = CalcularDisponibilidad(detalle.TipoEquipamiento, solicitud.FechaInicio, solicitud.FechaFin);
                        if (disponible < detalle.Cantidad)
                        {
                            throw new Exception($"No hay disponibilidad de {detalle.TipoEquipamiento.Nombre}: se piden {detalle.Cantidad} y hay {disponible}");
                        }
                    }
                }
            }
            return dalSolicitud.ActualizarSolicitud(solicitud);
        }

        public Solicitud? ObtenerSolicitudPorId(int idSolicitud)
        {
           return dalSolicitud.ObtenerSolicitudPorId(idSolicitud);
        }

        public List<Solicitud> LeerSolicitudes()
        {
            return dalSolicitud.LeerSolicitudes();
        }

        public int AgregarTipoEvento(TipoEvento tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo.Nombre))
            {
                throw new Exception("El nombre del tipo de evento es obligatorio");
            }

            if(dalSolicitud.LeerTiposEventos().Any(t => t.Nombre.Equals(tipo.Nombre, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Ya existe un tipo de evento con ese nombre");
            }
            return dalSolicitud.AgregarTipoEvento(tipo);
        }

        public List<TipoEvento> LeerTiposEventos()
        {
            return dalSolicitud.LeerTiposEventos();
        }

        public void AgregarDetalleSolicitud(int idSolicitud, DetalleSolicitud detalleSolicitud)
        {
            if(detalleSolicitud.Cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a 0");
            }

            Solicitud? solicitud = dalSolicitud.ObtenerSolicitudPorId(idSolicitud);

            if(solicitud == null)
            {
                throw new Exception("La solicitud no existe");
            }

            if(solicitud.Estado == EstadoSolicitud.Cancelada || solicitud.Estado == EstadoSolicitud.Rechazada || solicitud.Estado == EstadoSolicitud.Aceptada)
            {
                throw new Exception("No se puede agregar detalles a una solicitud aceptada, cancelada o rechazada");
            }

            bool tipoEquipamientoExiste = false;
            foreach(TipoEquipamiento tipo in dalEquipamiento.LeerTiposEquipamientos())
            {
                if(tipo.IdTipoEquipamiento == detalleSolicitud.TipoEquipamiento.IdTipoEquipamiento)
                {
                    tipoEquipamientoExiste = true;
                }
            }
            if (!tipoEquipamientoExiste)
            {
                throw new Exception("El tipo de equipamiento no existe");
            }

            foreach(DetalleSolicitud existente in dalSolicitud.LeerDetallesSolicitud(idSolicitud))
            {
                if(existente.TipoEquipamiento.IdTipoEquipamiento == detalleSolicitud.TipoEquipamiento.IdTipoEquipamiento)
                {
                    throw new Exception("La solicitud ya tiene un detalle de ese tipo de equipamiento");
                }
            }

            dalSolicitud.AgregarDetalleSolicitud(idSolicitud, detalleSolicitud);
        }

        public bool ActualizarDetalleSolicitud(int idSolicitud, DetalleSolicitud detalleSolicitud)
        {
            if (detalleSolicitud.Cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a 0");
            }
            
            Solicitud? solicitud = dalSolicitud.ObtenerSolicitudPorId(idSolicitud);
            if (solicitud == null)
            {
                throw new Exception("La solicitud no existe");
            }

            if (solicitud.Estado == EstadoSolicitud.Cancelada || solicitud.Estado == EstadoSolicitud.Rechazada || solicitud.Estado == EstadoSolicitud.Aceptada)
            {
                throw new Exception("No se puede modificar los detalles de una solicitud aceptada, cancelada o rechazada");
            }

            bool encontrado = false;
            foreach(DetalleSolicitud existente in dalSolicitud.LeerDetallesSolicitud(idSolicitud))
            {
                if(existente.TipoEquipamiento.IdTipoEquipamiento == detalleSolicitud.TipoEquipamiento.IdTipoEquipamiento)
                {
                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                throw new Exception("La solicitud no tiene un detalle de ese tipo de equipamiento");
            }

            return dalSolicitud.ActualizarDetalleSolicitud(idSolicitud, detalleSolicitud);
        }

        public List<DetalleSolicitud> LeerDetallesSolicitud(int idSolicitud)
        {
            return dalSolicitud.LeerDetallesSolicitud(idSolicitud);
        }

        private void ValidarSolicitud(Solicitud solicitud, bool esNueva)
        {
            if (string.IsNullOrWhiteSpace(solicitud.Ubicacion))
            {
                throw new Exception("La ubicación es obligatoria");
            }
            if (solicitud.FechaFin < solicitud.FechaInicio)
            {
                throw new Exception("La fecha de fin no puede ser anterior a la de inicio");
            }
            if (solicitud.FechaInicio == solicitud.FechaFin && solicitud.HoraFin <= solicitud.HoraInicio)
            {
                throw new Exception("Si el evento es de un solo día, la hora de fin debe ser posterior a la de inicio");
            }
            if (solicitud.CantidadAsistentes <= 0)
            {
                throw new Exception("La cantidad de asistentes debe ser mayor a 0");
            }
            if (solicitud.TipoEvento.IdTipoEvento <= 0)
            {
                throw new Exception("Debe seleccionar un tipo de evento");
            }

            Cliente? cliente = dalCliente.ObtenerClientePorId(solicitud.Cliente.IdCliente);
            if (cliente == null)
            {
                throw new Exception("El cliente no existe");
            }
            if (esNueva && !cliente.Activo)
            {
                throw new Exception("El cliente está desactivado");
            }
        }

        public int CalcularDisponibilidad(TipoEquipamiento tipoEquipamiento, DateOnly desde, DateOnly hasta)
        {
            int total = 0;
            foreach(Equipo equipo in dalEquipamiento.LeerEquipos())
            {
                if(tipoEquipamiento.IdTipoEquipamiento == equipo.TipoEquipamiento.IdTipoEquipamiento)
                {
                    if(equipo is EquipoIdentificable)
                    {
                        total++;
                    }

                    if(equipo is EquipoPorCantidad porCantidad)
                    {
                        total += porCantidad.Stock;
                    }
                }
            }

            int comprometida = 0;
            foreach(Contratacion contratacion in dalContratacion.LeerContrataciones())
            {
                if(contratacion.Estado != EstadoContratacion.Finalizada
                    && contratacion.FechaInicioAlquiler <= hasta
                    && contratacion.FechaFinAlquiler >= desde)
                {
                    foreach (EquipoContratado contratado in dalEquipamiento.LeerEquiposContratados(contratacion.IdContratacion))
                    {
                        if(contratado.TipoEquipamiento.IdTipoEquipamiento == tipoEquipamiento.IdTipoEquipamiento)
                        {
                            comprometida += contratado.Cantidad;
                        }
                    }
                }
            }
            int cantidadEquipo = total - comprometida;
            return cantidadEquipo;
        }

        public int CalcularTotal(TipoEquipamiento tipoEquipamiento)
        {
            int total = 0;
            foreach (Equipo equipo in dalEquipamiento.LeerEquipos())
            {
                if (tipoEquipamiento.IdTipoEquipamiento == equipo.TipoEquipamiento.IdTipoEquipamiento)
                {
                    if (equipo is EquipoIdentificable
                        && equipo.Estado != EstadoEquipo.EnMantenimiento
                        && equipo.Estado != EstadoEquipo.FueraDeServicio)
                    {
                        total++;
                    }
                }

                if (equipo is EquipoPorCantidad porCantidad)
                {
                    total += porCantidad.Stock;
                }
            }
            return total;
        }
    }
}