namespace BoticaOnlineAPI.DTOs
{
    public class PrescripcionUploadDTO
    {
        public int ClienteId { get; set; }
        public string NombreArchivo { get; set; } = string.Empty;
        public string UrlArchivo { get; set; } = string.Empty; // Para simplificar, podemos usar string
        public string Descripcion { get; set; } = string.Empty; // 🔹 agregado
    }

 
    public class PrescripcionDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
        public string UrlArchivo { get; set; } = string.Empty;
        public bool Validada { get; set; }
        public DateTime FechaSubida { get; set; }

        // 🔹 Agregado: descripción de la prescripción
        public string Descripcion { get; set; } = string.Empty;
    }



    public class PrescripcionValidarDTO
    {
        public bool Validada { get; set; }
    }
}
