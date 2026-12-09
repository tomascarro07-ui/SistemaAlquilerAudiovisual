using AlquilerAudiovisual.Entities.Contrataciones;
using AlquilerAudiovisual.Entities.Equipamientos;
using AlquilerAudiovisual.Persistencia.DalDataBase;
using AlquilerAudiovisual.Persistencia.Interfaces;
using AlquilerAudiovisual.Entities.Enumerados;

namespace AlquilerAudiovisual.Dominio
{
    public class GestorEquipamiento
    {
        private readonly IDalEquipamiento dalEquipamiento = new EquipamientoDb();
        private readonly IDalContratacion dalContratacion = new ContratacionDb();

        public int AgregarEquipoIdentificable(EquipoIdentificable equipo)
        {
            ValidarEquipoIdentificable(equipo);
            return dalEquipamiento.AgregarEquipoIdentificable(equipo);
        }

        public bool ActualizarEquipoIdentificable(EquipoIdentificable equipo)
        {
            if(dalEquipamiento.ObtenerEquipoPorId(equipo.IdEquipo) == null)
            {
                throw new Exception("El equipo no existe");
            }
            ValidarEquipoIdentificable(equipo);
            return dalEquipamiento.ActualizarEquipoIdentificable(equipo);
        }

        public int AgregarEquipoPorCantidad(EquipoPorCantidad equipo)
        {
            ValidarEquipoPorCantidad(equipo);
            return dalEquipamiento.AgregarEquipoPorCantidad(equipo);
        }

        public bool ActualizarEquipoPorCantidad(EquipoPorCantidad equipo)
        {
            if (dalEquipamiento.ObtenerEquipoPorId(equipo.IdEquipo) == null)
            {
                throw new Exception("El equipo no existe");
            }
            ValidarEquipoPorCantidad(equipo);
            return dalEquipamiento.ActualizarEquipoPorCantidad(equipo);
        }

        public List<Equipo> LeerEquipos()
        {
            return dalEquipamiento.LeerEquipos();
        }

        public Equipo? ObtenerEquipoPorId(int idEquipo)
        {
            return dalEquipamiento.ObtenerEquipoPorId(idEquipo);
        }

        public List<Caracteristica> LeerCaracteristicas(int idEquipo)
        {
            return dalEquipamiento.LeerCaracteristicas(idEquipo);
        }

        public int AgregarTipoEquipamiento(TipoEquipamiento tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo.Nombre))
            {
                throw new Exception("El nombre del tipo de equipamiento es obligatorio");
            }

