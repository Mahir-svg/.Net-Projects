using AutoMapper;
using BusinessLogicLayerAPI.Models;
using DataAccessLayerAPI.EF.Tables;

namespace BusinessLogicLayerAPI
{
    public class MappingProfile:Profile 
    {
        public MappingProfile()
        {
            CreateMap<Customer, CustomerModel>().ReverseMap();
            CreateMap<Product, ProductModel>().ReverseMap();
            CreateMap<ProductOrder,OrderPlaceModel>().ReverseMap();
           

        }
    }
}
