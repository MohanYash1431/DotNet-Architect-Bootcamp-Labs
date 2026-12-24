using Microsoft.AspNetCore.Mvc;
using ApiVersioningLab.Models;

namespace ApiVersioningLab.Controllers.V2
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var products = new List<ProductV2>
        {
            new ProductV2
            {
                Id = 1,
                Name = "Laptop",
                Price = 50000,
                Category = "Electronics"
            },
            new ProductV2
            {
                Id = 2,
                Name = "Mouse",
                Price = 500,
                Category = "Accessories"
            }
        };

            return Ok(products);
        }
    }
}
