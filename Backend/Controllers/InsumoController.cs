using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaWeb_Backend.Data;
using SistemaWeb_Backend.Models;

namespace SistemaWeb_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InsumoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InsumoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Insumo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Insumo>>> GetInsumos()
        {
            return await _context.Insumos.ToListAsync();
        }

        // GET: api/Insumo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Insumo>> GetInsumo(int id)
        {
            var insumo = await _context.Insumos.FindAsync(id);

            if (insumo == null)
                return NotFound();

            return insumo;
        }

        // POST: api/Insumo
        [HttpPost]
        public async Task<ActionResult<Insumo>> CreateInsumo(Insumo insumo)
        {
            _context.Insumos.Add(insumo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetInsumo),
                new { id = insumo.idInsumo },
                insumo
            );
        }

        // PUT: api/Insumo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInsumo(int id, Insumo insumo)
        {
            if (id != insumo.idInsumo)
                return BadRequest("El ID no coincide");

            _context.Entry(insumo).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Insumo/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInsumo(int id)
        {
            var insumo = await _context.Insumos.FindAsync(id);

            if (insumo == null)
                return NotFound();

            _context.Insumos.Remove(insumo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
