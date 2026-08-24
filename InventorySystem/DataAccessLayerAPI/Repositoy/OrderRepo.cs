using DataAccessLayerAPI.EF;
using DataAccessLayerAPI.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayerAPI.Repositoy
{
    public class OrderRepo
    {

        InventoryDbContext db;
        public OrderRepo(InventoryDbContext db)
        {
            this.db = db;
        }

        public List<Order> Get()
        {
            return db.Orders.ToList();
        }
        public Order Get(int id)
        {
            return db.Orders.Find(id);
        }
        public bool Create(Order Order)
        {
            db.Orders.Add(Order);
            return db.SaveChanges() > 0;
        }

        public bool Update(Order Order)
        {
            var exobj = Get(Order.Id);
           // exobj.Name = Order.Name;

            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Orders.Remove(exobj);
            return db.SaveChanges() > 0;
        }
    }
}
