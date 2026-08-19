using AutoMapper;
using MAPPINGwithAPI.EF;
using MAPPINGwithAPI.EF.Tables;
using MAPPINGwithAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MAPPINGwithAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        UmsdbContext db;
        IMapper mapper;
        public DepartmentController(UmsdbContext db,IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        [HttpPost("AddDepartment")]
        public IActionResult Create(DepartmentModel dm) {
            var obj = mapper.Map<Department>(dm);
            db.Departments.Add(obj);
            db.SaveChanges();
            return Ok();
        
        }
        [HttpGet("AllDepartments")]
        public IActionResult allDept()
        {
            var data = db.Departments.ToList();
            var obj = mapper.Map<List<DepartmentModel>>(data);
            return Ok(obj);
        }

        [HttpGet("{id}/IsDepartmentID")]
        public IActionResult deptwithId(int id)
        {
            var data=(from s in db.Departments
                      where s.Id==id
                      select s).FirstOrDefault();
            if (data == null)
            {
                return Content("This ID Cannot Be Exist,,Please Try Again With Correct ID");
            }
            var obj = mapper.Map<DepartmentModel>(data);
            return Ok(obj);
        }
        [HttpGet("{id}/Department'sStudent")]
        public IActionResult get(int id)
        {
            var data=(from s in db.Departments.Include(x => x.Students)                    
                      where s.Id==id
                      select s).SingleOrDefault();
            var mapped = mapper.Map<DepartmentStudentModel>(data);
           
            return Ok(mapped);
        }

        [HttpGet("{id}/Department'sCourse")]
        public IActionResult gett(int id)
        {
            var data = (from s in db.Departments.Include(s=>s.Courses)
                        where s.Id == id
                        select s).SingleOrDefault();
            var mapped = mapper.Map<DepartmentCourseModel>(data);
            return Ok(mapped);
        }
        [HttpGet("{id}/DepartmentInfo")]
        public IActionResult deptInfo(int id)
        {
            var data = (from s in db.Departments.Include(s => s.Students).Include(s => s.Courses)
                        where s.Id == id
                        select s).SingleOrDefault();
            var mapped = mapper.Map<DepartmentInfoModel>(data);
            return Ok(mapped);
        }
    }
}
