using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaDeTarefas.Data;
using SistemaDeTarefas.Models;

namespace SistemaDeTarefas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompraController : ControllerBase
    {
        private readonly SistemaTarefasDBContex _context;

        public CompraController(SistemaTarefasDBContex context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> FinalizarCompra([FromBody] List<CompraModel> compras)
        {
            if (compras == null || !compras.Any())
                return BadRequest("Lista de compras vazia.");

            var usuarioId = compras.First().UsuarioId;

            if (usuarioId <= 0)
                return BadRequest("UsuarioId inválido.");

            var usuarioExiste = await _context.Usuario
                .AnyAsync(u => u.Id == usuarioId);

            if (!usuarioExiste)
                return BadRequest("Usuário não encontrado.");

            if (compras.Any(c => c.UsuarioId != usuarioId))
                return BadRequest("Todas as compras devem ser do mesmo usuário.");

            await _context.Compras.AddRangeAsync(compras);
            await _context.SaveChangesAsync();

            return Ok("Compras registradas com sucesso!");
        }
    }
}
