using DataAccessLayerAPI.EF;
using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayerAPI.EF.Tables;

namespace DataAccessLayerAPI.Repositoy
{
    public class ProductRepo
    {
        InventoryDbContext db;
        public ProductRepo(InventoryDbContext db)
        {
            this.db = db;
        }

        public List<Product> Get()
        {
            return db.Products.ToList();
        }
        public Product Get(int id)
        {
            return db.Products.Find(id);
        }
        public bool Create(Product product)
        {
            db.Products.Add(product);
            return db.SaveChanges()>0;    
        }

        public bool Update(Product product)
        {
            var exobj = Get(product.Id);
            exobj.Name= product.Name;
            exobj.Price= product.Price;
            exobj.Quantity= product.Quantity;
            return db.SaveChanges()>0;
        }
        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Products.Remove(exobj);
            return db.SaveChanges() > 0;
        }
         
                
    }
}
