namespace BoticaOnlineAPI.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // En producción, almacenar hash
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        // Relación con pedidos
        public ICollection<Pedido>? Pedidos { get; set; }
    }
}
