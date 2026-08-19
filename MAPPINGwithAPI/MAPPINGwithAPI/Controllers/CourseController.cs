using AutoMapper;
using MAPPINGwithAPI.EF;
using MAPPINGwithAPI.EF.Tables;
using MAPPINGwithAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MAPPINGwithAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        UmsdbContext db;
        IMapper mapper;
        public CourseController(UmsdbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }
        [HttpPost("AddCourse")]
        public IActionResult Create(CourseModel cm)
        {
            var obj = mapper.Map<Course>(cm);
            db.Courses.Add(obj);
            db.SaveChanges();
            return Ok();

        }

        [HttpGet("{id}/IsCourseID")]  
        public IActionResult CoursewithId(int id)
        {
        var data = (from c in db.Courses
                    where c.Id == id
                    select c).SingleOrDefault();
        var obj = mapper.Map<CourseModel>(data);
        return Ok(obj);
        }

        [HttpGet("AllCourses")]
        public IActionResult AllCourses()
        {
            var data = db.Courses.ToList();
            var obj = mapper.Map<List<CourseModel>>(data);
            return Ok(obj);
        }
    }
}
