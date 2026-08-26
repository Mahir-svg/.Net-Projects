using BusinessLayerAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NGOcontroller : ControllerBase
    {
        RequestService rs;
        public NGOcontroller(RequestService rs)
        {
            this.rs = rs;
        }

        [HttpPut("Accept/{id}")]
        public IActionResult accept(int id)
        {
            var data = rs.Accpet(id);
            if (!data)
                return BadRequest("Id Not Found,Try Again with Valid ID");
            return Ok(data);
        }

        [HttpPut("Reject/{id}")]
        public IActionResult Reject(int id)
        {
            var data = rs.Reject(id);
            if (!data)
                return BadRequest("Id Not Found,Try Again with Valid ID");
            return Ok(data);
        }
        }
}
