using Microsoft.AspNetCore.Mvc;
using WebAPICRUDOps.Models;
using WebAPICRUDOps.Services;

namespace WebAPICRUDOps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _s;
        public ProductsController(IProductService s) => _s = s;
        [HttpGet] public async Task<ActionResult<IEnumerable<Product>>> GetAll() => Ok(await _s.GetAllAsync());
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            var x = await _s.GetByIdAsync(id);
            return x is null ? NotFound() : Ok(x);
        }
        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product p)
        {
            var c = await _s.AddAsync(p);
            return CreatedAtAction(nameof(Get), new
            {
                id = c.Id
            },
            c);
        }
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Product>> Update(int id, Product p)
        {
            var u = await _s.UpdateAsync(id, p);
            return u is null ? NotFound() : Ok(u);
        }
        [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) => await _s.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
