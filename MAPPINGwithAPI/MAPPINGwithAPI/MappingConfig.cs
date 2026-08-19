using AutoMapper;
using MAPPINGwithAPI.EF.Tables;
using MAPPINGwithAPI.Models;
using System.ComponentModel.Design;
using System.Diagnostics;

namespace MAPPINGwithAPI
{
    public class MappingConfig :Profile 
    {
        public MappingConfig()
        {
            CreateMap<Department, DepartmentModel>().ReverseMap();
            CreateMap<Department, DepartmentStudentModel>().ReverseMap();
            CreateMap<Student, StudentModel>().ReverseMap();
            CreateMap<Student, StudentInfoModel>().ForMember(
                dest => dest.DepartmentName,
                src => src.MapFrom(s => s.Dept.Name));

            CreateMap<Course, CourseModel>().ReverseMap();
            CreateMap<Department, DepartmentCourseModel>().ReverseMap();
           CreateMap<Department,DepartmentInfoModel>().ForMember(
               destttt => destttt.CountOfCourses,
               src => src.MapFrom(d => d.Courses.Count)
           ).ForMember(
               destt=>destt.CountOfStudents,
               src=> src.MapFrom(d => d.Students.Count)
           );
        }
    }
}
