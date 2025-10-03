namespace BoticaOnlineAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Eliminado { get; set; } = false; // Eliminación lógica
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }

        // Relación con pedidos (muchos a muchos a través de PedidoItem)
        public ICollection<PedidoItem>? PedidoItems { get; set; }
    }
}
