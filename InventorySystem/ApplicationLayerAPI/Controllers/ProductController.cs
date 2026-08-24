using BusinessLogicLayerAPI.Models;
using BusinessLogicLayerAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        ProductService s;
        public ProductController(ProductService s)
        {
            this.s = s;
        }
        [HttpGet("All")]
        public IActionResult AllProduct()
        {
            var data = s.Get();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var data = s.Get(id);
            return Ok(data);
        }

        [HttpPost("Create")]
        public IActionResult Create(ProductModel model)
        {
            var data = s.Create(model);
            return Ok(data);
        }
        [HttpPut("Update")]
        public IActionResult Update(ProductModel model)
        {
            var data = s.Update(model);
            return Ok(data);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var data = s.Delete(id);
            return Ok(data);
        }
    }
}
