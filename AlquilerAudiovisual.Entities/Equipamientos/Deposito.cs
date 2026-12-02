namespace AlquilerAudiovisual.Entities.Equipamientos
{
    public class Deposito
    {
        public int IdDeposito { get; set; }
        public required string Nombre { get; set; }
        public override string ToString() => Nombre;
        public required string Direccion { get; set; }
    }
}
