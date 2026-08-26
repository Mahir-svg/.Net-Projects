using AutoMapper;
using BusinessLayerAPI.Model;
using DataLayerAPI.EF;
using DataLayerAPI.EF.Tables;
using DataLayerAPI.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLayerAPI.Services
{
    public class EmployeeService
    {
        EmployeeRepo emprepo;
        ZeroHungerContext db;
        IMapper mapper;
        RequestRepo reqrepo;
        
        public EmployeeService(EmployeeRepo emprepo, ZeroHungerContext db, IMapper mapper, RequestRepo reqrepo)
        {
            this.emprepo = emprepo;
            this.db = db;
            this.mapper = mapper;
            this.reqrepo = reqrepo;
        }
        public List<EmployeeModel> Get()
        {
            var data = emprepo.Get();
            return mapper.Map<List<EmployeeModel>>(data);
        }
        public EmployeeModel Get(int id)
        {
            var data = emprepo.Get(id);
            return mapper.Map<EmployeeModel>(data);

        }

        public bool Create(EmployeeModel rm)
        {
            var data = mapper.Map<Employee>(rm);
            return emprepo.Create(data);
        }

        public bool Update(EmployeeModel rm)
        {
            var data = mapper.Map<Employee>(rm);
            return emprepo.Update(data);
        }

        public bool Delete(int id)
        {
            return emprepo.Delete(id);
        }

        public bool AssignEmployee(int requestId, int employeeId)
        {
            var emp = emprepo.Get(employeeId); 

            if (emp == null)
                return false;

            

            return emprepo.AssignEmployee(requestId, employeeId);
        }

        public bool complete(int id)
        {
            return emprepo.Complete(id);

        }
    }
}
