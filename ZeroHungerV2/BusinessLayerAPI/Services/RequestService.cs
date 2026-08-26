using AutoMapper;
using Azure.Core;
using BusinessLayerAPI.Model;
using DataLayerAPI.EF;
using DataLayerAPI.EF.Tables;
using DataLayerAPI.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLayerAPI.Services
{
    public class RequestService
    {
        RequestRepo repo;
        IMapper mapper;
        ZeroHungerContext db;
        public RequestService(RequestRepo repo,IMapper mapper, ZeroHungerContext db)
        {
            this.repo = repo;
            this.mapper = mapper;
            this.db = db;
        }
        public bool Create(RequestModel rm)
        {
            var data = mapper.Map<CollectRequest>(rm);
            data.Status= "Pending";
            data.CreateTime = DateTime.Now;
           
            return repo.Create(data);
        }

       
            public List<CollectRequest> Pending()
        {
            var data = (from s in db.CollectRequests
                        where s.Status == "Pending"
                        select s).ToList();


            return data;
        }

        public List<RequestModel1> allRequest()
        {
            var data = repo.Get();
            return mapper.Map<List<RequestModel1>>(data);
        }

        //Update Status In CollectRequest table
        public bool Accpet(int id)
        {
            
            return repo.Accept(id);
        }

        public bool Reject(int id)
        {
            return repo.Reject(id);
        }

    }
}
