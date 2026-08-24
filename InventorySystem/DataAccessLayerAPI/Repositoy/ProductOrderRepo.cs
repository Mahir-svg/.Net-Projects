using DataAccessLayerAPI.EF;
using DataAccessLayerAPI.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayerAPI.Repositoy
{
    public class ProductOrderRepo
    {
        InventoryDbContext db;
        public ProductOrderRepo(InventoryDbContext db)
        {
            this.db = db;
        }

        public List<ProductOrder> Get()
        {
            return db.ProductOrders.ToList();
        }
        public ProductOrder Get(int id)
        {
            return db.ProductOrders.Find(id);
        }
        public bool Create(ProductOrder ProductOrder)
        {
            db.ProductOrders.Add(ProductOrder);
            return db.SaveChanges() > 0;
        }

        public bool Update(ProductOrder ProductOrder)
        {
            var exobj = Get(ProductOrder.Id);
            // exobj.Name = ProductOrder.Name;

            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.ProductOrders.Remove(exobj);
            return db.SaveChanges() > 0;
        }

    }
}
