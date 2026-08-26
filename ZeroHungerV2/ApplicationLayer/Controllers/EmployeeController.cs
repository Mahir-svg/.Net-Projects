using BusinessLayerAPI.Model;
using BusinessLayerAPI.Services;
using DataLayerAPI.EF;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        ZeroHungerContext db;
        EmployeeService rs;
        public EmployeeController(ZeroHungerContext db, EmployeeService rs)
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
        public IActionResult Create(EmployeeModel rm)
        {
            var data = rs.Create(rm);
            return Ok(data);
        }

        [HttpPut("Update")]
        public IActionResult Update(EmployeeModel rm)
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

       
        [HttpPut("assign/{id}")]
        public IActionResult AssignEmployee(int id, int employeeId)
        {
            bool result = rs.AssignEmployee(id, employeeId);
            if (!result)
                return BadRequest("Request or Employee not found, or request is not pending");
            return Ok("Request accepted and employee assigned");
        }

        [HttpPut("Complete/{id}")]
        public IActionResult Complete(int id)
        {
            var result=rs.complete(id);
            if (result==null)
            {
                return BadRequest("ID Doesnot Exit");
            }
            
           
            return Ok(result);
        }
    }
}
