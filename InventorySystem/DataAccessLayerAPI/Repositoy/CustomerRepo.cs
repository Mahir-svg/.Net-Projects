using DataAccessLayerAPI.EF;
using DataAccessLayerAPI.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayerAPI.Repositoy
{
    public class CustomerRepo
    {
        InventoryDbContext db;
        public CustomerRepo(InventoryDbContext db)
        {
            this.db = db;
        }

        public List<Customer> Get()
        {
            return db.Customers.ToList();
        }
        public Customer Get(int id)
        {
            return db.Customers.Find(id);
        }
        public bool Create(Customer customer)
        {
            db.Customers.Add(customer);
            return db.SaveChanges() > 0;
        }

        public bool Update(Customer customer)
        {
            var exobj = Get(customer.Id);
            exobj.Name = customer.Name;
            
            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Customers.Remove(exobj);
            return db.SaveChanges() > 0;
        }

    }
}
