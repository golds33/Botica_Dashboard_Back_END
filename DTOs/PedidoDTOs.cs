namespace BoticaOnlineAPI.DTOs
{
    // Para CREAR pedido (solo datos mínimos)
    public class PedidoItemDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }

    public class PedidoCreateDTO
{
    public int ClienteId { get; set; } // Mayúscula
    public string DireccionEnvio { get; set; } // Mayúscula
    public int? PrescripcionId { get; set; } // Mayúscula
    public List<PedidoItemDTO> Items { get; set; } // Mayúscula
}

    // Para LEER/DEVOLVER pedido (con más detalle)
    public class PedidoItemReadDTO
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }

    public class PedidoDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? DireccionEnvio { get; set; }
        public int? PrescripcionId { get; set; }

        // Lista detallada
        public List<PedidoItemReadDTO> Items { get; set; } = new();

        // Info extra de prescripción
        public string? PrescripcionDescripcion { get; set; }

    }

    // Para actualizar estado
    public class PedidoUpdateEstadoDTO
    {
        public string Estado { get; set; } = string.Empty;
    }
}
