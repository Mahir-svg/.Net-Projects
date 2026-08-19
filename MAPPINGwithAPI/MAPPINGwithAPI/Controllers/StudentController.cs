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
    public class StudentController : ControllerBase
    {
        UmsdbContext db;
        IMapper mapper;
        public StudentController(UmsdbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }
        [HttpPost("AddStudent")]
        public IActionResult Create(StudentModel sm) 
        {
            var data = mapper.Map <Student>(sm);
            db.Students.Add(data);  
            db.SaveChanges();
            return Ok();
        }
        [HttpGet("AllStudents")]    
        public IActionResult AllStudent()
        {
            var data=db.Students.ToList();
            var ob = mapper.Map<List<StudentModel>>(data);
            return Ok(ob);
        }

        [HttpGet("{id}/IsStudentID")]
        public IActionResult StudentwithId(int id)
        {
            var data = (from s in db.Students
                        where s.Id == id
                        select s).SingleOrDefault() ;
            var obj = mapper.Map<StudentModel>(data);
            return Ok(obj);

        }

        [HttpPut("{id}/Update")]
        public IActionResult update(int id, StudentModel s)
        {
            var exobj= db.Students.Find(id);
            
            exobj.Name = s.Name;
            exobj.UniversityName= s.UniversityName;
            exobj.DeptId = s.DeptId;
            db.SaveChanges();
            return Ok(exobj);

        }

        [HttpGet("{id}/StudentInfo")]
        public IActionResult studentInfo(int id)
        {
            var data=(from s in db.Students.Include(s=>s.Dept)
                                          
                      where s.Id==id
                      select s).SingleOrDefault();
            var mapped = mapper.Map<StudentInfoModel>(data);
            return Ok(mapped);
        }
    }
}
