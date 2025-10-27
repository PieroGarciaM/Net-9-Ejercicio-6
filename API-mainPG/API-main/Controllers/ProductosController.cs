// Controllers/ProductosController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosApi.Data;
using ProductosApi.Models;

namespace ProductosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ProductosController(ApplicationDbContext db) => _db = db;

        // GET: api/productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetAll()
        {
            return await _db.Productos.AsNoTracking().ToListAsync();
        }

        // GET: api/productos/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Producto>> Get(int id)
        {
            var p = await _db.Productos.FindAsync(id);
            if (p == null) return NotFound();
            return p;
        }

        // POST: api/productos
        [HttpPost]
        public async Task<ActionResult<Producto>> Create(Producto producto)
        {
            _db.Productos.Add(producto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = producto.Id }, producto);
        }

        // PUT: api/productos/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Producto producto)
        {
            if (id != producto.Id) return BadRequest();

            var exist = await _db.Productos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (exist == null) return NotFound();

            _db.Entry(producto).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/productos/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Productos.FindAsync(id);
            if (p == null) return NotFound();
            _db.Productos.Remove(p);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
