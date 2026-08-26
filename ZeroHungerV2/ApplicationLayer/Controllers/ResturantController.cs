using BusinessLayerAPI.Model;
using BusinessLayerAPI.Services;
using DataLayerAPI.EF;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResturantController : ControllerBase
    {
        ZeroHungerContext db;
        ResturantService rs;
        public ResturantController(ZeroHungerContext db, ResturantService rs)   
        {
            this.db = db;
            this.rs = rs;
        }

        [HttpGet("All")]
        public IActionResult Get()
        {
            var data = rs.Get();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var data = rs.Get(id);
            return Ok(data);
        }

        [HttpPost("Create")]
        public IActionResult Create(ResturantModel rm)
        {
            var data = rs.Create(rm);
            return Ok(data);
        }

        [HttpPut("Update")]
        public IActionResult Update(ResturantModel rm)
        {
            var data = rs.Update(rm);
            return Ok(data);
        }

        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            var data = rs.Delete(id);
            return Ok(data);
        }
    }
}
