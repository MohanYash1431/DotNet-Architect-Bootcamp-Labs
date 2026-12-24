using Microsoft.AspNetCore.Mvc;
using ApiVersioningLab.Models;

namespace ApiVersioningLab.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var products = new List<ProductV1>
            {
                new ProductV1 { Id = 1, Name = "Laptop" },
                new ProductV1 { Id = 2, Name = "Mouse" }
            };
            return Ok(products);
        }
    }
}
