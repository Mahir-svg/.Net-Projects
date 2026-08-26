using DataLayerAPI.EF;
using DataLayerAPI.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayerAPI.Repository
{
    public class ResturantRepo
    {
        ZeroHungerContext db;
        public ResturantRepo(ZeroHungerContext db)
        {
            this.db = db;
        }
        public List<Resturant> Get()
        {
            return db.Resturants.ToList();
        }
        public Resturant Get(int id)
        {
            return db.Resturants.Find();
        }

        public bool Create(Resturant r)
        {
            db.Resturants.Add(r);
            return db.SaveChanges() > 0;
        }
        public bool Update(Resturant r) { 
        var exobj=Get(r.Id);
            exobj.Email= r.Email;
            exobj.ContactNumber= r.ContactNumber;
            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var exobj= Get(id);
            db.Resturants.Remove(exobj);
            return db.SaveChanges() > 0;

        }
    }
}
