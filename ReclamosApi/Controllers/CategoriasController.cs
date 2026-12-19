using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReclamosApi.Data;
namespace ReclamosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ReclamosContext _context;
        public CategoriasController(ReclamosContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult> GetCategorias()
        {
            var categorias = await _context.CategoriasReclamos
                .Where(c => c.Estado)
                .ToListAsync();
            return Ok(categorias);

        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var categoria = await _context.CategoriasReclamos.FindAsync(id);
            if (categoria == null)
            {
                return NotFound(new { mensaje = "Categoria no encontrada"});
            }
            return Ok(categoria);
        }
    }
}
