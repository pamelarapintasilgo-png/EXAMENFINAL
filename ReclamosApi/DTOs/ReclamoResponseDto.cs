namespace ReclamosApi.DTOs
{
    public class ReclamoResponseDto
    {
        public int ReclamoID { get; set; }
        public string NumeroReclamo { get; set; } = string.Empty;
        public string NombreSolicitante { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int EstadoID { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
