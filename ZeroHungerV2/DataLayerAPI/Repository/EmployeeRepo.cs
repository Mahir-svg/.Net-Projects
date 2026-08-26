using DataLayerAPI.EF;
using DataLayerAPI.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayerAPI.Repository
{
    public class EmployeeRepo
    {
        ZeroHungerContext db;
        public EmployeeRepo(ZeroHungerContext db)
        {
            this.db = db;
        }
        public List<Employee> Get()
        {
            return db.Employees.ToList();
        }
        public Employee Get(int id)
        {
            return db.Employees.Find(id);
        }

        public bool Create(Employee r)
        {
            db.Employees.Add(r);
            return db.SaveChanges() > 0;
        }
        public bool Update(Employee r)
        {
            var exobj = Get(r.Id);
            exobj.Phone=r.Phone;
            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Employees.Remove(exobj);
            return db.SaveChanges() > 0;

        }

        public bool AssignEmployee(int requestId, int employeeId)
        {
            var exobj = db.CollectRequests.Find(requestId);
            if (exobj == null)
                return false; 

            var employee = db.Employees.Find(employeeId);
            if (employee == null)
                return false;

            if (exobj.Status == "Accpet")
            {
                exobj.EmployeeId = employeeId;
            }
            return db.SaveChanges() > 0;
        }

        public bool Complete(int id)
        {
            var exobjj = db.CollectRequests.Find(id);
            if (exobjj.Status == "Accpet")
            {
                exobjj.Status = "Complete";
            }

            return db.SaveChanges() > 0; 
            
          
        }
    }
}
