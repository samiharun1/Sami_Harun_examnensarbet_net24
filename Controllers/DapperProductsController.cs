using Microsoft.AspNetCore.Mvc;
using Sami_Harun_examnensarbet_net24.Models;
using Sami_Harun_examnensarbet_net24.Data;


namespace Sami_Harun_examnensarbet_net24.Controllers
{
   
    [ApiController]
    [Route("api/[controller]")]
    public class DapperProductsController : ControllerBase
    {
        private readonly DapperProductRepository _repo;

        public DapperProductsController(string connectionString)
        {
            _repo = new DapperProductRepository(connectionString);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _repo.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            var id = await _repo.CreateAsync(product);
            return Ok(new { Id = id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            product.Id = id;
            await _repo.UpdateAsync(product);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }
}