using BusinessLogicLayerAPI.Models;
using BusinessLogicLayerAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        OrderService s;
        public OrderController(OrderService s)
        {
            this.s = s;
        }
        
        [HttpPost("Place")]
        public IActionResult PlaceOrder(OrderPlaceModel model)
        {
            var result = s.PlaceOrder(model);
            if (result)
                return Ok("Order Placed Successfully");
            return BadRequest("Order Placement Failed");
        }
        [HttpGet("Details")]
        public IActionResult GetAll ()
        {
            var data = s.Get();

            return Ok(data);
        }
    }
}
