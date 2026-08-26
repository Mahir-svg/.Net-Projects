using AutoMapper;
using BusinessLayerAPI.Model;
using DataLayerAPI.EF;
using DataLayerAPI.EF.Tables;
using DataLayerAPI.Repository;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLayerAPI.Services
{
    public class ResturantService
    {
        ResturantRepo resrepo;
        ZeroHungerContext db;
        IMapper mapper;
        public ResturantService(ResturantRepo resrepo, ZeroHungerContext db, IMapper mapper)
        {
            this.resrepo = resrepo;
            this.db = db;
            this.mapper = mapper;
        }
        public List<ResturantModel> Get()
        {
            var data = resrepo.Get();
            return  mapper.Map<List<ResturantModel>>(data);
        }
        public ResturantModel Get(int id)
        {
            var data = resrepo.Get(id);
            return mapper.Map<ResturantModel> (data);

        }

        public bool Create(ResturantModel rm)
        {
           var data=mapper.Map<Resturant>(rm);
            return resrepo.Create(data);
        }

        public bool Update(ResturantModel rm)
        {
            var data = mapper.Map<Resturant>(rm);
            return resrepo.Update(data);
        }

        public bool Delete(int id)
        {
            return resrepo.Delete(id);
        }
    }
}
