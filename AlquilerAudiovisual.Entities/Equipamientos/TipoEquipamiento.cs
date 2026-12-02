namespace AlquilerAudiovisual.Entities.Equipamientos
{
    public class TipoEquipamiento
    {
        public int IdTipoEquipamiento { get; set; }
        public required string Nombre { get; set; }
        public override string ToString() => Nombre;
        public string? Descripcion { get; set; }
    }
}
