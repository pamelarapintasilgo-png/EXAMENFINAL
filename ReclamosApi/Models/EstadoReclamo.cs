using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ReclamosApi.Models
{
    [Table("EstadoReclamo")]
    public class EstadoReclamo
    {
        [Key]
        public int EstadoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}
