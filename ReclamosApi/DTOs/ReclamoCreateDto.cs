using System.ComponentModel.DataAnnotations;
namespace ReclamosApi.DTOs
{
    public class ReclamoCreateDto
    {
        [Required]
        public string NombreSolicitante { get; set; } = string.Empty;
        [Required]
        public string Documento { get; set; } = string.Empty;
        [Required]
        public string Asunto { get; set; } = string.Empty;

        [Required]
        public int CategoriaID { get; set; }

        [Required]
        public string Descripcion { get; set; } = string.Empty;

    }
}
