using AlquilerAudiovisual.Entities.Contrataciones;


namespace AlquilerAudiovisual.Persistencia.Interfaces
{
    public interface IDalContratacion
    {
        int AgregarContratacion(Contratacion contratacion);
        bool ActualizarContratacion(Contratacion contratacion);
        List<Contratacion> LeerContrataciones();
        Contratacion? ObtenerContratacionPorId(int idContratacion);
        int AgregarPreparacion(Preparacion preparacion);
        bool ActualizarPreparacion(Preparacion preparacion);
        List<Preparacion> LeerPreparaciones();
        int AgregarTarifa(Tarifa tarifa);
        List<Tarifa> LeerTarifas();
        void AgregarCobroTarifa(int idContratacion, CobroTarifa cobro);
        List<CobroTarifa> LeerCobrosTarifas(int idContratacion);
        int AgregarPago(int idContratacion, Pago pago);
        List<Pago> LeerPagos(int idContratacion);
    }
}
