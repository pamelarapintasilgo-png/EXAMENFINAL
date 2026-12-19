using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ReclamosApi.Models
{
    [Table("Reclamos")]
    public class Reclamo
    {
        [Key]
        public int ReclamoID { get; set; }
        public string NumeroReclamo { get; set; } = string.Empty;
        public string NombreSolicitante { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int EstadoID { get; set; }
        public DateTime FechaRegistro { get; set; }
        [ForeignKey("CategoriaId")]
        public CategoriasReclamos? Categoria { get; set; }
        [ForeignKey("EstadoID")]
        public EstadoReclamo? Estado
        {
            get; set;
        }
    }
}
