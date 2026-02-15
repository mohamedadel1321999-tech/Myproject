using Microsoft.AspNetCore.Mvc;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Entites.Proudcts;
using MyStoreDaL.Helper;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Pagination<Product>>> GetAllProducts(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 6,
            [FromQuery] string sort = null,
            [FromQuery] string brands = null,
            [FromQuery] string types = null)
        {
            var products = await _service.GetAllProductsAsync(pageIndex, pageSize, sort,brands,types);

            if (products == null || !products.Data.Any())
                return NotFound("No products found.");

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _service.GetProductByIdAsync(id);
            if (product == null)
                return NotFound($"Product with Id {id} not found.");

            return Ok(product);
        }

        [HttpGet("brands")]
        public async Task<ActionResult<List<string>>> GetBrands()
        {
            var brands = await _service.GetBrandsAsync();
            if (!brands.Any())
                return NotFound("No brands found.");
            return Ok(brands);
        }

        [HttpGet("types")]
        public async Task<ActionResult<List<string>>> GetTypes()
        {
            var types = await _service.GetTypesAsync();
            if (!types.Any())
                return NotFound("No types found.");
            return Ok(types);
        }
    }
}
