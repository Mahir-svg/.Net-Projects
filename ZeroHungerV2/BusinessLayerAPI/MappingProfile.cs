using AutoMapper;
using Azure.Core;
using BusinessLayerAPI.Model;
using DataLayerAPI.EF.Tables;

namespace BusinessLayerAPI
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<Resturant,ResturantModel>().ReverseMap();
            CreateMap<Employee,EmployeeModel>().ReverseMap();
            CreateMap<CollectRequest, RequestModel>().ReverseMap();
            CreateMap<CollectRequest, RequestModel1>().ReverseMap();
        }
    }
}
