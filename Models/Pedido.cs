namespace BoticaOnlineAPI.Models
{
    public enum EstadoPedido
    {
        Pendiente,
        Procesando,
        Enviado,
        Entregado,
        Cancelado
    }

    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
        public string? DireccionEnvio { get; set; }

        // Relación con productos a través de PedidoItem
        public ICollection<PedidoItem>? PedidoItems { get; set; }

        // Relación con prescripción
        public int? PrescripcionId { get; set; }
        public Prescripcion? Prescripcion { get; set; }
    }
}
