using BusinessLayerAPI.Model;
using BusinessLayerAPI.Services;
using DataLayerAPI.EF;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestController : ControllerBase
    {
        ZeroHungerContext db;
        RequestService rs;
        public RequestController(ZeroHungerContext db,
        RequestService rs)
        {
            this.db = db;
            this.rs = rs;
        }



        [HttpPost("Send")]
        public IActionResult Send(RequestModel model)
        {
            var data = rs.Create(model);
            return Ok(data);
        }

        [HttpGet("Pending")]
        public IActionResult AllRequest()
        {
            var data = rs.Pending();
            return Ok(data);
        }

        [HttpGet("All")]
        public IActionResult Get()
        {
            var data = rs.allRequest();
            return Ok(data);
        }

      /*  [HttpPut("accept/{id}")]
        public IActionResult Accept(int id)
        {
            var result = rs.Accpet(id);
            if (!result)
                return BadRequest("Id Not Found,Try Again with Valid ID");
            return Ok(result);
        }

        [HttpPut("reject/{id}")]
        public IActionResult Reject(int id)
        {
            var result = rs.Reject(id);
            if (!result)
            {
                return BadRequest("Id Not Found,Try Again with Valid ID");
            }
            
            return Ok(result);
            
        }*/

       
       

    }
}
