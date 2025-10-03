namespace BoticaOnlineAPI.Models
{
    public class Prescripcion
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        public string NombreArchivo { get; set; } = string.Empty;
        public string UrlArchivo { get; set; } = string.Empty;
        public DateTime FechaSubida { get; set; } = DateTime.UtcNow;
        public bool Validada { get; set; } = false;
        // 🔥 Agregar esta propiedad
        public string Descripcion { get; set; } = string.Empty;

        // Relación con pedido
        public ICollection<Pedido>? Pedidos { get; set; }
    }
}
