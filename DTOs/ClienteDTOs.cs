namespace BoticaOnlineAPI.DTOs
{
    // Para mostrar información del cliente (no incluye password)
    public class ClienteDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
    }

    // Para registrar cliente
    public class ClienteRegisterDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
    }

    // Para actualizar cliente
    public class ClienteUpdateDTO
    {
        public string? Nombre { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
    }
}
