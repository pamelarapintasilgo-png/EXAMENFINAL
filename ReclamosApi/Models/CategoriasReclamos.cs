using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ReclamosApi.Models
{
    [Table("CategoriaReclamos")]
    public class CategoriasReclamos
    {
        [Key]
        public int CategoriaID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool Estado { get; set; } 
    }
}
