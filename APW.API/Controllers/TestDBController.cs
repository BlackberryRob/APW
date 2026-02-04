using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APW.Data.Data;

namespace APW.API.Controllers
{
    [ApiController]
    [Route("api/testdb")]
    public class TestDbController : ControllerBase
    {
        private readonly ProductDbContext _db;

        public TestDbController(ProductDbContext db)
        {
            _db = db;
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _db.Products.Take(20).ToListAsync();
            return Ok(products);
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _db.Categories.Take(20).ToListAsync();
            return Ok(categories);
        }
    }
}
