namespace AlquilerAudiovisual.Entities.Contrataciones
{
    public class CobroTarifa
    {
        public required int CantidadUnidades { get; set; }
        public required int PrecioAplicado { get; set; }
        public required Tarifa Tarifa { get; set; }
        public int CalcularSubtotal()
        {
            return PrecioAplicado * CantidadUnidades;
        }
    }
}
