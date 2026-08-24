using BusinessLogicLayerAPI.Models;
using BusinessLogicLayerAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        CustomerService s;
        public CustomerController(CustomerService s)
        {
            this.s = s;
        }
        [HttpGet]
        public IActionResult AllCustomer()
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
        public IActionResult Create(CustomerModel model)
        {
            var data = s.Create(model);
            return Ok(data);
        }
        [HttpPut]
        public IActionResult Update(CustomerModel model)
        {
            var data = s.Update(model);
            return Ok(data);
        }
        public IActionResult Delete(int id)
        {
            var data = s.Delete(id);
            return Ok(data);
        }
    }
}