            if(dalEquipamiento.LeerTiposEquipamientos().Any(t => t.Nombre.Equals(tipo.Nombre, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Ya existe un tipo de equipamiento con ese nombre");
            }
            return dalEquipamiento.AgregarTipoEquipamiento(tipo);
        }

        public List<TipoEquipamiento> LeerTiposEquipamientos()
        {
           return dalEquipamiento.LeerTiposEquipamientos();
        }

        public int AgregarDeposito(Deposito deposito)
        {
            if(string.IsNullOrWhiteSpace(deposito.Nombre) || string.IsNullOrWhiteSpace(deposito.Direccion))
            {
                throw new Exception("El nombre y la dirección del depósito son obligatorias");
            }
            return dalEquipamiento.AgregarDeposito(deposito);
        }

        public List<Deposito> LeerDepositos()
        {
            return dalEquipamiento.LeerDepositos();
        }

        public int AgregarMantenimiento(Mantenimiento mantenimiento)
        {
            if (string.IsNullOrWhiteSpace(mantenimiento.Motivo))
            {
                throw new Exception("El motivo del mantenimiento es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(mantenimiento.Tipo))
            {
                throw new Exception("El tipo de matenimiento es obligatorio");
            }

            if(mantenimiento.Costo < 0)
            {
                throw new Exception("El costo no puede ser negativo");
            }
            return dalEquipamiento.AgregarMantenimiento(mantenimiento);
        }

        public List<Mantenimiento> LeerMantenimientos()
        {
            return dalEquipamiento.LeerMantenimientos();
        }

        private void ValidarEquipo(Equipo equipo)
        {
            if (string.IsNullOrWhiteSpace(equipo.Marca) || string.IsNullOrWhiteSpace(equipo.Modelo))
            {
                throw new Exception("La marca y el modelo son obligatorios");
            }

            if (equipo.TipoEquipamiento.IdTipoEquipamiento <= 0 || equipo.Deposito.IdDeposito <= 0)
            {
                throw new Exception("Debe seleccionar el tipo de equipamiento y el depósito");
            }

            if (equipo.Caracteristicas.Any(c => string.IsNullOrWhiteSpace(c.Nombre) || string.IsNullOrWhiteSpace(c.Valor)))
            {
                throw new Exception("Las caracteristicas deben tener nombre y valor");
            }
        }

        public void SustituirSeleccionEquipo(int idPreparacion, int idEquipoRetirado, int idEquipoNuevo, string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new Exception("El motivo es obligatorio");
            }
            Preparacion? preparacion = null;

            foreach(Preparacion existente in dalContratacion.LeerPreparaciones())
            {
                if(existente.IdPreparacion == idPreparacion)
                {
                    preparacion = existente;
                }
            }

            if (preparacion == null)
            {
                throw new Exception("La preparación no existe");
            }

            if(preparacion.Estado != EstadoPreparacion.EnCurso)
            {
                throw new Exception("Solo se puede sustituir un equipo en una prepración en curso");
            }

            Equipo? retirado = dalEquipamiento.ObtenerEquipoPorId(idEquipoRetirado);
            Equipo? nuevo = dalEquipamiento.ObtenerEquipoPorId(idEquipoNuevo);

            if(retirado == null || nuevo == null)
            {
                throw new Exception("El equipo no existe");
            }

            if(nuevo.Estado != EstadoEquipo.Disponible)
            {
                throw new Exception("El equipo nuevo no se encuentra disponible");
            }

            bool retiradoAsignado = false;
            foreach(SeleccionEquipo seleccion in dalEquipamiento.LeerSeleccionesEquipos(idPreparacion))
            {
                if(seleccion.Equipo.IdEquipo == idEquipoRetirado)
                {
                    retiradoAsignado = true;
                }

                if(seleccion.Equipo.IdEquipo == idEquipoNuevo)
                {
                    throw new Exception("El equipo nuevo ya está asignado a esta preparacion");
                }
            }

            if (!retiradoAsignado)
            {
                throw new Exception("El equipo a sustituir no está asignado a esta preparación");
            }

            dalEquipamiento.SustituirSeleccionEquipo(idPreparacion, idEquipoRetirado, idEquipoNuevo);
            if(retirado is EquipoIdentificable identificableRetirado)
            {
                identificableRetirado.CambiarEstado(EstadoEquipo.Disponible, "Retirado de la preparación por sustitución");
                dalEquipamiento.ActualizarEquipoIdentificable(identificableRetirado);
            }

            if(nuevo is EquipoIdentificable identificableNuevo)
            {
                identificableNuevo.CambiarEstado(EstadoEquipo.EnPreparacion, "Asignado por sustitución");
                dalEquipamiento.ActualizarEquipoIdentificable(identificableNuevo);
            }
            dalEquipamiento.SustituirSeleccionEquipo(idPreparacion, idEquipoRetirado, idEquipoNuevo);
            CambiarEstadoEquipo(idEquipoRetirado, EstadoEquipo.Disponible, "Retirado por sustitución");
            CambiarEstadoEquipo(idEquipoNuevo, EstadoEquipo.EnPreparacion, "Asignado por sustitución");

            string nota = $"Sustitución: se retiró {retirado} y se incorporó {nuevo}. Motivo: {motivo}";
            if (string.IsNullOrWhiteSpace(preparacion.Observaciones))
            {
                preparacion.Observaciones = nota;
            }
            else
            {
                preparacion.Observaciones = preparacion.Observaciones + " | " + nota;
            }

            dalContratacion.ActualizarPreparacion(preparacion);
        }

        public void CambiarEstadoEquipo(int idEquipo, EstadoEquipo nuevo, string observacion)
        {
            Equipo? equipo = dalEquipamiento.ObtenerEquipoPorId(idEquipo);
            if (equipo is EquipoIdentificable identificable)
            {
                identificable.CambiarEstado(nuevo, observacion);
                dalEquipamiento.ActualizarEquipoIdentificable(identificable);
            }
        }

        private void ValidarEquipoIdentificable(EquipoIdentificable equipo)
        {
            ValidarEquipo(equipo);
            if(string.IsNullOrWhiteSpace(equipo.NumeroSerie) || string.IsNullOrWhiteSpace(equipo.CodigoInterno))
            {
                throw new Exception("El número de serie y el código interno son obligatorios");
            }

            List<EquipoIdentificable> equiposIdentificables = new List<EquipoIdentificable>();
            foreach(var e in dalEquipamiento.LeerEquipos())
            {
                if(e is EquipoIdentificable identificable && identificable.IdEquipo != equipo.IdEquipo)
                {
                    equiposIdentificables.Add(identificable);
                }
            }
            if(equiposIdentificables.Any(e => e.NumeroSerie == equipo.NumeroSerie))
            {
                throw new Exception("Ya existe un equipo con ese número de serie");
            }

            if(equiposIdentificables.Any(e => e.CodigoInterno == equipo.CodigoInterno))
            {
                throw new Exception("Ya existe un equipo con ese codigo interno");
            }
        }

        private void ValidarEquipoPorCantidad(EquipoPorCantidad equipo)
        {
            ValidarEquipo(equipo);
            if(equipo.Stock < 0)
            {
                throw new Exception("El stock no puede ser negativo");
            }
        }
    }
}